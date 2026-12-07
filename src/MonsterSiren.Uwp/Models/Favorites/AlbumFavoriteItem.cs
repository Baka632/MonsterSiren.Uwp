using System.Text.Json.Serialization;
using MonsterSiren.Api.Helpers.Converters;

namespace MonsterSiren.Uwp.Models.Favorites;

/// <summary>
/// 表示专辑收藏夹中的一个项目。
/// </summary>
/// <param name="AlbumCid">专辑 CID。</param>
/// <param name="AlbumName">专辑名称。</param>
/// <param name="Artistes">专辑艺术家。</param>
public record struct AlbumFavoriteItem(
    string AlbumCid,
    string AlbumName,
    [property: JsonConverter(typeof(InternedStringArrayConverter))]
    IEnumerable<string> Artistes) : IEquatable<AlbumFavoriteItem>
{
    /// <summary>
    /// 指示此收藏夹项目是否损坏。
    /// </summary>
    [JsonIgnore]
    public bool IsCorruptedItem { get; init; }

    public readonly bool Equals(AlbumFavoriteItem other)
    {
        bool isArtistsEqual = Artistes is not null && other.Artistes is not null
            ? Artistes.SequenceEqual(other.Artistes)
            : ReferenceEquals(Artistes, other.Artistes);

        return AlbumCid == other.AlbumCid
            && AlbumName == other.AlbumName
            && IsCorruptedItem == other.IsCorruptedItem
            && isArtistsEqual;
    }

    public override readonly int GetHashCode()
    {
        HashCode hashcode = new();
        hashcode.Add(AlbumCid);
        hashcode.Add(AlbumName);
        hashcode.Add(IsCorruptedItem);

        foreach (string artist in Artistes ?? [])
        {
            hashcode.Add(artist);
        }
        return hashcode.ToHashCode();
    }
}