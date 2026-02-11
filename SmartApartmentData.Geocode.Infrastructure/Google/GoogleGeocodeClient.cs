using Microsoft.Extensions.Configuration;
using SmartApartmentData.Geocode.Core.Interfaces;


namespace SmartApartmentData.Geocode.Infrastructure.Google
{
    public class GoogleGeocodeClient : IGoogleGeocodeClient
    {

        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GoogleGeocodeClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GOOGLE_API_KEY"] ?? throw new InvalidOperationException("Google API key not configured.");
        }

        public async Task<string> GetGoogleGeocodeAsync(string address, CancellationToken cancellationToken)
        {
            var encodedAddress = Uri.EscapeDataString(address);

            var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={encodedAddress}&key={_apiKey}";

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {

                throw new HttpRequestException($"Google Geocoding API failed with status {response.StatusCode}");
            }

            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
    }
}
