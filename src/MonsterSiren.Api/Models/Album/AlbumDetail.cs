using System.Diagnostics.CodeAnalysis;
using MonsterSiren.Api.Models.Song;

namespace MonsterSiren.Api.Models.Album;

/// <summary>
/// 提供专辑详细信息的结构。
/// </summary>
public readonly record struct AlbumDetail
{
    /// <summary>
    /// 专辑的 CID。
    /// </summary>
    public required string Cid { get; init; }
    /// <summary>
    /// 专辑名称。
    /// </summary>
    public required string Name { get; init; }
    /// <summary>
    /// 专辑引言。
    /// </summary>
    public required string Intro { get; init; }
    /// <summary>
    /// Belong（TBD）
    /// </summary>
    public required string Belong { get; init; }
    /// <summary>
    /// 专辑封面的 Uri。
    /// </summary>
    public required string CoverUrl { get; init; }
    /// <summary>
    /// 专辑大图封面的 Uri。
    /// </summary>
    public required string CoverDeUrl { get; init; }
    /// <summary>
    /// 专辑内全部歌曲的信息。
    /// </summary>
    public required IEnumerable<SongInfo> Songs { get; init; }

    /// <summary>
    /// 使用指定的参数构造 <see cref="AlbumDetail"/> 的新实例。
    /// </summary>
    [SetsRequiredMembers]
    public AlbumDetail(string cid, string name, string intro, string belong, string coverUrl, string coverDeUrl, IEnumerable<SongInfo> songs)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cid);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(coverUrl);

        Cid = cid;
        Name = name;
        Intro = intro;
        Belong = belong;
        CoverUrl = coverUrl;
        CoverDeUrl = coverDeUrl;
        Songs = songs ?? throw new ArgumentNullException(nameof(songs));
    }

    /// <inheritdoc/>
    public readonly bool Equals(AlbumDetail other)
    {
        bool isSongsEqual = Songs is not null && other.Songs is not null
            ? Songs.SequenceEqual(other.Songs)
            : ReferenceEquals(Songs, other.Songs);

        return Cid == other.Cid &&
               Name == other.Name &&
               Intro == other.Intro &&
               Belong == other.Belong &&
               CoverUrl == other.CoverUrl &&
               CoverDeUrl == other.CoverDeUrl &&
               isSongsEqual;
    }

    /// <inheritdoc/>
    public override readonly int GetHashCode()
    {
        HashCode hashCode = new();
        hashCode.Add(Cid);
        hashCode.Add(Name);
        hashCode.Add(Intro);
        hashCode.Add(Belong);
        hashCode.Add(CoverUrl);
        hashCode.Add(CoverDeUrl);
        foreach (SongInfo song in Songs)
        {
            hashCode.Add(song);
        }
        return hashCode.ToHashCode();
    }
}
