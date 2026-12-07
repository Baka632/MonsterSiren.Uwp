using System.Diagnostics.CodeAnalysis;

namespace MonsterSiren.Api.Models.Song;

/// <summary>
/// 提供歌曲详细信息的结构。
/// </summary>
public readonly record struct SongDetail
{
    /// <summary>
    /// 歌曲的 CID。
    /// </summary>
    public required string Cid { get; init; }
    /// <summary>
    /// 歌曲名称。
    /// </summary>
    public required string Name { get; init; }
    /// <summary>
    /// 歌曲所属专辑 CID。
    /// </summary>
    public required string AlbumCid { get; init; }
    /// <summary>
    /// 歌曲音频文件的 Uri。
    /// </summary>
    public required string SourceUrl { get; init; }
    /// <summary>
    /// 歌曲歌词文件的 Uri。
    /// </summary>
    public required string? LyricUrl { get; init; }
    /// <summary>
    /// 歌曲 MV 的 Uri。
    /// </summary>
    public required string? MvUrl { get; init; }
    /// <summary>
    /// 歌曲 MV 封面的 Uri。
    /// </summary>
    public required string? MvCoverUrl { get; init; }
    /// <summary>
    /// 歌曲艺术家。
    /// </summary>
    public required IEnumerable<string> Artists { get; init; }

    /// <summary>
    /// 使用指定的参数构造 <see cref="SongDetail"/> 的新实例。
    /// </summary>
    [SetsRequiredMembers]
    public SongDetail(string cid, string name, string albumCid, string sourceUrl, string? lyricUrl, string? mvUrl, string? mvCoverUrl, IEnumerable<string> artists)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cid);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(albumCid);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceUrl);

        Cid = cid;
        Name = name;
        AlbumCid = albumCid;
        SourceUrl = sourceUrl;
        LyricUrl = lyricUrl;
        MvUrl = mvUrl;
        MvCoverUrl = mvCoverUrl;
        Artists = artists ?? throw new ArgumentNullException(nameof(artists));
    }

    /// <inheritdoc/>
    public readonly bool Equals(SongDetail other)
    {
        bool isArtistsEqual = Artists is not null && other.Artists is not null
            ? Artists.SequenceEqual(other.Artists)
            : ReferenceEquals(Artists, other.Artists);

        return Cid == other.Cid &&
               Name == other.Name &&
               AlbumCid == other.AlbumCid &&
               SourceUrl == other.SourceUrl &&
               LyricUrl == other.LyricUrl &&
               MvUrl == other.MvUrl &&
               MvCoverUrl == other.MvCoverUrl &&
               isArtistsEqual;
    }

    /// <inheritdoc/>
    public readonly override int GetHashCode()
    {
        HashCode hashCode = new();
        hashCode.Add(Cid);
        hashCode.Add(Name);
        hashCode.Add(AlbumCid);
        hashCode.Add(SourceUrl);
        hashCode.Add(LyricUrl);
        hashCode.Add(MvUrl);
        hashCode.Add(MvCoverUrl);

        foreach (string artist in Artists)
        {
            hashCode.Add(artist);
        }

        return hashCode.ToHashCode();
    }
}

