using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.IO;
using System.Windows.Media.Imaging;

using TechKingPOS.App.Models;
using TechKingPOS.App.Data;

namespace TechKingPOS.App
{
    public partial class BOMWindow : Window
    {
        public ObservableCollection<BOMItem> Materials { get; set; }
        private List<ItemLookup> _searchResults = new List<ItemLookup>();
        private List<BOMLookup> _bomSearchResults = new();
        private int? _editingBomId = null;
        private BOMItem? _selectedMaterial;
        private bool _isEditMode = false;
        public ObservableCollection<BOMAttachment> Attachments { get; set; }

        public BOMWindow()
        {
            InitializeComponent();

            Materials = new ObservableCollection<BOMItem>();
            Attachments = new ObservableCollection<BOMAttachment>();
            AttachmentsList.ItemsSource = Attachments;

            MaterialsGrid.ItemsSource = Materials;
            Materials.CollectionChanged += Materials_CollectionChanged;

            // No hardcoding — just empty state
            ResetForm();
        }

private void SearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
{
    var text = SearchTextBox.Text.Trim();

    if (string.IsNullOrWhiteSpace(text))
    {
        SearchList.Visibility = Visibility.Collapsed;
        return;
    }

    _searchResults = ItemRepository.SearchItems(text);

    SearchList.ItemsSource = _searchResults;
    SearchList.DisplayMemberPath = "Name";
    SearchList.Visibility = _searchResults.Count > 0
        ? Visibility.Visible
        : Visibility.Collapsed;
}
private void SearchList_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
{
    if (SearchList.SelectedItem is not ItemLookup selected)
        return;

    var item = ItemRepository.GetById(selected.Id);
    if (item == null)
        return;

    var bomItem = new BOMItem
    {   ItemId = item.Id,
        Material = item.Name,
        Unit = item.UnitType,
        Qty = 1,
        Cost = item.MarkedPrice,
        Tolerance = 0,
    };

    Materials.Add(bomItem);

    SearchTextBox.Text = "";
    SearchList.Visibility = Visibility.Collapsed;

    CalculateTotal();
}
private void UpdateTolerance(BOMItem item)
{
    var qty = item.Qty ?? 0;
    var tol = item.Tolerance ?? 0;

    if (tol <= 0)
    {
        item.Min = 0;
        item.Max = 0;
        return;
    }

    item.Min = qty - tol;
    item.Max = qty + tol;

    if (item.Min < 0)
        item.Min = 0;
}
private void Materials_CollectionChanged(
    object? sender,
    System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
{
    if (e.NewItems != null)
    {
        foreach (BOMItem item in e.NewItems)
        {
            item.PropertyChanged += BOMItem_PropertyChanged;
        }
    }

    CalculateTotal();
}
private void BOMItem_PropertyChanged(
    object? sender,
    System.ComponentModel.PropertyChangedEventArgs e)
{
    CalculateTotal();
}
private void ProductTextBox_TextChanged(
    object sender,
    TextChangedEventArgs e)
{
    var text = ProductTextBox.Text.Trim();

    if (string.IsNullOrWhiteSpace(text))
    {
        ProductSearchList.Visibility = Visibility.Collapsed;
        return;
    }

    _bomSearchResults = BOMRepository.Search(text);

    ProductSearchList.ItemsSource = _bomSearchResults;
    ProductSearchList.DisplayMemberPath = "ProductName";

    ProductSearchList.Visibility =
        _bomSearchResults.Count > 0
        ? Visibility.Visible
        : Visibility.Collapsed;
}
private void ProductSearchList_MouseUp(
    object sender,
    System.Windows.Input.MouseButtonEventArgs e)
{
    if (ProductSearchList.SelectedItem is not BOMLookup selected)
        return;

    LoadBOM(selected.Id);

    ProductSearchList.Visibility = Visibility.Collapsed;
}
private void LoadBOM(int bomId)
{
    var bom = BOMRepository.GetById(bomId);

    Attachments.Clear();

    var files = BOMRepository.GetAttachments(bomId);

    foreach (var f in files)
    {
        Attachments.Add(f);
    }

    if (bom == null)
        return;

    _editingBomId = bom.Id;

    ProductTextBox.Text = bom.ProductName;

    DescriptionTextBox.Text = bom.Description;

    UnitTextBox.Text = bom.OutputUnit;

    OutputQuantityTextBox.Text =
        bom.OutputQuantity.ToString();

    VersionTextBox.Text = bom.Version;

    EffectiveDatePicker.SelectedDate =
        bom.EffectiveDate;

    StatusCombo.Text = bom.Status;

    NotesTextBox.Text = bom.Notes;

    Materials.Clear();

    foreach (var item in bom.Materials)
    {
        Materials.Add(item);
    }

    CalculateTotal();
    SetEditMode(false);
}
private void MaterialsGrid_KeyDown(object sender, KeyEventArgs e)
{
    if (e.Key == Key.Delete)
    {
        DeleteBOM_Click(sender, null);
    }
}
private void ResetForm()
{
    _editingBomId = null;

    Materials.Clear();

    Attachments.Clear();

    ProductTextBox.Text = "";
    DescriptionTextBox.Text = "";
    OutputQuantityTextBox.Text = "";
    UnitTextBox.Text = "";

    VersionTextBox.Text = "1";

    StatusCombo.SelectedIndex = 0;

    EffectiveDatePicker.SelectedDate = DateTime.Today;

    NotesTextBox.Text = "";

    ProductSearchList.Visibility = Visibility.Collapsed;

    SearchList.Visibility = Visibility.Collapsed;

    TotalCostText.Text = "0.00";

    SetEditMode(true);
}

private void MaterialsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    _selectedMaterial = MaterialsGrid.SelectedItem as BOMItem;
}

private void NewBOM_Click(object sender, RoutedEventArgs e)
{
    ResetForm();
    SetEditMode(true);
}

private void ConvertBOM_Click(object sender, RoutedEventArgs e){
    var win = new MaterialConsumptionAnchorWindow();
    win.ShowDialog();
}

private void DeleteBOM_Click(object sender, RoutedEventArgs e)
{
    var selected = MaterialsGrid.SelectedItem as BOMItem;

    if (selected == null)
    {
        MessageBox.Show("Select a material to delete");
        return;
    }

    var result = MessageBox.Show(
        $"Delete {selected.Material}?",
        "Confirm Delete",
        MessageBoxButton.YesNo,
        MessageBoxImage.Warning);

    if (result != MessageBoxResult.Yes)
        return;

    // 1. DELETE FROM DB (if editing existing BOM)
    if (_editingBomId.HasValue)
    {
        BOMRepository.DeleteItem(_editingBomId.Value, selected.ItemId);
    }

    // 2. DELETE FROM GRID (UI)
    Materials.Remove(selected);

    // 3. CLEAR SELECTION
    MaterialsGrid.SelectedItem = null;
    _selectedMaterial = null;

    // 4. RECALCULATE TOTAL
    CalculateTotal();
}
private void EditBOM_Click(object sender, RoutedEventArgs e)
{
    if (_selectedMaterial == null)
    {
        MessageBox.Show("Select a material to edit");
        return;
    }
    SetEditMode(true);

    MaterialsGrid.Focus();
    MaterialsGrid.CurrentCell =
        new DataGridCellInfo(_selectedMaterial, MaterialsGrid.Columns[2]); // Qty column

    MaterialsGrid.BeginEdit();
}
private void SaveBOM_Click(object sender, RoutedEventArgs e)
{
    try
    {
        // VALIDATION
        if (string.IsNullOrWhiteSpace(ProductTextBox.Text))
        {
            MessageBox.Show("Product is required");
            return;
        }

        if (string.IsNullOrWhiteSpace(UnitTextBox.Text))
        {
            MessageBox.Show("Unit is required");
            return;
        }

        if (string.IsNullOrWhiteSpace(OutputQuantityTextBox.Text))
        {
            MessageBox.Show("Output quantity is required");
            return;
        }

        if (!decimal.TryParse(OutputQuantityTextBox.Text, out decimal outputQty))
        {
            MessageBox.Show("Invalid output quantity");
            return;
        }

        if (EffectiveDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Effective date is required");
            return;
        }

        if (Materials.Count == 0)
        {
            MessageBox.Show("Add at least one material");
            return;
        }

        CalculateTotal();

        var bom = new BOMModel
        {
            ProductName = ProductTextBox.Text.Trim(),

            Description = DescriptionTextBox.Text.Trim(),

            OutputUnit = UnitTextBox.Text.Trim(),

            OutputQuantity = outputQty,

            Version = VersionTextBox.Text.Trim(),

            EffectiveDate = EffectiveDatePicker.SelectedDate.Value,

            Status = StatusCombo.Text,

            Notes = NotesTextBox.Text,

            TotalCost = decimal.Parse(
                TotalCostText.Text.Replace(",", "")
            ),

            Materials = Materials.ToList()
        };

        if (_editingBomId.HasValue)
        {
            bom.Id = _editingBomId.Value;

            BOMRepository.Update(bom);

            BOMRepository.DeleteAllAttachments(bom.Id);

            BOMRepository.SaveAttachments(
                bom.Id,
                Attachments.ToList());

            MessageBox.Show("BOM updated successfully");
        }
        else
        {
            int newBomId = BOMRepository.Save(bom);

            BOMRepository.SaveAttachments(
                newBomId,
                Attachments.ToList());

            MessageBox.Show("BOM saved successfully");
        }
        MessageBox.Show("BOM saved successfully");

        ResetForm();
        SetEditMode(false);
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }
}
private void AddAttachment_Click(object sender, RoutedEventArgs e)
{
    if (Attachments.Count >= 10)
    {
        MessageBox.Show("Maximum 5 attachments allowed");
        return;
    }

    var dlg = new Microsoft.Win32.OpenFileDialog
    {
        Filter = "Images|*.png;*.jpg;*.jpeg|Documents|*.pdf;*.doc;*.docx|All Files|*.*"
    };

    if (dlg.ShowDialog() != true)
        return;

    var fileBytes = File.ReadAllBytes(dlg.FileName);

    Attachments.Add(new BOMAttachment
    {
        FileName = System.IO.Path.GetFileName(dlg.FileName),
        FileType = System.IO.Path.GetExtension(dlg.FileName),
        FileData = fileBytes
    });
}
private void DeleteAttachment_Click(object sender, RoutedEventArgs e)
{
    if (AttachmentsList.SelectedItem is not BOMAttachment selected)
    {
        MessageBox.Show("Select an attachment");
        return;
    }

    var result = MessageBox.Show(
        $"Delete {selected.FileName}?",
        "Confirm",
        MessageBoxButton.YesNo,
        MessageBoxImage.Warning);

    if (result != MessageBoxResult.Yes)
        return;

    if (selected.Id > 0)
    {
        BOMRepository.DeleteAttachment(selected.Id);
    }

    Attachments.Remove(selected);
}
private void SetEditMode(bool enabled)
{
    _isEditMode = enabled;

    // HEADER
    ProductTextBox.IsEnabled = enabled;
    DescriptionTextBox.IsEnabled = enabled;
    UnitTextBox.IsEnabled = enabled;
    OutputQuantityTextBox.IsEnabled = enabled;
    VersionTextBox.IsEnabled = enabled;
    EffectiveDatePicker.IsEnabled = enabled;
    StatusCombo.IsEnabled = enabled;
    NotesTextBox.IsEnabled = enabled;

    // MATERIALS
    MaterialsGrid.IsReadOnly = !enabled;

    SearchTextBox.IsEnabled = enabled;

    // ATTACHMENTS
    AttachmentsList.IsEnabled = enabled;

    AddAttachmentButton.IsEnabled = enabled;

    DeleteAttachmentButton.IsEnabled = enabled;

    // ACTIONS
    SaveButton.IsEnabled = enabled;
}


private void CalculateTotal()
{
    decimal total = Materials.Sum(x => x.Total);

    TotalCostText.Text = total.ToString("N2");
}
    }
}