using System.Diagnostics.CodeAnalysis;
using MonsterSiren.Api.Helpers.Converters;

namespace MonsterSiren.Api.Models.Album;

/// <summary>
/// 提供专辑基本信息的结构。
/// </summary>
public readonly record struct AlbumInfo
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
    public string? Intro { get; init; }
    /// <summary>
    /// Belong（TBD）
    /// </summary>
    public string? Belong { get; init; }
    /// <summary>
    /// 专辑封面的 Uri。
    /// </summary>
    public required string CoverUrl { get; init; }
    /// <summary>
    /// 专辑大图封面的 Uri。
    /// </summary>
    public string? CoverDeUrl { get; init; }
    /// <summary>
    /// 专辑艺术家。
    /// </summary>
    [JsonConverter(typeof(InternedStringArrayConverter))]
    public required IEnumerable<string> Artistes { get; init; }

    /// <summary>
    /// 使用指定的参数构造 <see cref="AlbumInfo"/> 的新实例。
    /// </summary>
    [SetsRequiredMembers]
    public AlbumInfo(string cid, string name, string? intro, string? belong, string coverUrl, string? coverDeUrl, IEnumerable<string> artistes)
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
        Artistes = artistes ?? throw new ArgumentNullException(nameof(artistes));
    }

    /// <inheritdoc/>
    public readonly bool Equals(AlbumInfo other)
    {
        bool isArtistesEqual = Artistes is not null && other.Artistes is not null
            ? Artistes.SequenceEqual(other.Artistes)
            : ReferenceEquals(Artistes, other.Artistes);

        return Cid == other.Cid &&
               Name == other.Name &&
               Intro == other.Intro &&
               Belong == other.Belong &&
               CoverUrl == other.CoverUrl &&
               CoverDeUrl == other.CoverDeUrl &&
               isArtistesEqual;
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

        foreach (string artist in Artistes)
        {
            hashCode.Add(artist);
        }
        return hashCode.ToHashCode();
    }
}
