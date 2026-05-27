using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TechKingPOS.App.Models;
using TechKingPOS.App.Data;
using TechKingPOS.App.Security;


namespace TechKingPOS.App.Services
{
    public static class ReceiptBuilder
    {
        private static int GetReceiptWidth()
        {
            var size = SettingsCache.Current?.PaperSize;
            return size == "80mm" ? 48 : 32;
        }

        private const int MinReceiptLines = 26;
        private const int FooterLines = 2;

        public static string Build(
            IEnumerable<SaleItem> items,
            PaymentResult payment,
            string receiptNumber,
            string cashier,
            ReceiptMode mode)
        {
            string label = mode switch
            {
                ReceiptMode.Original => "*** ORIGINAL ***",
                ReceiptMode.Copy => "*** COPY ***",
                ReceiptMode.Duplicate => "*** DUPLICATE ***",
                _ => ""
            };

            
            var sb = new StringBuilder();
            int width = GetReceiptWidth();
            decimal totalQty = items.Sum(i => i.Quantity);

            sb.AppendLine(Center(label, width));
decimal balanceBroughtForward = 0m;
decimal totalBalance = 0m;

// ================= DUPLICATE =================
if (mode == ReceiptMode.Duplicate)
{
    balanceBroughtForward = payment.BalanceBefore;
    totalBalance = payment.Balance + balanceBroughtForward;
}
// ================= ORIGINAL / COPY =================
else if (mode == ReceiptMode.Original || mode == ReceiptMode.Copy)
{
    // ALWAYS use stored values from transaction
    balanceBroughtForward = payment.BalanceBefore;
    totalBalance = payment.Balance + balanceBroughtForward;
}
// ================= QUICK SALES =================
else if (payment.IsQuickCash)
{
    balanceBroughtForward = 0;
    totalBalance = 0;
}

// ================= HEADER =================
// ================= HEADER =================
var settings = SettingsCache.Current;

// LOGO PLACEHOLDER (only shows if enabled)
if (settings?.ShowLogoOnReceipt == true)
{
    sb.AppendLine(Center("[LOGO]", width));
    sb.AppendLine();
}

// BUSINESS NAME
if (!string.IsNullOrWhiteSpace(settings?.BusinessName))
{
    var nameLines = WrapText(settings.BusinessName.ToUpper(), width);

    foreach (var line in nameLines)
    {
        sb.AppendLine(Center(line, width));
    }
}

// LOCATION
if (!string.IsNullOrWhiteSpace(settings?.PhysicalAddress))
{
    var addrLines = WrapText(settings.PhysicalAddress, width);

    foreach (var line in addrLines)
    {
        sb.AppendLine(Center(line, width));
    }
}

sb.AppendLine();

// CONTACT DETAILS
if (!string.IsNullOrWhiteSpace(settings?.Phone))
{
    sb.AppendLine($" Tel: {Trim(settings.Phone, width - 6)}");
}

if (!string.IsNullOrWhiteSpace(settings?.SecondaryPhone))
{
    sb.AppendLine($" Alt: {Trim(settings.SecondaryPhone, width - 6)}");
}

if (!string.IsNullOrWhiteSpace(settings?.Email))
{
    sb.AppendLine($" Email: {Trim(settings.Email, width - 8)}");
}

sb.AppendLine();
sb.AppendLine(Line(width));

// RECEIPT META
sb.AppendLine($"Receipt #: {receiptNumber}");
sb.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}");

// CASHIER
if (settings?.ShowCashierOnReceipt == true)
{
    string cashierName = !string.IsNullOrWhiteSpace(cashier)
        ? cashier
        : (string.IsNullOrWhiteSpace(UserSession.UserName)
            ? "UNKNOWN"
            : UserSession.UserName.Trim().Split(' ')[0]);

    sb.AppendLine($"Cashier: {cashierName}");
}

sb.AppendLine(Line(width));

                    // ================= ITEMS =================
            sb.AppendLine("ITEM            QTY   PRICE   TOTAL");
            sb.AppendLine(Line(width));

            foreach (var i in items)
            {
                sb.AppendLine(
                    $"{Trim(i.Name, 15),-15}" +
                    $"{i.Quantity,5}" +
                    $"{i.Price,8:0}" +
                    $"{i.Total,8:0}"
                );
            }

            sb.AppendLine(Line(width));

            // ================= TOTALS =================
            sb.AppendLine($"Items:{totalQty,22}");
            sb.AppendLine($"Subtotal:{payment.Subtotal,18:0.00}");

            if (payment.Discount > 0)
                sb.AppendLine($"Discount:{-payment.Discount,18:0.00}");

            if (settings?.VatEnabled == true && payment.Vat > 0)
            {
                sb.AppendLine(
                    $"VAT ({settings.VatPercent:0.#}%):{payment.Vat,18:0.00}"
                );
            }
            sb.AppendLine(Line(width));
            sb.AppendLine($"TOTAL:{payment.Total,22:0.00}");


