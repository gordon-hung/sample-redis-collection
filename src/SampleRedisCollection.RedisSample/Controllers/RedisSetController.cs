using System.Text.Json;

using Microsoft.AspNetCore.Mvc;
using SampleRedisCollection.RedisSample.Models;
using SampleRedisCollection.RedisSample.ViewModels;
using SampleRedisCollection.RedisSet;

namespace SampleRedisCollection.RedisSample.Controllers;

[Route("api/Redis-Set")]
[ApiController]
public class RedisSetController : ControllerBase
{
	[HttpGet("{account}")]
	public async Task<UserViewModel?> GetAsync(
		[FromServices] IRedisSetUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisSetController).Name);
		var redisValues = await utility.SetMembersAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		return UserEntry.Find(redisValues, account)?.ToViewModel(); // 如果找不到該用戶，則返回 null
	}

	[HttpPost()]
	public async Task AddAsync(
		[FromServices] IRedisSetUtility utility,
		[FromBody] UserAddViewModel source)
	{
		var key = string.Concat(typeof(RedisSetController).Name);
		var redisValues = await utility.SetMembersAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (UserEntry.Find(redisValues, source.Account) is not null)
		{
			throw new ArgumentException(source.Account);
		}

		await utility.SetAddAsync(key,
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
		[FromServices] IRedisSetUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisSetController).Name);
		var redisValues = await utility.SetMembersAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (UserEntry.Find(redisValues, account) is { } entry)
		{
			await utility.SetRemoveAsync(key, entry.Value).ConfigureAwait(false);
		}
	}

	[HttpPatch("{account}")]
	public async Task UpdateAsync(
		[FromServices] IRedisSetUtility utility,
		string account,
		[FromBody] UserUpdateViewModel source)
	{
		var key = string.Concat(typeof(RedisSetController).Name);
		var redisValues = await utility.SetMembersAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		var entry = UserEntry.Find(redisValues, account) ?? throw new ArgumentException(account);

		await utility.SetRemoveAsync(key, entry.Value, cancellationToken: HttpContext.RequestAborted).ConfigureAwait(false);

		entry.User.Name = source.Name;

		await utility.SetAddAsync(
			key,
			JsonSerializer.Serialize(entry.User),
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
	}
}
