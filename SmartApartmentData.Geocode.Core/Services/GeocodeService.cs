using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SmartApartmentData.Geocode.Core.Interfaces;
using SmartApartmentData.Geocode.Core.Models;

namespace SmartApartmentData.Geocode.Core.Services
{
    public class GeocodeService : IGeocodeService
    {
        private readonly IGeocodeCacheRepository _cacheRepository;
        private readonly IGoogleGeocodeClient _googleClient;
        private readonly ILogger<GeocodeService> _logger;

        private readonly int _cacheTtlDays;

        public GeocodeService(IGeocodeCacheRepository cacheRepository, IGoogleGeocodeClient googleClient, ILogger<GeocodeService> logger, IConfiguration configuration)
        {
            _cacheRepository = cacheRepository;
            _googleClient = googleClient;
            _logger = logger;

            _cacheTtlDays = int.TryParse(configuration["CACHE_TTL_DAYS"], out var days) ? days : 30;
        }

        public async Task<string> GetGeocodeAsync(string address, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be null or empty.", nameof(address));

            var normalizedAddress = address.Trim().ToLowerInvariant();
            var key = GenerateCacheKey(normalizedAddress);

            var cached = await _cacheRepository.GetAsync(key, cancellationToken);
            var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            if (cached != null && cached.ExpiresAtEpoch > nowEpoch)
            {
                _logger.LogInformation("CACHE HIT key={Key} expiresAt={ExpiresAt}", key, cached.ExpiresAtEpoch);
                return cached.ResponseJson;
            }

            _logger.LogInformation("CACHE MISS key={Key}. Calling Google.", key);

            var googleResponse = await _googleClient.GetGoogleGeocodeAsync(address, cancellationToken);

            var expiresAt = DateTimeOffset.UtcNow.AddDays(_cacheTtlDays).ToUnixTimeSeconds();

            var item = new GeocodeCacheItem
            {
                Key = key,
                AddressRaw = address,
                ResponseJson = googleResponse,
                ExpiresAtEpoch = expiresAt
            };

            await _cacheRepository.SaveAsync(item, cancellationToken);

            _logger.LogInformation("CACHE SAVE key={Key} expiresAt={ExpiresAt}", key, expiresAt);

            return googleResponse;

        }

        private string GenerateCacheKey(string normalizedAddress)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(normalizedAddress));

            return Convert.ToHexString(bytes);
        }
    }
}
