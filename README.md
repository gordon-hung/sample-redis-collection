# sample-redis-collection

[![Build & Test](https://github.com/gordon-hung/sample-redis-collection/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-redis-collection/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-redis-collection) [![codecov](https://codecov.io/github/gordon-hung/sample-redis-collection/graph/badge.svg)](https://codecov.io/github/gordon-hung/sample-redis-collection) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-redis-collection&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-redis-collection) [![OSV-Scanner](https://github.com/gordon-hung/sample-redis-collection/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-redis-collection/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A set of small libraries that wrap the five core **Redis** data structures with StackExchange.Redis, and a Web API (`RedisSample`) that stores the same user model in each of them so you can compare.

## Projects

All projects live under the `SampleRedisCollection` namespace.

| Project | Wraps | DI extension |
|---|---|---|
| `SampleRedisCollection.RedisString` | Strings (`StringSetAsync`, ...) | `AddRedisString` |
| `SampleRedisCollection.RedisHash` | Hashes (`HashSetAsync`, `HashGetAllAsync`, ...) | `AddRedisHash` |
| `SampleRedisCollection.RedisList` | Lists (`ListRightPushAsync`, ...) | `AddRedisList` |
| `SampleRedisCollection.RedisSet` | Sets (`SetAddAsync`, ...) | `AddRedisSet` |
| `SampleRedisCollection.RedisSortedSet` | Sorted sets (`SortedSetAddAsync`, ...) | `AddRedisSortedSet` |
| `SampleRedisCollection.RedisSample` | Web API using all five, with `IRedisClientFactory` | - |

Each extension takes a resolver for `IDatabase`, for example:

```csharp
builder.Services.AddSingleton<IRedisClientFactory, RedisClientFactory>()
    .AddRedisString(redisDatabaseResolver: sp => sp.GetRequiredService<IRedisClientFactory>().GetDatabase());
```

## Endpoints

Routes are lowercase (`LowercaseUrls = true`). Each controller has the same four operations on a user identified by `account`:

| Method | Path |
|---|---|
| `POST` | `/api/redis-{type}` |
| `GET` | `/api/redis-{type}/{account}` |
| `PATCH` | `/api/redis-{type}/{account}` |
| `DELETE` | `/api/redis-{type}/{account}` |

`{type}` is `string`, `hash`, `list`, `set` or `sortedset`.

Lists, sets and sorted sets keep every user under one key, so their controllers read all values and pick the user with `Models/UserEntry`. The Redis commands of each type stay in its own controller.

## About Redis

Redis (REmote DIctionary Server) is an open-source, high-performance key-value database, commonly used as a cache or message broker. It supports strings, hashes, lists, sets and sorted sets, which makes it versatile for many kinds of data.

- **High performance** - it runs entirely in memory; most operations take microseconds.
- **Multiple data structures** - beyond key-value pairs: lists, sets, sorted sets and hashes.
- **Persistence options** - RDB snapshots and AOF logs keep data across restarts.
- **Atomic operations** - consistent data under high concurrency.
- **Distributed architecture** - clustering and partitioning for scale; distributed locks and transactions.
- **Easy to integrate** - client libraries for many languages, including C#.

Redis is used for caching, message queues, counters, scheduled tasks, real-time leaderboards and more, and also offers pub/sub, Lua scripting and transactions.

### Use cases by data structure

- **Strings** - simple values such as counters and session IDs.
- **Hashes** - objects with multiple fields (for example user profiles).
- **Lists** - queues, task lists or event histories.
- **Sets** - unique items, preventing duplicates.
- **Sorted sets** - rankings, leaderboards or time-based data with scores.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and Redis on `127.0.0.1:6379` (`ConnectionStrings:Redis` in `appsettings.Development.json`).

```bash
docker run -d --name redis -p 6379:6379 redis
dotnet build
dotnet test
dotnet run --project src/SampleRedisCollection.RedisSample
```

No Redis server is needed for the tests: `IDatabase` is replaced with an in-memory substitute.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
