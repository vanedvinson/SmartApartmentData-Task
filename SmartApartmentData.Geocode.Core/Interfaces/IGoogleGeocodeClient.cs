namespace SmartApartmentData.Geocode.Core.Interfaces
{
    public interface IGoogleGeocodeClient
    {
        Task<string> GetGoogleGeocodeAsync(string address, CancellationToken cancellationToken);
    }
}
