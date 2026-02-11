using Amazon.DynamoDBv2;
using Microsoft.Extensions.DependencyInjection;
using SmartApartmentData.Geocode.Core.Interfaces;
using SmartApartmentData.Geocode.Core.Services;
using SmartApartmentData.Geocode.Infrastructure.DynamoDb;
using SmartApartmentData.Geocode.Infrastructure.Google;

namespace SmartApartmentData.Geocode.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddGeocodeServices(this IServiceCollection services)
        {
            services.AddHttpClient<IGoogleGeocodeClient, GoogleGeocodeClient>();
            services.AddAWSService<IAmazonDynamoDB>();
            services.AddScoped<IGeocodeCacheRepository, DynamoDbGeocodeCacheRepository>();
            services.AddScoped<IGeocodeService, GeocodeService>();

            return services;
        }
    }
}
