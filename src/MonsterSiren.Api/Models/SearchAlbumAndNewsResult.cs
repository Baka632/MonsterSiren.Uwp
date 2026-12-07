using MonsterSiren.Api.Models.Album;
using MonsterSiren.Api.Models.News;

namespace MonsterSiren.Api.Models;

/// <summary>
/// 表示搜索专辑及新闻的结果。
/// </summary>
public readonly struct SearchAlbumAndNewsResult
{
    /// <summary>
    /// 专辑信息列表。
    /// </summary>
    public required ListPackage<AlbumInfo> Albums { get; init; }
    /// <summary>
    /// 新闻信息列表。
    /// </summary>
    public required ListPackage<NewsInfo> News { get; init; }
}
