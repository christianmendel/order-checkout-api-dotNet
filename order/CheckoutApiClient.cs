using System.Text;
using System.Text.Json;

namespace order
{
    public class CheckoutApiClient
    {
        private readonly HttpClient _httpClient;

        public CheckoutApiClient(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(config["ServiceUrls:CheckoutApi"]);
        }

        public async Task NotifyCheckoutAsync(object order)
        {
            var json = JsonSerializer.Serialize(order);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/checkout/notify", content);
            response.EnsureSuccessStatusCode();
        }
    }
}
