using System.Diagnostics.CodeAnalysis;
using MonsterSiren.Api.Helpers.Converters;

namespace MonsterSiren.Api.Models.Song;

/// <summary>
/// 提供歌曲基本信息的结构。
/// </summary>
[JsonConverter(typeof(SongInfoConverter))]
public readonly record struct SongInfo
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
    /// <remarks>
    /// 如果此实例是从 <see cref="Album.AlbumDetail"/> 中获取的，那么此值始终为 <see langword="null"/>。
    /// </remarks>
    public string? AlbumCid { get; init; }
    /// <summary>
    /// 歌曲艺术家。
    /// </summary>
    public required IEnumerable<string> Artists { get; init; }

    /// <summary>
    /// 使用指定的参数构造 <see cref="SongInfo"/> 的新实例。
    /// </summary>
    [SetsRequiredMembers]
    public SongInfo(string cid, string name, string? albumCid, IEnumerable<string> artists)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cid);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Cid = cid;
        Name = name;
        AlbumCid = albumCid;
        Artists = artists ?? throw new ArgumentNullException(nameof(artists));
    }

    /// <inheritdoc/>
    public readonly bool Equals(SongInfo other)
    {
        bool isArtistsEqual = Artists is not null && other.Artists is not null
            ? Artists.SequenceEqual(other.Artists)
            : ReferenceEquals(Artists, other.Artists);

        return Cid == other.Cid &&
               Name == other.Name &&
               AlbumCid == other.AlbumCid &&
               isArtistsEqual;
    }

    /// <inheritdoc/>
    public readonly override int GetHashCode()
    {
        HashCode hashCode = new();
        hashCode.Add(Cid);
        hashCode.Add(Name);
        hashCode.Add(AlbumCid);
        foreach (string artist in Artists)
        {
            hashCode.Add(artist);
        }
        return hashCode.ToHashCode();
    }
}
