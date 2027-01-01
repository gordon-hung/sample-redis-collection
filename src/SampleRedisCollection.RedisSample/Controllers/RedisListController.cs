using System.Text.Json;
using SampleRedisCollection.RedisList;

using SampleRedisCollection.RedisSample.Models;
using SampleRedisCollection.RedisSample.ViewModels;

using Microsoft.AspNetCore.Mvc;

namespace SampleRedisCollection.RedisSample.Controllers;

[Route("api/Redis-List")]
[ApiController]
public class RedisListController : ControllerBase
{
	[HttpGet("{account}")]
	public async Task<UserViewModel?> GetAsync(
		[FromServices] IRedisListUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisListController).Name);
		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		return UserEntry.Find(redisValues, account)?.ToViewModel(); // 如果找不到該用戶，則返回 null
	}

	[HttpPost()]
	public async Task AddAsync(
		[FromServices] IRedisListUtility utility,
		[FromBody] UserAddViewModel source)
	{
		var key = string.Concat(typeof(RedisListController).Name);
		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (UserEntry.Find(redisValues, source.Account) is not null)
		{
			throw new ArgumentException(source.Account);
		}

		await utility.ListRightPushAsync(key,
			JsonSerializer.Serialize(new UserModel
			{
				Account = source.Account,
				Name = source.Name
			}),
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
	}

	[HttpDelete("{account}")]
	public async Task DeleteAsync(
		[FromServices] IRedisListUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisListController).Name);
		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (UserEntry.Find(redisValues, account) is { } entry)
		{
			await utility.ListRemoveAsync(key, entry.Value).ConfigureAwait(false);
		}
	}

	[HttpPatch("{account}")]
	public async Task UpdateAsync(
		[FromServices] IRedisListUtility utility,
		string account,
		[FromBody] UserUpdateViewModel source)
	{
		var key = string.Concat(typeof(RedisListController).Name);
		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		var entry = UserEntry.Find(redisValues, account) ?? throw new ArgumentException(account);

		entry.User.Name = source.Name;

		await utility.ListSetByIndexAsync(
			key,
			entry.Index,
			JsonSerializer.Serialize(entry.User),
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
	}
}
