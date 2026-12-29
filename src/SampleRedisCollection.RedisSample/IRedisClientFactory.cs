using StackExchange.Redis;

namespace SampleRedisCollection.RedisSample;

public interface IRedisClientFactory
{
	IDatabase GetDatabase();

	ConnectionMultiplexer GetConnectionMultiplexer();
}
