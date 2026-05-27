using System;
using System.Collections.ObjectModel;
using System.Windows;

using TechKingPOS.App.Data;
using TechKingPOS.App.Models;
using TechKingPOS.App.Security;


namespace TechKingPOS.App
{
    public partial class SalesSetupWindow : Window
    {
        public ObservableCollection<SplitRowModel> SplitItems { get; set; }
        public SalesSetupWindow(
            string productName,
            string batchNo,
            decimal actualQty,
            decimal totalCost,
            string unit,
            DateTime preparedOn)
        {
            InitializeComponent();

            SplitItems = new ObservableCollection<SplitRowModel>();

            SplitGrid.ItemsSource = SplitItems;

            ProductTextBox.Text = productName;

            BatchNoTextBox.Text = batchNo;

            TotalQtyTextBox.Text = actualQty.ToString("N3");

            TotalCostTextBox.Text = totalCost.ToString("N2");

            PreparedDatePicker.SelectedDate = preparedOn;

            UnitComboBox.Items.Clear();

            UnitComboBox.Items.Add(unit);

            UnitComboBox.SelectedIndex = 0;

            if (actualQty > 0)
            {
                decimal cpu = totalCost / actualQty;

                CostPerUnitTextBox.Text = cpu.ToString("N2");
            }
            else
            {
                CostPerUnitTextBox.Text = "0.00";
            }
            SplitConfigurationBorder.Visibility = Visibility.Collapsed;

        }

private FinishedProductModel BuildFinishedProductModel()
{
    return new FinishedProductModel
    {
        ProductName = ProductTextBox.Text,
        BatchNo = BatchNoTextBox.Text,

        TotalQty = decimal.Parse(TotalQtyTextBox.Text),
        TotalCost = decimal.Parse(TotalCostTextBox.Text),

        Unit = UnitComboBox.Text,

        CostPerUnit = decimal.Parse(CostPerUnitTextBox.Text),

        RetailPrice =
            SplitItems.Count > 0
                ? 0 // or ignore main retail in split mode
                : decimal.TryParse(RetailMarkupTextBox.Text, out var r) ? r : 0,
                
        WholesalePrice =
            string.IsNullOrWhiteSpace(WholesaleMarkupTextBox.Text)
                ? (decimal?)null
                : decimal.TryParse(WholesaleMarkupTextBox.Text, out var w) ? w : null,

        IsSplit = SplitItems.Count > 0,

        CreatedBy = SessionContext.CurrentUserName,

        SplitItems = new List<SplitRowModel>(SplitItems)
    };
}
        private void CloseButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }

private void WholeButton_Click(object sender, RoutedEventArgs e)
{
    SplitConfigurationBorder.Visibility = Visibility.Collapsed;
    AddSplitButton.IsEnabled = false;
}

private void SplitButton_Click(object sender, RoutedEventArgs e)
{
    SplitConfigurationBorder.Visibility = Visibility.Visible;
    AddSplitButton.IsEnabled = true;
}

        private void AddSplitButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SplitItems.Add(new SplitRowModel
            {
                SplitName = "",
                Qty = 0,

                Unit =
                    UnitComboBox.Text,

                CostPerUnit = 0,
                RetailPrice = 0,
                WholesalePrice = 0
            });
        }

private void SaveButton_Click(object sender, RoutedEventArgs e)
{
    try
    {
        if (SplitItems.Count == 0)
        {
            if (string.IsNullOrWhiteSpace(RetailMarkupTextBox.Text))
            {
                MessageBox.Show("Retail price is required.");
                return;
            }
        }
        else
        {
            if (SplitItems.Any(x => x.RetailPrice <= 0))
            {
                MessageBox.Show("All split items must have retail price.");
                return;
            }
        }

        var model = BuildFinishedProductModel();

        int id = FinishedProductRepository.Save(model);

        // ================= ACTIVITY LOG =================
        ActivityRepository.Log(new Activity
        {
            EntityType = "FinishedProducts",
            EntityId = id,
            EntityName = model.ProductName,

            Action = ActivityActions.ADD_Prod_ITEM,

            QuantityChange = model.TotalQty,
            UnitType = model.Unit,
            UnitValue = model.CostPerUnit,
            Price = model.TotalCost,

            Reason = "Sales setup created from production",
            PerformedBy = SessionContext.CurrentUserName,
            BranchId = SessionContext.EffectiveBranchId,
            CreatedAt = DateTime.Now
        });

        MessageBox.Show("Sales setup saved successfully.");

        Close();
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }
}
        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
private void DeleteSplit_Click(object sender, RoutedEventArgs e)
{
    var btn = sender as FrameworkElement;

    var row = btn?.Tag as SplitRowModel;

    if (row != null)
    {
        SplitItems.Remove(row);
    }
}
    }
}