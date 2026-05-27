public class MpesaMessage
{
    public int Id { get; set; }
    public string Code { get; set; }
    public decimal Amount { get; set; }
    public string Sender { get; set; }

    public bool IsSelected { get; set; } // 🔥 radio binding
}