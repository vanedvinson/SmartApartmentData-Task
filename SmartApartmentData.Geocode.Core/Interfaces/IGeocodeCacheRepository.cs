using SmartApartmentData.Geocode.Core.Models;

namespace SmartApartmentData.Geocode.Core.Interfaces
{
    public interface IGeocodeCacheRepository
    {
        Task<GeocodeCacheItem?> GetAsync(string key, CancellationToken cancellationToken);

        Task SaveAsync(GeocodeCacheItem item, CancellationToken cancellationToken);
    }
}
