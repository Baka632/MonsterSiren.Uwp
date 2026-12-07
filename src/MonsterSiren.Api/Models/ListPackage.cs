namespace MonsterSiren.Api.Models;

/// <summary>
/// 为响应中的列表数据提供通用模型。
/// </summary>
/// <typeparam name="T">列表中数据的类型。</typeparam>
public readonly struct ListPackage<T>
{
    /// <summary>
    /// 响应中的列表。
    /// </summary>
    public required IEnumerable<T> List { get; init; }

    /// <summary>
    /// 指示列表是否结束的值。
    /// </summary>
    /// <remarks>
    /// 此值只会在进行分页搜索（<see cref="SearchService"/> 相关的方法）时才存在。
    /// </remarks>
    [JsonPropertyName("end")]
    public bool? IsEnd { get; init; }

    /// <summary>
    /// 指示要自动播放的歌曲 CID 的值。
    /// </summary>
    /// <remarks>
    /// 此值只会在获取全部歌曲（<see cref="SongService.GetAllSongsAsync"/>）时才存在。
    /// </remarks>
    [JsonPropertyName("autoplay")]
    public string? AutoplaySongCid { get; init; }

    /// <summary>
    /// 获取一个 <see cref="IEnumerator{T}"/>。
    /// </summary>
    /// <returns>一个 <see cref="IEnumerator{T}"/>。</returns>
    public readonly IEnumerator<T> GetEnumerator()
    {
        return List.GetEnumerator();
    }
}
