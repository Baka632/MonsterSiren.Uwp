using System.Diagnostics.CodeAnalysis;

namespace MonsterSiren.Api.Models.News;

/// <summary>
/// 提供推荐新闻的结构。
/// </summary>
public readonly record struct RecommendedNewsInfo
{
    /// <summary>
    /// 新闻标题。
    /// </summary>
    public required string Title { get; init; }
    /// <summary>
    /// 新闻封面 Uri。
    /// </summary>
    public required string CoverUrl { get; init; }
    /// <summary>
    /// 新闻封面的相关信息。
    /// </summary>
    public required RecommendedNewsCoverInfo Cover { get; init; }
    /// <summary>
    /// 新闻描述。
    /// </summary>
    public required string Description { get; init; }
    /// <summary>
    /// 新闻类型。
    /// </summary>
    public required int Type { get; init; }
    /// <summary>
    /// 新闻数据（CID）。
    /// </summary>
    public required string Data { get; init; }

    /// <summary>
    /// 使用指定的参数构造 <see cref="RecommendedNewsInfo"/> 的新实例。
    /// </summary>
    [SetsRequiredMembers]
    public RecommendedNewsInfo(string title, string coverUrl, RecommendedNewsCoverInfo cover, string description, int type, string data)
    {
        Title = title;
        CoverUrl = coverUrl;
        Cover = cover;
        Description = description;
        Type = type;
        Data = data;
    }
}

/// <summary>
/// 提供推荐新闻封面相关信息的结构。
/// </summary>
public readonly record struct RecommendedNewsCoverInfo
{
    /// <summary>
    /// 指示此封面是否为私密的值。
    /// </summary>
    [JsonPropertyName("private")]
    public required bool IsPrivate { get; init; }
    /// <summary>
    /// 封面相对于服务器的路径。
    /// </summary>
    public required string Path { get; init; }
}
