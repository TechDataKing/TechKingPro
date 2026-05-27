using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;

using TechKingPOS.App.Data;
using TechKingPOS.App.Models;

namespace TechKingPOS.App.Services {


public class SmsListener
{
    private HttpListener _listener;

    public void Start()
    {
        _listener = new HttpListener();

        _listener.Prefixes.Add("http://+:5000/api/sms/");
        _listener.Start();

        Task.Run(() => Listen());
    }

    private async Task Listen()
    {
        while (true)
        {
            var context = await _listener.GetContextAsync();
            var request = context.Request;

            using (var reader = new StreamReader(request.InputStream))
            {
                var body = await reader.ReadToEndAsync();

                Console.WriteLine("SMS RECEIVED:");
                Console.WriteLine(body);

                ProcessSms(body);
            }

            var response = context.Response;
            var buffer = Encoding.UTF8.GetBytes("OK");

            response.ContentLength64 = buffer.Length;
            await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }
    }
private void SaveMessage(string message, string code, decimal amount, string sender)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    var cmd = conn.CreateCommand();
    cmd.CommandText = @"
        INSERT INTO MpesaMessages 
        (MessageText, MpesaCode, ExtractedAmount, ExtractedAccount)
        VALUES (@msg, @code, @amount, @sender)";

    cmd.Parameters.AddWithValue("@msg", message);
    cmd.Parameters.AddWithValue("@code", code);
    cmd.Parameters.AddWithValue("@amount", amount);
    cmd.Parameters.AddWithValue("@sender", sender);

    cmd.ExecuteNonQuery();
}
private void ProcessSms(string body)
{
    var parsed = ParseMpesaMessage(body);
    SaveMessage(body, parsed.Code ?? "", parsed.Amount, parsed.Sender ?? "");
    if (parsed.Amount <= 0 || string.IsNullOrEmpty(parsed.Code))
        return;

    if (MpesaCodeExists(parsed.Code))
    {
        Console.WriteLine("Duplicate Mpesa message ignored.");
        return;
    }

    // ✅ Save first
    //SaveMessage(body, parsed.Code, parsed.Amount, parsed.Sender);

    // ✅ SMART AUTO MATCH
    var matches = SalesRepository.GetPendingByAmount(parsed.Amount);

    if (matches.Count == 1)
    {
        var sale = matches.First();

        SalesRepository.CompleteMpesaSale(
            sale.Receipt,
            parsed.Amount,
            parsed.Code
        );
        if (PendingReceiptStore.Data.TryGetValue(sale.Receipt, out var data))
        {
            var receiptText = ReceiptBuilder.Build(
                data.Items,
                data.Payment,
                sale.Receipt,
                data.Cashier,
                ReceiptMode.Original
            );

            PrintService.PrintReceiptText(receiptText, "Receipt",1);

            PendingReceiptStore.Data.Remove(sale.Receipt);
        }

        MarkMessageAsUsedByCode(parsed.Code);

        Console.WriteLine("✅ Auto-matched & completed");
    }
    else if (matches.Count > 1)
    {
        Console.WriteLine("⚠ Multiple matches → manual selection required");
    }
    else
    {
        Console.WriteLine("⚠ No matching sale found");
    }
}

public class MpesaParsed
{
    public string Code { get; set; }
    public decimal Amount { get; set; }
    public string Sender { get; set; }
}

public static MpesaParsed ParseMpesaMessage(string message)
{
    var result = new MpesaParsed();

    // Extract transaction code
    var codeMatch = Regex.Match(message, @"\b([A-Z0-9]{6,})\b");
    if (codeMatch.Success)
        result.Code = codeMatch.Groups[1].Value;

    // Extract amount
    var amountMatch = Regex.Match(message, @"Ksh([\d,]+\.\d{2})");
    if (amountMatch.Success)
        result.Amount = decimal.Parse(amountMatch.Groups[1].Value.Replace(",", ""));

    // Extract sender (optional)
    var senderMatch = Regex.Match(message, @"from (.+?) on");
    if (senderMatch.Success)
        result.Sender = senderMatch.Groups[1].Value;

    return result;
}
private void MarkMessageAsUsedByCode(string code)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    var cmd = conn.CreateCommand();
    cmd.CommandText = "UPDATE MpesaMessages SET IsUsed = 1 WHERE MpesaCode = @code";
    cmd.Parameters.AddWithValue("@code", code);

    cmd.ExecuteNonQuery();
}
private bool MpesaCodeExists(string code)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM MpesaMessages WHERE MpesaCode = @code";
    cmd.Parameters.AddWithValue("@code", code);

    return (int)cmd.ExecuteScalar() > 0;
}
}
}