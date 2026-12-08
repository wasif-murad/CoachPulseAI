namespace CoachPulseAI.Services.Payments;

public sealed class SslCommerzOptions
{
    public string StoreId { get; set; } = "";
    public string StorePassword { get; set; } = "";
    public bool IsSandbox { get; set; } = true;
    public string BaseUrl => IsSandbox ? "https://sandbox.sslcommerz.com" : "https://securepay.sslcommerz.com";
}
