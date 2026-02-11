namespace SmartApartmentData.Geocode.Core.Models
{
    public class GeocodeCacheItem
    {
        public string Key { get; set; } = string.Empty;
        public string AddressRaw { get; set; } = string.Empty;
        public string ResponseJson { get; set; } = string.Empty;
        public long ExpiresAtEpoch { get; set; }
    }
}
