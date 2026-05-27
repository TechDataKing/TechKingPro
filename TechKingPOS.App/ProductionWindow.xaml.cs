using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Windows.Media;

using TechKingPOS.App.Data;
using TechKingPOS.App.Models;
using TechKingPOS.App.Services;
using TechKingPOS.App.Security;

namespace TechKingPOS.App
{
    public partial class ProductionWindow : Window
    {   
        private bool _isNew = false;
        private decimal _bomOutputQty = 0;
        private BOMModel? _currentBom;
        private ObservableCollection<ActualMaterialRow> _actualRows = new();
        private int _currentParentBatchId = 0;
        private bool _batchGenerated = false;
        private string _currentBatchNo = "";
        private bool _isOnHold = false;
        private decimal _plannedCost = 0;
        private decimal _actualCost = 0;

public ProductionWindow()
{
    InitializeComponent();

    ResetUIState();
    RefreshButtonStates();

    OrderDatePicker.SelectedDate = DateTime.Today;
}
private void SetFormEnabled(bool enabled)
{
    // ORDER INFO
    ProductTextBox.IsEnabled = enabled;
    BOMTextBox.IsEnabled = enabled;
    PlannedQtyTextBox.IsEnabled = enabled;
    UnitComboBox.IsEnabled = enabled;
    WarehouseComboBox.IsEnabled = enabled;
    RemarksTextBox.IsEnabled = enabled;

    // BATCH INFO
    BatchNoTextBox.IsEnabled = enabled;
    BatchDatePicker.IsEnabled = enabled;
    BatchQtyTextBox.IsEnabled = enabled;
    BatchUnitComboBox.IsEnabled = enabled;

    // TABLES
    MaterialRequirementGrid.IsEnabled = enabled;
    ActualRequirementGrid.IsEnabled = enabled;
    VarianceGrid.IsEnabled = enabled;

    // ACTIONS
    GenerateBatchButton.IsEnabled = enabled;
    SplitBatchButton.IsEnabled = enabled;

    // TOP BUTTONS
    EditButton.IsEnabled = enabled;
    DeleteButton.IsEnabled = enabled;
    PrintButton.IsEnabled = enabled;
    RefreshButton.IsEnabled = enabled;

    RefreshButtonStates();
}
private void ResetUIState()
{
    // FORM ENABLED
    SetFormEnabled(false);

    // MAIN BUTTONS
    NewOrderButton.IsEnabled = true;

    StartProductionButton.IsEnabled = false;
    HoldButton.IsEnabled = false;
    CompleteButton.IsEnabled = false;

    // CANCEL SHOULD ALWAYS WORK
    CancelButton.IsEnabled = true;

    // STATUS
    StatusText.Text = "Draft";
    BatchStatusText.Text = "Draft";

    // RESET HOLD BUTTON
    HoldButton.Content = "Hold";

    // RESET FLAGS
    _currentParentBatchId = 0;
    _batchGenerated = false;
    _currentBatchNo = "";

    // RESET FINALIZE UI
    QtyVarianceBorder.Visibility = Visibility.Collapsed;
    CostVarianceBorder.Visibility = Visibility.Collapsed;

    // RESET PROGRESS
    ProductionProgressBar.Value = 0;
    ProgressText.Text = "0%";

    RefreshButtonStates();
}
private void LoadBOM(int bomId)
{
    var bom = BOMRepository.GetById(bomId);

    if (bom == null)
        return;

    // STORE CURRENT BOM
    _currentBom = bom;

    // STORE ORIGINAL BOM OUTPUT
    _bomOutputQty = bom.OutputQuantity;

    // PRODUCT / BOM INFO
    BOMTextBox.Text =
        bom.ProductName;

    // DEFAULT PLANNED QTY
    // USER CAN CHANGE THIS LATER
    PlannedQtyTextBox.Text =
        bom.OutputQuantity.ToString();

    BatchQtyTextBox.Text =
        bom.OutputQuantity.ToString();

    // UNIT
    UnitComboBox.Items.Clear();

        UnitComboBox.Items.Add(
            bom.OutputUnit);

        UnitComboBox.SelectedIndex = 0;
    BatchUnitComboBox.Items.Clear();

        BatchUnitComboBox.Items.Add(
            bom.OutputUnit);

        BatchUnitComboBox.SelectedIndex = 0;

    // LOAD MATERIALS USING CURRENT SCALE
    if (_isNew)
    {
        RecalculateMaterials();
    }
}
private void ProductListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    if (ProductListBox.SelectedItem == null)
        return;

