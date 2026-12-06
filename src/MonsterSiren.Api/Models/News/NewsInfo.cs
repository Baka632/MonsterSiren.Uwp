using System.Diagnostics.CodeAnalysis;

namespace MonsterSiren.Api.Models.News;

/// <summary>
/// 提供新闻基本信息的结构。
/// </summary>
public readonly record struct NewsInfo
{
    /// <summary>
    /// 新闻的 CID。
    /// </summary>
    public required string Cid { get; init; }
    /// <summary>
    /// 新闻标题。
    /// </summary>
    public required string Title { get; init; }
    /// <summary>
    /// 新闻分类。
    /// </summary>
    [JsonPropertyName("cate")]
    public required NewsCategory Category { get; init; }
    /// <summary>
    /// 新闻日期。
    /// </summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// 使用指定的参数构造 <see cref="NewsInfo"/> 的新实例。
    /// </summary>
    [SetsRequiredMembers]
    public NewsInfo(string cid, string title, NewsCategory category, DateTimeOffset date)
    {
        Cid = cid;
        Title = title;
        Category = category;
        Date = date;
    }
}
