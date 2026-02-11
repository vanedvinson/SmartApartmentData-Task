using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Microsoft.Extensions.Configuration;
using SmartApartmentData.Geocode.Core.Interfaces;
using SmartApartmentData.Geocode.Core.Models;

namespace SmartApartmentData.Geocode.Infrastructure.DynamoDb
{
    public class DynamoDbGeocodeCacheRepository : IGeocodeCacheRepository
    {
        private readonly IAmazonDynamoDB _dynamoDb;
        private readonly string _tableName;

        public DynamoDbGeocodeCacheRepository(
        IAmazonDynamoDB dynamoDb,
        IConfiguration configuration)
        {
            _dynamoDb = dynamoDb;
            _tableName = configuration["DDB_TABLE_NAME"] ?? throw new InvalidOperationException("DynamoDB table name not configured.");
        }

        public async  Task<GeocodeCacheItem?> GetAsync(string key, CancellationToken cancellationToken)
        {
            var response = await _dynamoDb.GetItemAsync(new GetItemRequest
            {
                TableName = _tableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    { "pk", new AttributeValue { S = key } }
                }
            }, cancellationToken);

            if (!response.IsItemSet)
                return null;

            var item = response.Item;

            return new GeocodeCacheItem
            {
                Key = item["pk"].S,
                AddressRaw = item["AddressRaw"].S,
                ResponseJson = item["ResponseJson"].S,
                ExpiresAtEpoch = long.Parse(item["ExpiresAtEpoch"].N)
            };
        }

        public async Task SaveAsync(GeocodeCacheItem item, CancellationToken cancellationToken)
        {
            var request = new PutItemRequest
            {
                TableName = _tableName,
                Item = new Dictionary<string, AttributeValue>
                {
                    { "pk", new AttributeValue { S = item.Key } },
                    { "AddressRaw", new AttributeValue { S = item.AddressRaw } },
                    { "ResponseJson", new AttributeValue { S = item.ResponseJson } },
                    { "ExpiresAtEpoch", new AttributeValue { N = item.ExpiresAtEpoch.ToString() } }
                }
            };

            await _dynamoDb.PutItemAsync(request, cancellationToken);
        }

    }
}
