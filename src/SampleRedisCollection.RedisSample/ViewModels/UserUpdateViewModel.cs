using System.ComponentModel.DataAnnotations;

namespace SampleRedisCollection.RedisSample.ViewModels;

public record UserUpdateViewModel
{
	[Required]
	public string Name { get; init; } = default!;
}
