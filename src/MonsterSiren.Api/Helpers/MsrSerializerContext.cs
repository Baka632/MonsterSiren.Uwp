using MonsterSiren.Api.Models.Album;
using MonsterSiren.Api.Models.News;
using MonsterSiren.Api.Models.Song;

namespace MonsterSiren.Api.Helpers;

/// <summary>
/// 为库中类型提供 JSON 序列化上下文的类。
/// </summary>
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(ResponsePackage<AlbumDetail>))]
[JsonSerializable(typeof(ResponsePackage<AlbumInfo>))]
[JsonSerializable(typeof(ResponsePackage<IEnumerable<AlbumInfo>>))]
[JsonSerializable(typeof(ResponsePackage<SongDetail>))]
[JsonSerializable(typeof(ResponsePackage<ListPackage<SongInfo>>))]
[JsonSerializable(typeof(ResponsePackage<ListPackage<AlbumInfo>>))]
[JsonSerializable(typeof(ResponsePackage<ListPackage<NewsInfo>>))]
[JsonSerializable(typeof(ResponsePackage<NewsDetail>))]
[JsonSerializable(typeof(ResponsePackage<SearchAlbumAndNewsResult>))]
[JsonSerializable(typeof(ResponsePackage<IEnumerable<RecommendedNewsInfo>>))]
internal partial class MsrSerializerContext : JsonSerializerContext;
