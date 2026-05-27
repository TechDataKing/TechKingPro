using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using TechKingPOS.App.Models;
using TechKingPOS.App.Data;
using TechKingPOS.App.Services;
using ExcelDataReader;
using System.Data;

namespace TechKingPOS.App
{
    public partial class ImportPreviewWindow : Window
    {
        private readonly List<ItemImportResult> _rows;
        private readonly string _itemMode;

public ImportPreviewWindow(
    List<ItemImportResult> rows,
    string itemMode)
{
    InitializeComponent();

    _rows = rows;
    _itemMode = itemMode;

    ItemsGrid.ItemsSource = rows;
}

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

private void Import_Click(object sender, RoutedEventArgs e)
{
    var validRows = _rows.Where(r => r.IsValid).ToList();

    var skipped = new List<ItemImportResult>();
    var imported = 0;

    foreach (var r in validRows)
    {
        decimal qty = r.Quantity;
        decimal marked;
    decimal selling;
    decimal? wholesale;

    if (_itemMode=="Production")
    {
        marked = r.MarkedPrice;

        selling = 0;
        wholesale = 0;
    }
    else
    {
        marked = r.MarkedPrice;
        selling = r.SellingPrice;
        wholesale = r.WholesalePrice;
    }
        decimal unitValue = r.UnitValue ?? 1m;
        
        // SAFE UNIT CONVERSION
        if (!UnitConverter.TryToBase(
                r.UnitType,
                qty,
                unitValue,
                out var baseUnit,
                out var baseQty,
                out var unitError))
        {
            r.IsValid = false;
            r.Error = unitError;
            skipped.Add(r);
            continue;
        }

        string cleanName = r.Name?.Trim();
        string? cleanAlias = string.IsNullOrWhiteSpace(r.Alias) ? null : r.Alias.Trim();

        var existing = ItemRepository.GetByNameOrAlias(cleanName, cleanAlias);

        if (existing != null)
        {
            if (existing.UnitType != baseUnit)
            {
                r.IsValid = false;
                r.Error = $"Unit mismatch: existing [{existing.UnitType}], import [{baseUnit}]";
                skipped.Add(r);
                continue;
            }

            ItemRepository.AddStock(existing.Id, baseQty, marked, selling, ActivityActions.ADD_ITEM);
        }
        else
        {
            ItemRepository.InsertItem(
                r.Name,
                r.Alias,
                marked,
                selling,
                wholesale,
                baseQty,
                baseUnit,
                unitValue,
                r.Supplier,
                _itemMode
            );
        }

        imported++;
    }


    // 📢 SUMMARY MESSAGE
    var message =
        $"Imported: {imported} items\n" +
        $"Skipped: {skipped.Count} items";

    if (skipped.Any())
    {
        message += "\n\nSkipped items:\n" +
            string.Join(
                "\n",
                skipped.Select(s => $"- {s.Name}: {s.Error}")
            );
    }

    MessageBox.Show(
        message,
        "Import Result",
        MessageBoxButton.OK,
        skipped.Any()
            ? MessageBoxImage.Warning
            : MessageBoxImage.Information
    );

    Close();
}


        // ---------- CSV ----------
        public static List<ItemImportResult> FromCsv(string path)
        {
            var results = new List<ItemImportResult>();

            try{

            
            foreach (var line in File.ReadAllLines(path).Skip(1))
            {
                var parts = line.Split(',');

                var row = BuildRow(
                    parts.ElementAtOrDefault(0),
                    parts.ElementAtOrDefault(1),
                    parts.ElementAtOrDefault(2),
                    parts.ElementAtOrDefault(3),
                    parts.ElementAtOrDefault(4),
                    parts.ElementAtOrDefault(5),
                    parts.ElementAtOrDefault(6),
                    parts.ElementAtOrDefault(7),
                    parts.ElementAtOrDefault(8)
                );

                results.Add(row);
            }
            }
            catch (IOException)
            {
                MessageBox.Show(
                    "The Excel file is currently open.\n\nPlease close the file and try again.",
                    "File In Use",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to read Excel file.\n\n{ex.Message}",
                    "Import Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }

            return results;
        }

        // ---------- EXCEL ----------
public static List<ItemImportResult> FromExcel(string path)
{
    var results = new List<ItemImportResult>();

    try
    {
        System.Text.Encoding.RegisterProvider(
            System.Text.CodePagesEncodingProvider.Instance);

        using var stream = File.Open(path, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);

        var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
        {
            ConfigureDataTable = _ => new ExcelDataTableConfiguration
            {
                UseHeaderRow = true
            }
        });

        var table = dataSet.Tables[0];

        for (int i = 0; i < table.Rows.Count; i++)
        {
            var r = table.Rows[i];

            string Get(string columnName)
            {
                return table.Columns.Contains(columnName)
                    ? r[columnName]?.ToString()
                    : null;
            }

            var row = BuildRow(
                Get("Name"),
                Get("Alias"),
                Get("Marked Price"),
                Get("Selling Price"),
                Get("Wholesale Price"),
                Get("Quantity"),
                Get("UnitType"),
                Get("UnitValue"),
                Get("Supplier")
            );

            results.Add(row);
        }
    }
    catch (IOException)
    {
        MessageBox.Show(
            "The Excel file is currently open.\n\nPlease close the file and try again.",
            "File In Use",
            MessageBoxButton.OK,
            MessageBoxImage.Warning
        );
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"Failed to read Excel file.\n\n{ex.Message}",
            "Import Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error
        );
    }

    return results;
}
        // ---------- VALIDATION ----------
private static ItemImportResult BuildRow(
    string name,
    string alias,
    string marked,
    string selling,
    string wholesale,
    string qty,
    string unitType,
    string unitValue,
    string supplier)
{
    var row = new ItemImportResult();

    row.Name = name?.Trim();
    row.Alias = alias?.Trim();

    row.MarkedPrice = decimal.TryParse(marked, out var mp) ? mp : 0;
    row.SellingPrice = decimal.TryParse(selling, out var sp) ? sp : 0;

    row.WholesalePrice = decimal.TryParse(wholesale, out var wp)
        ? wp
        : (decimal?)null;

    row.Quantity = decimal.TryParse(qty, out var q) ? q : 1;

    row.UnitType = unitType?.Trim();
    row.UnitValue = decimal.TryParse(unitValue, out var uv)
        ? uv
        : (decimal?)null;

    row.Supplier = supplier?.Trim();

    try
    {
        row.IsValid = true;
        row.Error = "OK";
    }
    catch
    {
        row.IsValid = false;
        row.Error = "Invalid row";
    }

    return row;
}
    }
}
