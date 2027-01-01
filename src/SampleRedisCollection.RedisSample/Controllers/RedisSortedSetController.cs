using System.Text.Json;

using Microsoft.AspNetCore.Mvc;
using SampleRedisCollection.RedisSample.Models;
using SampleRedisCollection.RedisSample.ViewModels;
using SampleRedisCollection.RedisSortedSet;

namespace SampleRedisCollection.RedisSample.Controllers;

[Route("api/Redis-SortedSet")]
[ApiController]
public class RedisSortedSetController : ControllerBase
{
	[HttpGet("{account}")]
	public async Task<UserViewModel?> GetAsync(
		[FromServices] IRedisSortedSetUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisSortedSetController).Name);
		var redisValues = await utility.SortedSetRangeByRankAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		return UserEntry.Find(redisValues, account)?.ToViewModel(); // 如果找不到該用戶，則返回 null
	}

	[HttpPost()]
	public async Task AddAsync(
		[FromServices] IRedisSortedSetUtility utility,
		[FromBody] UserAddViewModel source)
	{
		var key = string.Concat(typeof(RedisSortedSetController).Name);
		var redisValues = await utility.SortedSetRangeByRankAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (UserEntry.Find(redisValues, source.Account) is not null)
		{
			throw new ArgumentException(source.Account);
		}

		await utility.SortedSetAddAsync(key,
			JsonSerializer.Serialize(new UserModel
			{
				Account = source.Account,
				Name = source.Name
			}),
			redisValues.Length + 1,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
	}

	[HttpDelete("{account}")]
	public async Task DeleteAsync(
		[FromServices] IRedisSortedSetUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisSortedSetController).Name);
		var redisValues = await utility.SortedSetRangeByRankAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (UserEntry.Find(redisValues, account) is { } entry)
		{
			await utility.SortedSetRemoveAsync(key, entry.Value).ConfigureAwait(false);
		}
	}

	[HttpPatch("{account}")]
	public async Task UpdateAsync(
		[FromServices] IRedisSortedSetUtility utility,
		string account,
		[FromBody] UserUpdateViewModel source)
	{
		var key = string.Concat(typeof(RedisSortedSetController).Name);
		var redisValues = await utility.SortedSetRangeByRankAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		var entry = UserEntry.Find(redisValues, account) ?? throw new ArgumentException(account);

		var score = await utility.SortedSetScoreAsync(key, entry.Value).ConfigureAwait(false);
		await utility.SortedSetRemoveAsync(key, entry.Value).ConfigureAwait(false);

		if (!score.HasValue)
		{
			throw new ArgumentException(account);
		}

		entry.User.Name = source.Name;

		await utility.SortedSetAddAsync(
			key,
			JsonSerializer.Serialize(entry.User),
			score.Value,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
	}
}
