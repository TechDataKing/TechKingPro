using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

using TechKingPOS.App.Data;
using TechKingPOS.App.Models;
using TechKingPOS.App.Security;
using TechKingPOS.App.Services;

namespace TechKingPOS.App
{
    public partial class MaterialConsumptionAnchorWindow : Window
    {   
        private bool _isSelectingItem = false;
        public MaterialConsumptionAnchorWindow()
        {
            InitializeComponent();

            InitializeControls();
            LoadCurrentUser();
        }
private void LoadCurrentUser()
{
    LastUpdatedByText.Text =
        SessionContext.CurrentUserName
        ?? "Unknown";
}
private void LoadConsumptionUnits(
    ConsumptionType type)
{
    ConsumptionUnitCombo.Items.Clear();

    List<string> units =
        UnitDefinitionService.GetUnits(type);

    foreach (string unit in units)
    {
        ConsumptionUnitCombo.Items.Add(unit);
    }

    if (ConsumptionUnitCombo.Items.Count > 0)
    {
        ConsumptionUnitCombo.SelectedIndex = 0;
    }
}

        private void InitializeControls()
        {
             ConsumptionTypeCombo.SelectedIndex = 0;

            LoadConsumptionUnits(
                 ConsumptionType.DirectCount);
            // DIMENSION UNIT DEFAULTS
            LengthUnitCombo.SelectedIndex = 2;
            WidthUnitCombo.SelectedIndex = 2;
            HeightUnitCombo.SelectedIndex = 2;

            // INITIAL DIMENSION STATE
            UpdateDimensionState();

            // INITIAL PREVIEW
            UpdatePreview();
        }

        // =========================================================
        // TYPE CHANGED
        // =========================================================
private void ConsumptionTypeCombo_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
{
    if (!IsLoaded)
        return;

ConsumptionType type =
    (ConsumptionType)
    ConsumptionTypeCombo.SelectedIndex;


    LoadConsumptionUnits(type);

    UpdateDimensionState();

    UpdatePreview();
}
private void ConsumptionUnitCombo_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
{
    if (!IsLoaded)
        return;

    UpdatePreview();
}

        // =========================================================
        // ENABLE / DISABLE DIMENSIONS
        // =========================================================
private void UpdateDimensionState()
{
    ConsumptionType type =
        (ConsumptionType)
        ConsumptionTypeCombo.SelectedIndex;

    ConsumptionRule rule =
        ConsumptionRuleService.GetRule(type);

    // =====================================
    // ENABLE / DISABLE
    // =====================================

    LengthTextBox.IsEnabled =
        rule.RequiresLength;

    WidthTextBox.IsEnabled =
        rule.RequiresWidth;

    HeightTextBox.IsEnabled =
        rule.RequiresHeight;

    LengthUnitCombo.IsEnabled =
        rule.RequiresLength;

    WidthUnitCombo.IsEnabled =
        rule.RequiresWidth;

    HeightUnitCombo.IsEnabled =
        rule.RequiresHeight;

    // =====================================
    // CLEAR DISABLED VALUES
    // =====================================

    if (!rule.RequiresLength)
    {
        LengthTextBox.Clear();

        LengthUnitCombo.SelectedIndex = 2;
    }

    if (!rule.RequiresWidth)
    {
        WidthTextBox.Clear();

        WidthUnitCombo.SelectedIndex = 2;
    }

    if (!rule.RequiresHeight)
    {
        HeightTextBox.Clear();

        HeightUnitCombo.SelectedIndex = 2;
    }
}        
        private void CalculatePreview(
            object sender,
            TextChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            UpdatePreview();
        }

        // =========================================================
        // UPDATE PREVIEW
        // =========================================================
        private void UpdatePreview()
        {
            if (QuantityPerUnitTextBox == null)
                return;

            string qty = QuantityPerUnitTextBox.Text;

            if (string.IsNullOrWhiteSpace(qty))
                qty = "0";

            string unit = "";

            if (ConsumptionUnitCombo.SelectedItem != null)
            {
                unit = ConsumptionUnitCombo.Text;
            }

            PreviewText.Text =
                $"1 Inventory Unit = {qty} {unit}";

            AnchorPreviewText.Text =
                $"1 Inventory Unit = {qty} {unit}";

            SIResultText.Text =
                $"{qty} {unit}";
        }

