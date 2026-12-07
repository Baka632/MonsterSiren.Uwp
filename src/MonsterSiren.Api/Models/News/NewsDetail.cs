using System.Diagnostics.CodeAnalysis;

namespace MonsterSiren.Api.Models.News;

/// <summary>
/// 提供新闻详细信息的结构。
/// </summary>
public readonly record struct NewsDetail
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
    public required int Category { get; init; }
    /// <summary>
    /// 新闻作者。
    /// </summary>
    public required string Author { get; init; }
    /// <summary>
    /// 新闻的 HTML 内容。
    /// </summary>
    public required string Content { get; init; }
    /// <summary>
    /// 新闻日期。
    /// </summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// 使用指定的参数构造 <see cref="NewsDetail"/> 的新实例。
    /// </summary>
    [SetsRequiredMembers]
    public NewsDetail(string cid, string title, int category, string author, string content, DateTimeOffset date)
    {
        Cid = cid;
        Title = title;
        Category = category;
        Author = author;
        Content = content;
        Date = date;
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        return $"Cid = {Cid}, Title = {Title}, Date = {Date}, Category = {Category}, Author = {Author}, Content = {(Content.Length > 10 ? $"{Content[..10]}......<已裁剪 Trimmed>" : Content)}";
    }
}
