using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

using TechKingPOS.App.Data;
using TechKingPOS.App.Models;
using TechKingPOS.App.Services;
//using TechKingPOS.App.Data;

namespace TechKingPOS.App
{
    public partial class PendingWindow : Window
    {
        private List<MpesaMessage> Messages = new();
        private List<PendingSale> PendingSales = new();

        DispatcherTimer timer = new DispatcherTimer();
        private string _targetReceipt;
        public PendingWindow(string receipt)
        {
            InitializeComponent();
            _targetReceipt = receipt; 

            LoadData();

            timer.Interval = TimeSpan.FromSeconds(5);
            timer.Tick += (s, e) => LoadData();
            timer.Start();
        }

        // 🔥 LOAD DATA INTO GRIDS
        private void LoadData()
        {   
            try{
            Messages = MpesaRepository.GetUnusedMessages();
            PendingSales = SalesRepository.GetPendingSales();

            MessagesGrid.ItemsSource = Messages;
            PendingGrid.ItemsSource = PendingSales;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data: " + ex.Message);
            }
        }

private void Match_Click(object sender, RoutedEventArgs e)
{
    var selectedMsg = MessagesGrid.SelectedItem as MpesaMessage;

    if (selectedMsg == null)
    {
        MessageBox.Show("Select a message first.");
        return;
    }

    // 🔥 GET THE EXACT SALE
    var sale = SalesRepository.GetSaleByReceipt(_targetReceipt);

    if (sale == null)
    {
        MessageBox.Show("Sale not found.");
        return;
    }

    // ✅ HUMAN GUARD
    if (selectedMsg.Amount != sale.Total)
    {
        MessageBox.Show("⚠ Amount does not match this sale.");
        return;
    }

    // ✅ COMPLETE SALE
    SalesRepository.CompleteMpesaSale(
        sale.Receipt,
        selectedMsg.Amount,
        selectedMsg.Code
    );

    MarkMessageAsUsed(selectedMsg.Id);

    // 🔥 BUILD + PRINT (CORRECT ORDER)
    if (PendingReceiptStore.Data.TryGetValue(_targetReceipt, out var data))
    {
        var receiptText = ReceiptBuilder.Build(
            data.Items,
            data.Payment,
            _targetReceipt,
            data.Cashier,
            ReceiptMode.Original
        );

        PrintService.PrintReceiptText(receiptText, "Receipt",1);

        // ✅ clean memory
        PendingReceiptStore.Data.Remove(_targetReceipt);
    }
    else
    {
        MessageBox.Show("Receipt data not found.");
    }

    MessageBox.Show("Sale completed successfully.");

    this.Close(); // ✅ CLOSE WINDOW
}
private void MessagesGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
{
    foreach (var msg in Messages)
        msg.IsSelected = false;

    if (MessagesGrid.SelectedItem is MpesaMessage selected)
        selected.IsSelected = true;
}


        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // 🔥 MARK MESSAGE USED
        private void MarkMessageAsUsed(int id)
        {
            MpesaRepository.MarkAsUsed(id);
        }
        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();
            base.OnClosed(e);
        }
    }
}