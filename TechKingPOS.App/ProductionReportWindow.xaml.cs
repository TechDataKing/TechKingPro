using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

using TechKingPOS.App.Data;
using TechKingPOS.App.Models;
using TechKingPOS.App.Services;

namespace TechKingPOS.App
{
    public partial class ProductionReportWindow : Window
    {
        public ProductionReportWindow()
        {
            InitializeComponent();

            LoadProducts();
            LoadReports();
        }

        private void LoadProducts()
        {
            // LOAD PRODUCTS FROM DB
            // UsageProductComboBox.ItemsSource = ...
        }

        private void LoadReports()
        {
            LoadMaterialUsageReport();
            LoadProductionHistory();
            LoadCostPerProductReport();
            LoadWastageReport();
        }

        #region MATERIAL USAGE REPORT

private void LoadMaterialUsageReport()
{
    var from = UsageFromDatePicker.SelectedDate;
    var to = UsageToDatePicker.SelectedDate;
    var product = UsageProductComboBox.SelectedItem?.ToString();

    MaterialUsageGrid.ItemsSource =
        ProductionReport.GetMaterialUsage(from, to, product);
}

        private void LoadMaterialUsageReport_Click(object sender, RoutedEventArgs e)
        {
            LoadMaterialUsageReport();
        }

        #endregion

        #region PRODUCTION HISTORY

private void LoadProductionHistory()
{
    ProductionHistoryGrid.ItemsSource =
        ProductionReport.GetProductionHistory();
}

        #endregion

        #region COST REPORT

private void LoadCostPerProductReport()
{
    CostPerProductGrid.ItemsSource =
        ProductionReport.GetCostPerProduct();
}

        #endregion

        #region WASTAGE REPORT

private void LoadWastageReport()
{
    WastageGrid.ItemsSource =
        ProductionReport.GetWastage();
}

        #endregion

        #region EXPORTS

        private void ExportPdfButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Export PDF");
        }

        private void ExportExcelButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Export Excel");
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Print Report");
        }

        #endregion
    }
}