            sb.AppendLine(Line(width));

            // ================= PAYMENT =================
            BuildPaymentSection(sb, payment, balanceBroughtForward, totalBalance);
            sb.AppendLine(Line(width));
            sb.AppendLine();
            if (settings?.SignReceipt==true)
            {
            sb.AppendLine($"Prepared By: {cashier}");
            sb.AppendLine("Sign: ________________________");
            sb.AppendLine();
            sb.AppendLine("Received By:__________________");
            sb.AppendLine("Sign: ________________________");
            }
            // ===== FORCE MIN HEIGHT =====
            int contentLines = sb
                .ToString()
                .Split('\n', StringSplitOptions.None)
                .Length;

            int targetLines = MinReceiptLines - FooterLines;

            while (contentLines
 < targetLines)
            {
                sb.AppendLine();
                contentLines++;
            }
            

// ================= FOOTER =================
    if (!string.IsNullOrWhiteSpace(settings?.ReceiptFooter))
    {
        sb.AppendLine(Center(Trim(settings.ReceiptFooter, width),width));
    }
            sb.AppendLine(Center("© TechKing",width));

            return sb.ToString();
        }

        // =========================================================

        private static void BuildPaymentSection(
            StringBuilder sb,
            PaymentResult payment,
            decimal balanceBroughtForward,
            decimal totalBalance)
        {
            bool hasCash = payment.CashAmount > 0;
            bool hasMpesa = payment.MpesaAmount > 0;

            bool isCreditSale =
                payment.Balance > 0 &&
                !string.IsNullOrWhiteSpace(payment.CustomerName);

            // ================= DEBT PAYMENT =================
            if (payment.IsDebtPayment)
            {
                sb.AppendLine("Payment: DEBT PAYMENT");
                sb.AppendLine($"Prev Bal:{balanceBroughtForward,18:0.00}");
                sb.AppendLine($"Paid Now:{payment.CreditPaid,20:0.00}");
                sb.AppendLine($"Total Bal:{payment.TotalBalance,19:0.00}");

                sb.AppendLine($"Customer: {payment.CustomerName}");
                sb.AppendLine($"Phone: {payment.Phone}");

                return;
            }

            // ================= CREDIT SALE =================
            if (isCreditSale)
            {
                sb.AppendLine("Payment: CREDIT SALE");
                sb.AppendLine($"Prev Bal:{balanceBroughtForward,18:0.00}");
                sb.AppendLine($"Paid:{payment.AmountPaid,22:0.00}");
                sb.AppendLine($"New Debt:{payment.Balance,20:0.00}");
                sb.AppendLine($"Total Bal:{totalBalance,19:0.00}");

                sb.AppendLine($"Customer: {payment.CustomerName}");
                sb.AppendLine($"Phone: {payment.Phone}");

                return;
            }

            // ================= MIXED =================
            if (hasCash && hasMpesa)
            {
                sb.AppendLine("Payment: MIXED");
                sb.AppendLine($"Cash:{payment.CashAmount,23:0.00}");
                sb.AppendLine($"Mpesa:{payment.MpesaAmount,21:0.00}");
                sb.AppendLine($"Paid:{payment.AmountPaid,23:0.00}");
                sb.AppendLine($"Change:{payment.Change,20:0.00}");
                return;
            }

            // ================= MPESA =================
            if (hasMpesa)
            {
                sb.AppendLine("Payment: MPESA");
                sb.AppendLine($"Amount Paid:{payment.AmountPaid,15:0.00}");
                sb.AppendLine("Change: 0.00");
                return;
            }

            // ================= CASH =================
            sb.AppendLine("Payment: CASH");
            sb.AppendLine($"Amount Paid:{payment.AmountPaid,15:0.00}");
            sb.AppendLine($"Change:{payment.Change,20:0.00}"); 
      }

        // ================= HELPERS =================
        private static string Line(int width)
            => new string('-', width);

        private static string Center(string text, int width)
        {
            int pad = Math.Max(0, (width - text.Length) / 2);
            return new string(' ', pad) + text;
        }


        private static string Trim(string text, int max)
            => string.IsNullOrEmpty(text)
                ? string.Empty
                : text.Length <= max ? text : text[..max];

private static List<string> WrapText(string text, int maxWidth)
{
    var lines = new List<string>();

    if (string.IsNullOrWhiteSpace(text))
        return lines;

    var words = text.Split(' ');
    var currentLine = "";

    foreach (var word in words)
    {
        if ((currentLine + " " + word).Trim().Length > maxWidth)
        {
            lines.Add(currentLine.Trim());
            currentLine = word;
        }
        else
        {
            currentLine += " " + word;
        }
    }

    if (!string.IsNullOrWhiteSpace(currentLine))
        lines.Add(currentLine.Trim());

    return lines;
}
    }
}