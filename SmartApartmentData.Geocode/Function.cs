using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmartApartmentData.Geocode.Core.Interfaces;
using SmartApartmentData.Geocode.Infrastructure.DependencyInjection;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace SmartApartmentData.Geocode
{
    public class Function
    {
        private static readonly ServiceProvider ServiceProvider = BuildServiceProvider();

        public async Task<APIGatewayProxyResponse> FunctionHandler(
        APIGatewayProxyRequest request,
        ILambdaContext context)
        {
            using var scope = ServiceProvider.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Function>>();


            try
            {
                var address = GetQueryParam(request, "address");

                if (string.IsNullOrWhiteSpace(address))
                {
                    return new APIGatewayProxyResponse
                    {
                        StatusCode = 400,
                        Body = "Missing required query parameter: address"
                    };
                }

                logger.LogInformation("Geocode request received. Address length={Length}", address.Length);

                var service = scope.ServiceProvider.GetRequiredService<IGeocodeService>();
                var json = await service.GetGeocodeAsync(address, CancellationToken.None);

                return new APIGatewayProxyResponse
                {
                    StatusCode = 200,
                    Body = json,
                    Headers = new Dictionary<string, string>
                    {
                        ["Content-Type"] = "application/json"
                    }
                };
            }
            catch (ArgumentException ex)
            {
                logger.LogWarning(ex, "Bad request.");
                return new APIGatewayProxyResponse { StatusCode = 400, Body = ex.Message };
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Google request failed.");
                return new APIGatewayProxyResponse
                {
                    StatusCode = 502,
                    Body = "Google service error."
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled error.");
                return new APIGatewayProxyResponse
                {
                    StatusCode = 500,
                    Body = "Internal server error."
                };
            }

        }

        private static string? GetQueryParam(APIGatewayProxyRequest request, string key)
        {
            if (request.QueryStringParameters != null &&
                request.QueryStringParameters.TryGetValue(key, out var value))
            {
                return value;
            }

            return null;
        }

        private static ServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();

            // Config from env vars
            var configuration = new ConfigurationBuilder()
                .AddEnvironmentVariables()
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            // Logging -> CloudWatch
            services.AddLogging(builder => builder.AddConsole());

            // Your registrations from Infrastructure
            services.AddGeocodeServices();

            return services.BuildServiceProvider();
        }
    }
}