 // =========================================================
// SEARCH ITEMS
// =========================================================
private void ItemNameTextBox_TextChanged(
    object sender,
    TextChangedEventArgs e)
{
    if (_isSelectingItem)
        return;

    string text = ItemNameTextBox.Text.Trim();

    if (string.IsNullOrWhiteSpace(text))
    {
        SearchBorder.Visibility = Visibility.Collapsed;
        SearchListBox.ItemsSource = null;
        return;
    }

    List<ItemLookup> items =
        ItemRepository.SearchItems(text);

    SearchListBox.ItemsSource = items;

    SearchBorder.Visibility =
        items.Count > 0
        ? Visibility.Visible
        : Visibility.Collapsed;
}

// =========================================================
// ITEM SELECTED
// =========================================================
private void SearchListBox_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
{
    if (SearchListBox.SelectedItem is not ItemLookup item)
        return;

    _isSelectingItem = true;

    ItemNameTextBox.Text = item.Name;

    ItemCodeTextBox.Text =
        item.Id.ToString();

    InventoryUnitTextBox.Text =
        item.UnitType;

    UnitSymbolTextBox.Text =
        item.UnitType;

    SearchBorder.Visibility =
        Visibility.Collapsed;

    SearchListBox.SelectedItem = null;

    _isSelectingItem = false;

    UpdatePreview();
}
private void SaveAnchor_Click(
    object sender,
    RoutedEventArgs e)
{
    if (!int.TryParse(
        ItemCodeTextBox.Text,
        out int itemId))
    {
        MessageBox.Show(
            "Select an item first.");

        return;
    }

    decimal.TryParse(
        QuantityPerUnitTextBox.Text,
        out decimal qty);

    decimal.TryParse(
        LengthTextBox.Text,
        out decimal length);

    decimal.TryParse(
        WidthTextBox.Text,
        out decimal width);

    decimal.TryParse(
        HeightTextBox.Text,
        out decimal height);

    ItemAnchor anchor = new ItemAnchor
    {
        BranchId = SessionContext.EffectiveBranchId,
        CreatedBy = SessionContext.CurrentUserName,

        ItemId = itemId,

        InventoryUnit =
            InventoryUnitTextBox.Text,

        ConsumptionUnit =
            ConsumptionUnitCombo.Text,

        ConsumptionType =
            (ConsumptionType)
            ConsumptionTypeCombo.SelectedIndex,

        QtyPerInventoryUnit = qty,

        Length =
            string.IsNullOrWhiteSpace(
                LengthTextBox.Text)
            ? null
            : length,

        Width =
            string.IsNullOrWhiteSpace(
                WidthTextBox.Text)
            ? null
            : width,

        Height =
            string.IsNullOrWhiteSpace(
                HeightTextBox.Text)
            ? null
            : height,

        LengthUnit =
            (LengthUnitCombo.SelectedItem
            as ComboBoxItem)
            ?.Content
            ?.ToString(),

        WidthUnit =
            (WidthUnitCombo.SelectedItem
            as ComboBoxItem)
            ?.Content
            ?.ToString(),

        HeightUnit =
            (HeightUnitCombo.SelectedItem
            as ComboBoxItem)
            ?.Content
            ?.ToString()
    };

    ItemAnchor? existing =
        ItemAnchorRepository.GetByItemId(itemId);

    if (existing != null)
    {
        anchor.Id = existing.Id;

        ItemAnchorRepository.UpdateAnchor(anchor);

        MessageBox.Show(
            "Anchor updated successfully.");
        ResetForm();
    }
    else
    {
        ItemAnchorRepository.InsertAnchor(anchor);

        MessageBox.Show(
            "Anchor saved successfully.");
        ResetForm();
    }
}
private void ResetForm()
{
    // ITEM
    ItemCodeTextBox.Clear();
    ItemNameTextBox.Clear();

    InventoryUnitTextBox.Clear();
    UnitSymbolTextBox.Clear();

    // CONSUMPTION
    ConsumptionTypeCombo.SelectedIndex = 0;
    ConsumptionUnitCombo.SelectedIndex = 0;

    // QUANTITY
    QuantityPerUnitTextBox.Text = "1";

    // DIMENSIONS
    LengthTextBox.Clear();
    WidthTextBox.Clear();
    HeightTextBox.Clear();

    LengthUnitCombo.SelectedIndex = 2;
    WidthUnitCombo.SelectedIndex = 2;
    HeightUnitCombo.SelectedIndex = 2;

    // SEARCH
    SearchListBox.ItemsSource = null;
    SearchBorder.Visibility = Visibility.Collapsed;

    // RESET STATES
    UpdateDimensionState();

    // RESET PREVIEW
    UpdatePreview();

    // FOCUS
    ItemNameTextBox.Focus();
}
private void CancelAnchor_Click(object sender, RoutedEventArgs e){
    ResetForm();
}       
    }
}