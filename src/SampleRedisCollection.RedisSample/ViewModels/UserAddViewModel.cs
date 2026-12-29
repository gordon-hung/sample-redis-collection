using System.ComponentModel.DataAnnotations;

namespace SampleRedisCollection.RedisSample.ViewModels;

public record UserAddViewModel
{
	[Required]
	public string Account { get; init; } = default!;
	[Required]
	public string Name { get; init; } = default!;
}
