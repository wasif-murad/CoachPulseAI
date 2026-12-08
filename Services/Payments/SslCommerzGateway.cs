using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace CoachPulseAI.Services.Payments;

public sealed class SslCommerzGateway
{
    private readonly HttpClient _http;
    private readonly SslCommerzOptions _options;
    public SslCommerzGateway(HttpClient http, IOptions<SslCommerzOptions> options) { _http = http; _options = options.Value; }
    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.StoreId) && !string.IsNullOrWhiteSpace(_options.StorePassword);

    public async Task<string?> CreateSessionAsync(string tranId, decimal amount, string customerName, string customerEmail, string customerPhone, string successUrl, string failUrl, string cancelUrl, string ipnUrl)
    {
        if (!IsConfigured) throw new InvalidOperationException("Payment gateway credentials are not configured.");
        using var form = new FormUrlEncodedContent(new Dictionary<string,string>
        {
            ["store_id"]=_options.StoreId, ["store_passwd"]=_options.StorePassword,
            ["total_amount"]=amount.ToString("0.00", CultureInfo.InvariantCulture), ["currency"]="BDT", ["tran_id"]=tranId,
            ["success_url"]=successUrl, ["fail_url"]=failUrl, ["cancel_url"]=cancelUrl, ["ipn_url"]=ipnUrl,
            ["cus_name"]=string.IsNullOrWhiteSpace(customerName)?"Customer":customerName,
            ["cus_email"]=string.IsNullOrWhiteSpace(customerEmail)?"customer@example.com":customerEmail,
            ["cus_add1"]="Bangladesh", ["cus_city"]="Chattogram", ["cus_country"]="Bangladesh",
            ["cus_phone"]=customerPhone, ["shipping_method"]="NO", ["product_name"]="Coaching fee",
            ["product_category"]="Education", ["product_profile"]="non-physical-goods", ["num_of_item"]="1"
        });
        using var response = await _http.PostAsync(_options.BaseUrl + "/gwprocess/v4/api.php", form);
        response.EnsureSuccessStatusCode();
        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var root = json.RootElement;
        var status = root.TryGetProperty("status", out var s) ? s.GetString() : null;
        var url = root.TryGetProperty("GatewayPageURL", out var u) ? u.GetString() : null;
        return string.Equals(status, "SUCCESS", StringComparison.OrdinalIgnoreCase) ? url : null;
    }

    public async Task<JsonDocument?> ValidateAsync(string validationId)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(validationId)) return null;
        var url = $"{_options.BaseUrl}/validator/api/validationserverAPI.php?val_id={Uri.EscapeDataString(validationId)}&store_id={Uri.EscapeDataString(_options.StoreId)}&store_passwd={Uri.EscapeDataString(_options.StorePassword)}&format=json";
        using var response = await _http.GetAsync(url);
        if (!response.IsSuccessStatusCode) return null;
        return await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
    }
}