    var selected =
        (BOMLookup)ProductListBox.SelectedItem;

    ProductTextBox.Text = selected.ProductName;

    ProductListBox.Visibility = Visibility.Collapsed;

    LoadBOM(selected.Id);
}
private void ProductTextBox_TextChanged(object sender, TextChangedEventArgs e)
{
    if (!_isNew)
        return;

    string text = ProductTextBox.Text.Trim();

    if (string.IsNullOrWhiteSpace(text))
    {
        ProductListBox.Visibility = Visibility.Collapsed;
        return;
    }

    var list = BOMRepository.Search(text);

    ProductListBox.ItemsSource = list;

    ProductListBox.Visibility =
        list.Count > 0
            ? Visibility.Visible
            : Visibility.Collapsed;
}

private void NewOrderButton_Click(object sender, RoutedEventArgs e)
{
    ClearForm();
    
    _isNew = true;

    SetFormEnabled(true);

    OrderNoTextBox.Text =
        ProductionOrderService.GenerateOrderNumber();

    OrderDatePicker.SelectedDate =
        DateTime.Today;

    StartProductionButton.IsEnabled = true;
    HoldButton.IsEnabled = false;
    CompleteButton.IsEnabled = false;

    StatusText.Text = "Draft";
    BatchStatusText.Text = "Draft";

    ProductTextBox.Focus();
    RefreshButtonStates();
}
private void RecalculateMaterials()
{
    if (_currentBom == null)
        return;

    if (!decimal.TryParse(
        PlannedQtyTextBox.Text,
        out decimal plannedQty))
        return;

    if (_bomOutputQty <= 0)
        return;

    decimal factor =
        plannedQty / _bomOutputQty;

    _plannedCost = 0;

    // =========================
    // PLANNED MATERIALS
    // =========================
    var plannedRows =
        _currentBom.Materials.Select(x =>
        {
            decimal qty =
                Math.Round(
                    (x.Qty ?? 0) * factor,
                    3);

            decimal tolerance =
                Math.Round(
                    (x.Tolerance ?? 0) * factor,
                    3);

            decimal min =
                qty - tolerance;

            decimal max =
                qty + tolerance;

            decimal total =
                Math.Round(
                    qty * (x.Cost ?? 0),
                    2);

            _plannedCost += total;

            return new
            {
                x.Material,
                x.Unit,

                Qty = qty,

                Tolerance = tolerance,

                Min = min,

                Max = max,

                Cost = x.Cost,

                Total = total
            };
        }).ToList();

    MaterialRequirementGrid.ItemsSource =
        plannedRows;

    // =========================
    // ACTUAL MATERIALS
    // =========================
    _actualRows.Clear();

    foreach (var x in _currentBom.Materials)
    {
        var row = new ActualMaterialRow
        {   
            ItemId = x.ItemId,
            Material = x.Material,
            Unit = x.Unit,
            Qty = 0,
            Cost = x.Cost ?? 0
        };

        row.PropertyChanged += ActualRow_PropertyChanged;

        _actualRows.Add(row);

    }

    ActualRequirementGrid.ItemsSource =
        _actualRows;

    // =========================
    // TOTALS
    // =========================
    PlannedTotalText.Text =
    _plannedCost.ToString("N2");

    ActualTotalText.Text =
        "0.00";
}

private void PlannedQtyTextBox_TextChanged(
    object sender,
    TextChangedEventArgs e)
{
    RecalculateMaterials();

    BatchQtyTextBox.Text =
        PlannedQtyTextBox.Text;
        
    SummaryPlannedQtyText.Text =
        $"{PlannedQtyTextBox.Text} {UnitComboBox.Text}";
    

}
private void SummaryActualQtyTextBox_TextChanged(
    object sender,
    TextChangedEventArgs e)
{
    decimal.TryParse(
        PlannedQtyTextBox.Text,
        out decimal plannedQty);

    decimal.TryParse(
        SummaryActualQtyTextBox.Text,
        out decimal actualQty);

    // =========================
    // SUMMARY
    // =========================
    SummaryPlannedQtyText.Text =
        $"{plannedQty:N3} {UnitComboBox.Text}";

    // =========================
    // PROGRESS
    // =========================
    decimal progress = 0;

    if (plannedQty > 0)
    {
        progress =
            (actualQty / plannedQty) * 100;
    }

    if (progress > 100)
        progress = 100;

    ProductionProgressBar.Value =
        (double)progress;

    ProgressText.Text =
        $"{progress:N0}%";

    // =========================
    // QUANTITY VARIANCE
    // =========================
    decimal qtyVariance =
        actualQty - plannedQty;

    // =========================
    // COST VARIANCE
    // =========================
    decimal costVariance =
        _actualCost - _plannedCost;

    // =========================
    // QUANTITY UI
    // =========================
    if (qtyVariance != 0)
    {
        QtyVarianceBorder.Visibility =
            Visibility.Visible;

        // OVER PRODUCTION
        if (qtyVariance > 0)
        {
            QtyVarianceBorder.Background =
                new SolidColorBrush(
                    Color.FromRgb(220, 252, 231));

            QtyVarianceBorder.BorderBrush =
                new SolidColorBrush(
                    Color.FromRgb(22, 163, 74));

            QtyVarianceText.Foreground =
                new SolidColorBrush(
                    Color.FromRgb(22, 163, 74));

            QtyVarianceText.Text =
                $"+{qtyVariance:N3} {UnitComboBox.Text}";
        }
        // UNDER PRODUCTION / WASTAGE
        else
        {
            QtyVarianceBorder.Background =
                new SolidColorBrush(
                    Color.FromRgb(254, 226, 226));

            QtyVarianceBorder.BorderBrush =
                new SolidColorBrush(
                    Color.FromRgb(220, 38, 38));

            QtyVarianceText.Foreground =
                new SolidColorBrush(
                    Color.FromRgb(220, 38, 38));

            QtyVarianceText.Text =
                $"{qtyVariance:N3} {UnitComboBox.Text}";
        }
    }
    else
    {
        QtyVarianceBorder.Visibility =
            Visibility.Collapsed;
    }

    // =========================
    // COST UI
    // =========================
    if (costVariance != 0)
    {
        CostVarianceBorder.Visibility =
            Visibility.Visible;

        // OVER BUDGET
        if (costVariance > 0)
        {
            CostVarianceBorder.Background =
                new SolidColorBrush(
                    Color.FromRgb(254, 226, 226));

            CostVarianceBorder.BorderBrush =
                new SolidColorBrush(
                    Color.FromRgb(220, 38, 38));

            CostVarianceText.Foreground =
                new SolidColorBrush(
                    Color.FromRgb(220, 38, 38));

            CostVarianceText.Text =
                $"+ KSh {costVariance:N2} (Over Budget)";
        }
        // COST SAVING
        else
        {
            CostVarianceBorder.Background =
                new SolidColorBrush(
                    Color.FromRgb(220, 252, 231));

            CostVarianceBorder.BorderBrush =
                new SolidColorBrush(
                    Color.FromRgb(22, 163, 74));

            CostVarianceText.Foreground =
                new SolidColorBrush(
                    Color.FromRgb(22, 163, 74));

            CostVarianceText.Text =
                $"- KSh {Math.Abs(costVariance):N2} (Saved)";
        }
    }
    else
    {
        CostVarianceBorder.Visibility =
            Visibility.Collapsed;
    }
}
private void ActualRow_PropertyChanged(
    object? sender,
    System.ComponentModel.PropertyChangedEventArgs e)
{
    if (e.PropertyName == "Qty")
    {
        UpdateActualTotal();
    }
}
private void UpdateActualTotal()
{
    _actualCost = _actualRows.Sum(x => x.Total);

    ActualTotalText.Text = _actualCost.ToString("N2");
}
private void GenerateBatchButton_Click(object sender, RoutedEventArgs e)
{
    if (_currentBom == null)
        return;

    if (_batchGenerated)
        return; // ✅ prevents duplicate generation

    if (!decimal.TryParse(BatchQtyTextBox.Text, out decimal qty))
        return;

    if (qty <= 0)
        return;

    // ✅ Generate ONLY ONCE
    _currentBatchNo = BatchService.GenerateBatchNumber();
    _batchGenerated = true;

    BatchNoTextBox.Text = _currentBatchNo;
    BatchDatePicker.SelectedDate = DateTime.Today;
}

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {

        }


private void SplitBatchButton_Click(object sender, RoutedEventArgs e)
{
    // SplitHintText.Visibility = Visibility.Collapsed;
    // SplitInputBorder.Visibility = Visibility.Visible;

    // SplitCountTextBox.Focus();
}


private void StartProductionButton_Click(object sender, RoutedEventArgs e)
{
    if (_currentBom == null)
    {
        MessageBox.Show("No BOM selected. Please select a product first.");
        return;
    }

    if (string.IsNullOrEmpty(_currentBatchNo))
    {
        MessageBox.Show("Batch not generated. Click 'Generate Batch' first.");
        return;
    }

    if (_actualRows == null || _actualRows.Count == 0)
    {
        MessageBox.Show("No material rows found. Load BOM again.");
        return;
    }

    if (_currentParentBatchId != 0)
    {
        MessageBox.Show("Production already started for this batch.");
        return;
    }

    decimal.TryParse(BatchQtyTextBox.Text, out decimal qty);
    // 1. CREATE BATCH (NOW SAVE)
    _currentParentBatchId = BatchService.CreateParentBatch(
        OrderNoTextBox.Text,
        _currentBatchNo,
        qty,
        BatchUnitComboBox.Text
    );

    // 2. SAVE MATERIAL REQUIREMENTS (PLANNED SNAPSHOT)
    BatchService.SaveBatchMaterials(
        _currentParentBatchId,
        _currentBom.Materials
    );

    // 3. CHANGE STATUS
    StatusText.Text = "In Progress";
    BatchStatusText.Text = "In Progress";

    // 4. LOCK FIELDS
    SetFormEnabled(false);
    SummaryActualQtyTextBox.IsEnabled = true;
    ActualRequirementGrid.IsEnabled = true;
    StartProductionButton.IsEnabled = false;
    HoldButton.IsEnabled = true;
    CompleteButton.IsEnabled = true;
    NewOrderButton.IsEnabled = false;
    RefreshButtonStates();
}


private void HoldButton_Click(object sender, RoutedEventArgs e)
{
    _isOnHold = !_isOnHold;

    if (_isOnHold)
    {
        // STATUS
        StatusText.Text = "On Hold";
        BatchStatusText.Text = "On Hold";

        // UPDATE DB
        if (_currentParentBatchId != 0)
        {
            BatchService.UpdateBatchStatus(
                _currentParentBatchId,
                "On Hold");
        }

        // LOCK EVERYTHING
        SetFormEnabled(false);

        // DISABLE COMPLETE
        CompleteButton.IsEnabled = false;

        // HOLD BUTTON STAYS ACTIVE
        HoldButton.IsEnabled = true;

        // CHANGE BUTTON TEXT
        HoldButton.Content = "Resume";
        RefreshButtonStates();
    }
    else
    {
        // STATUS
        StatusText.Text = "In Progress";
        BatchStatusText.Text = "In Progress";

        // UPDATE DB
        if (_currentParentBatchId != 0)
        {
            BatchService.UpdateBatchStatus(
                _currentParentBatchId,
                "In Progress");
        }

        // ENABLE ACTUALS ONLY
        ActualRequirementGrid.IsEnabled = true;

        // BUTTONS
        CompleteButton.IsEnabled = true;

        HoldButton.Content = "Hold";
        RefreshButtonStates();
    }
}

private void CompleteButton_Click(object sender, RoutedEventArgs e)
{
    if (_currentParentBatchId == 0)
        return;

    // =========================
    // VALIDATE FINAL ACTUAL QTY
    // =========================
    if (!decimal.TryParse(
        SummaryActualQtyTextBox.Text,
        out decimal final))
    {
        MessageBox.Show("Enter a valid actual output quantity.");
        return;
    }

    if (final <= 0)
    {
        MessageBox.Show("Actual output quantity must be greater than 0.");
        return;
    }

    // OPTIONAL MINIMUM
    if (final < 0.0000001m)
    {
        MessageBox.Show("Actual output quantity must be at least 0.0000001.");
        return;
    }

    // =========================
    // VALIDATE MATERIALS
    // =========================
    if (_actualRows.Any(x => x.Qty <= 0))
    {
        MessageBox.Show("Fill all actual quantities before completing.");
        return;
    }
    

    // REST OF YOUR CODE...

    // 1. SAVE ACTUALS
    BatchService.SaveActualMaterials(_currentParentBatchId, _actualRows);

    // 2. UPDATE STATUS
    BatchService.UpdateBatchStatus(_currentParentBatchId, "Completed");
    decimal.TryParse(
        SummaryActualQtyTextBox.Text,
        out decimal finalActualQty);

    BatchService.SaveProductionOrder(
        OrderNoTextBox.Text,
        OrderDatePicker.SelectedDate ?? DateTime.Today,
        _currentBom.Id,
        ProductTextBox.Text,
        decimal.Parse(PlannedQtyTextBox.Text),
        finalActualQty,
        UnitComboBox.Text,
        WarehouseComboBox.Text,
        "Completed",
        RemarksTextBox.Text
    );
    
    using var conn = DbService.GetConnection();
    conn.Open();

    using var tx = conn.BeginTransaction();

    try
    {
        foreach (var row in _actualRows)
        {   
            
            ItemRepository.DeductStock(
                conn,
                tx,
                row.ItemId,
                row.Qty,
                $"Production usage for batch {_currentBatchNo}",
                SessionContext.CurrentUserName,
                ActivityActions.Production
            );
        }

        tx.Commit();
    }
    catch (Exception ex)
    {
        tx.Rollback();

        MessageBox.Show(
            $"Stock deduction failed.\n\n" +
            $"Error: {ex.Message}\n\n" +
            $"Check item: {_actualRows.FirstOrDefault()?.Material}",
            "Production Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error
        );
    }

    // 3. CALCULATE VARIANCE / WASTAGE
    var variance = _actualRows.Select(actual =>
    {
        var planned = _currentBom.Materials
            .FirstOrDefault(p =>
                p.Material == actual.Material);

        decimal plannedQty =
            planned?.Qty ?? 0;

        decimal actualQty =
            actual.Qty;

        decimal difference =actualQty - plannedQty;

        decimal cost =difference * actual.Cost;

        return new
        {
            actual.Material,

            PlannedQty = plannedQty,

            ActualQty = actualQty,

            Variance = difference > 0
                        ? difference
                        : 0,
            Wastage = difference < 0
                        ? Math.Abs(difference)
                        : 0,

            CostImpact = cost >= 0
                                ? $" + KSh {cost:N2}"
                                :$" - KSh {Math.Abs(cost):N2}"

        };
    }).ToList();

    VarianceGrid.ItemsSource =variance;

    // 4. LOCK FORM
    SetFormEnabled(false);

    StatusText.Text = "Completed";
    BatchStatusText.Text = "Completed";

    // BUTTONS
    StartProductionButton.IsEnabled = false;
    HoldButton.IsEnabled = false;
    CompleteButton.IsEnabled = false;

    // ALLOW NEW ORDER AGAIN
    NewOrderButton.IsEnabled = true;

    RefreshButtonStates();
}
private void OrderNoTextBox_TextChanged(
    object sender,
    TextChangedEventArgs e)
{
    if (_isNew)
        return;

    string text =
        OrderNoTextBox.Text.Trim();

    if (string.IsNullOrWhiteSpace(text))
    {
        OrderListBox.Visibility =
            Visibility.Collapsed;

        return;
    }

    var list =
        BatchService.SearchOrders(text);

    OrderListBox.ItemsSource = list;

    OrderListBox.Visibility =
        list.Count > 0
            ? Visibility.Visible
            : Visibility.Collapsed;
}
private void OrderListBox_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
{
    if (OrderListBox.SelectedItem == null)
        return;

    var selected =
        (ProductionOrderLookup)
        OrderListBox.SelectedItem;

    OrderListBox.Visibility =
        Visibility.Collapsed;

    LoadProductionOrder(selected.OrderNo);
}
private void LoadProductionOrder(string orderNo)
{
    var order =
        BatchService.GetProductionOrder(orderNo);

    if (order == null)
        return;

    // HEADER
    OrderNoTextBox.Text = order.OrderNo;

    OrderDatePicker.SelectedDate =
        order.OrderDate;

    ProductTextBox.Text =
        order.ProductName;

    PlannedQtyTextBox.Text =
        order.PlannedQty.ToString();



    RemarksTextBox.Text =
        order.Remarks;

    StatusText.Text =
        order.Status;

    BatchStatusText.Text =
        order.Status;

    // LOAD BOM
    LoadBOM(order.BOMId);

    // LOAD BATCH
    var batch =
        BatchService.GetBatchInfo(order.OrderNo);

    if (batch != null)
    {
        _currentParentBatchId =
            batch.Id;

        _currentBatchNo =
            batch.BatchNo;

        _batchGenerated = true;

        BatchNoTextBox.Text =
            batch.BatchNo;

        BatchDatePicker.SelectedDate =
            batch.BatchDate;

        BatchQtyTextBox.Text =
            batch.PlannedQty.ToString();

        BatchUnitComboBox.Text =
            batch.Unit;
    }

    // UNIT
    UnitComboBox.Text =
        order.Unit;

    BatchUnitComboBox.Text =
        order.Unit;

    // WAREHOUSE
    WarehouseComboBox.Text =
        order.Warehouse;

    // LOAD ACTUAL MATERIALS
    _actualRows =
        BatchService.GetActualMaterials(
            _currentParentBatchId);

    foreach (var row in _actualRows)
    {
        row.PropertyChanged +=
            ActualRow_PropertyChanged;
    }

    ActualRequirementGrid.ItemsSource =
        _actualRows;

    UpdateActualTotal();
    SummaryActualQtyTextBox.Text =
     order.ActualQty.ToString();

    // LOAD VARIANCE GRID
    if (_currentBom != null)
    {
        var variance =
            _actualRows.Select(actual =>
            {
                var planned =
                    _currentBom.Materials
                        .FirstOrDefault(p =>
                            p.Material ==
                            actual.Material);

                decimal plannedQty =
                    planned?.Qty ?? 0;

                decimal actualQty =
                    actual.Qty;

                decimal difference =
                    actualQty - plannedQty;

                decimal cost =
                    difference * actual.Cost;

                return new
                {
                    actual.Material,

                    PlannedQty =
                        plannedQty,

                    ActualQty =
                        actualQty,

                    Variance =
                        difference > 0
                            ? difference
                            : 0,

                    Wastage =
                        difference < 0
                            ? Math.Abs(difference)
                            : 0,

                    CostImpact = cost >= 0
                                        ? $"+ KSh {cost:N2}"
                                        : $"- KSh {Math.Abs(cost):N2}"
                };
            }).ToList();

        VarianceGrid.ItemsSource =
            variance;
    }

    // UI STATE
    SetFormEnabled(false);

    // STATUS RULES
    switch (order.Status)
    {
        case "Draft":

            StartProductionButton.IsEnabled = true;
            HoldButton.IsEnabled = false;
            CompleteButton.IsEnabled = false;

            break;

        case "In Progress":

            ActualRequirementGrid.IsEnabled = true;

            StartProductionButton.IsEnabled = false;
            HoldButton.IsEnabled = true;
            CompleteButton.IsEnabled = true;

            break;

        case "On Hold":

            HoldButton.Content = "Resume";

            StartProductionButton.IsEnabled = false;
            HoldButton.IsEnabled = true;
            CompleteButton.IsEnabled = false;

            break;

        case "Completed":

            StartProductionButton.IsEnabled = false;
            HoldButton.IsEnabled = false;
            CompleteButton.IsEnabled = false;
            SummaryActualQtyTextBox.IsEnabled = false;

            break;
    }
    RefreshButtonStates();
}
private void ClearForm()
{
    // =========================
    // RESET FLAGS
    // =========================
    _isNew = false;
    _bomOutputQty = 0;
    _currentBom = null;

    _currentParentBatchId = 0;
    _batchGenerated = false;
    _currentBatchNo = "";
    _isOnHold = false;

    // =========================
    // CLEAR HEADER
    // =========================
    OrderNoTextBox.Clear();

    OrderDatePicker.SelectedDate =
        DateTime.Today;

    ProductTextBox.Clear();
    BOMTextBox.Clear();

    PlannedQtyTextBox.Clear();

    UnitComboBox.Items.Clear();
    UnitComboBox.Text = "";

    WarehouseComboBox.Text = "";

    RemarksTextBox.Clear();

    // =========================
    // CLEAR BATCH
    // =========================
    BatchNoTextBox.Clear();

    BatchDatePicker.SelectedDate =
        null;

    BatchQtyTextBox.Clear();

    BatchUnitComboBox.Items.Clear();
    BatchUnitComboBox.Text = "";

    // =========================
    // CLEAR SUMMARY
    // =========================
    SummaryPlannedQtyText.Text = "";
    SummaryActualQtyTextBox.Clear();

    PlannedTotalText.Text = "0.00";
    ActualTotalText.Text = "0.00";

    // =========================
    // CLEAR STATUS
    // =========================
    StatusText.Text = "Draft";
    BatchStatusText.Text = "Draft";

    HoldButton.Content = "Hold";

    // =========================
    // CLEAR GRIDS
    // =========================
    MaterialRequirementGrid.ItemsSource = null;

    _actualRows.Clear();

    ActualRequirementGrid.ItemsSource = null;

    VarianceGrid.ItemsSource = null;

    // =========================
    // CLEAR SEARCH LISTS
    // =========================
    ProductListBox.ItemsSource = null;
    ProductListBox.Visibility =
        Visibility.Collapsed;

    OrderListBox.ItemsSource = null;
    OrderListBox.Visibility =
        Visibility.Collapsed;

    // =========================
    // RESET FINALIZE UI
    // =========================
    QtyVarianceBorder.Visibility =
        Visibility.Collapsed;

    CostVarianceBorder.Visibility =
        Visibility.Collapsed;

    QtyVarianceText.Text = "";

    CostVarianceText.Text = "";

    // =========================
    // RESET PROGRESS
    // =========================
    ProductionProgressBar.Value = 0;

    ProgressText.Text = "0%";

    // =========================
    // RESET UI STATE
    // =========================
    ResetUIState();
    RefreshButtonStates();
}

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }
private void SendToSalesButton_Click(
    object sender,
    RoutedEventArgs e)
{
    decimal.TryParse(
        SummaryActualQtyTextBox.Text,
        out decimal actualQty);

    var win = new SalesSetupWindow(
        ProductTextBox.Text,
        BatchNoTextBox.Text,
        actualQty,
        _actualCost,
        UnitComboBox.Text,
        DateTime.Today
    );

    win.ShowDialog();
}
private void ApplyButtonState(Button btn)
{
    // DISABLED STATE
    if (!btn.IsEnabled)
    {
        btn.Opacity = 0.55;
        btn.Cursor = System.Windows.Input.Cursors.Arrow;

        return;
    }

    // ENABLED STATE
    btn.Opacity = 1;
    btn.Cursor = System.Windows.Input.Cursors.Hand;

    // REMOVE OLD EVENTS
    btn.MouseEnter -= Button_MouseEnter;
    btn.MouseLeave -= Button_MouseLeave;

    // ADD HOVER EVENTS
    btn.MouseEnter += Button_MouseEnter;
    btn.MouseLeave += Button_MouseLeave;
}
private Brush? _originalBrush;

private void Button_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
{
    if (sender is not Button btn)
        return;

    if (!btn.IsEnabled)
        return;

    _originalBrush = btn.Background;

    // LIGHT HOVER EFFECT
    btn.Opacity = 0.85;
}

private void Button_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
{
    if (sender is not Button btn)
        return;

    btn.Opacity = 1;
}
private void RefreshButtonStates()
{
    ApplyButtonState(NewOrderButton);

    ApplyButtonState(EditButton);
    ApplyButtonState(DeleteButton);
    ApplyButtonState(PrintButton);
    ApplyButtonState(RefreshButton);

    ApplyButtonState(GenerateBatchButton);
    ApplyButtonState(SplitBatchButton);

    ApplyButtonState(StartProductionButton);
    ApplyButtonState(HoldButton);
    ApplyButtonState(CompleteButton);
    ApplyButtonState(CancelButton);
    ApplyButtonState(SendToSalesButton);
}
    }
}