using System.Text.Json;
using SampleRedisCollection.RedisSample.ViewModels;
using StackExchange.Redis;

namespace SampleRedisCollection.RedisSample.Models;

/// <summary>
/// A user found in a Redis list, set or sorted set, with the stored value and its position.
/// </summary>
internal sealed record UserEntry(UserModel User, RedisValue Value, int Index)
{
	public UserViewModel ToViewModel() => new(
		Account: User.Account,
		Name: User.Name);

	/// <summary>
	/// Finds the first user with the account, ignoring case. These Redis types cannot look up a user by key.
	/// </summary>
	public static UserEntry? Find(RedisValue[] redisValues, string account)
	{
		for (var index = 0; index < redisValues.Length; index++)
		{
			var user = JsonSerializer.Deserialize<UserModel>(redisValues[index].ToString());

			if (user is not null && user.Account.Equals(account, StringComparison.OrdinalIgnoreCase))
			{
				return new UserEntry(user, redisValues[index], index);
			}
		}

		return null;
	}
}
