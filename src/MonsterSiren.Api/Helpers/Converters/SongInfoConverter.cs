using MonsterSiren.Api.Models.Song;

namespace MonsterSiren.Api.Helpers.Converters;

/// <summary>
/// 为 <see cref="SongInfo"/> 提供 JSON 转换器，以处理 artists 和 artistes 两种命名的兼容性。
/// </summary>
internal sealed class SongInfoConverter : JsonConverter<SongInfo>
{
    private static readonly InternedStringArrayConverter internedStringArrayConverter = new();

    /// <inheritdoc/>
    public override SongInfo Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException(
                $"反序列化 {nameof(SongInfo)} 时预期 StartObject，实际为 {reader.TokenType}。");
        }

        string cid = string.Empty;
        string name = string.Empty;
        string? albumCid = null;
        IEnumerable<string> artists = [];
        StringComparison cmp = options.PropertyNameCaseInsensitive
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                if (string.IsNullOrWhiteSpace(cid))
                {
                    throw new JsonException($"缺少必填属性 \"cid\"。");
                }

                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new JsonException($"缺少必填属性 \"name\"。");
                }

                return new SongInfo(cid, name, albumCid, artists);
            }

            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                throw new JsonException(
                    $"反序列化 {nameof(SongInfo)} 时预期 PropertyName，实际为 {reader.TokenType}。");
            }

            string propertyName = reader.GetString()!;

            if (!reader.Read())
            {
                throw new JsonException($"反序列化 {nameof(SongInfo)} 时遇到意外结束的 JSON。");
            }

            if (string.Equals(propertyName, "cid", cmp))
            {
                cid = GetRequiredString(ref reader, propertyName);
            }
            else if (string.Equals(propertyName, "name", cmp))
            {
                name = GetRequiredString(ref reader, propertyName);
            }
            else if (string.Equals(propertyName, "albumCid", cmp))
            {
                albumCid = GetOptionalString(ref reader, propertyName);
            }
            else if (string.Equals(propertyName, "artists", cmp) || string.Equals(propertyName, "artistes", cmp))
            {
                artists = reader.TokenType == JsonTokenType.Null
                    ? []
                    : internedStringArrayConverter.Read(ref reader, typeof(IEnumerable<string>), options) ?? [];
            }
            else
            {
                reader.Skip();
            }
        }

        throw new JsonException($"反序列化 {nameof(SongInfo)} 时遇到意外结束的 JSON。");
    }

    private static string GetRequiredString(ref Utf8JsonReader reader, string propertyName)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString()!,
            JsonTokenType.Null => throw new JsonException($"属性 \"{propertyName}\" 不能为 null。"),
            _ => throw new JsonException($"属性 \"{propertyName}\" 应为字符串，实际为 {reader.TokenType}。"),
        };
    }

    private static string? GetOptionalString(ref Utf8JsonReader reader, string propertyName)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Null => null,
            _ => throw new JsonException($"属性 \"{propertyName}\" 应为字符串或 null，实际为 {reader.TokenType}。"),
        };
    }

    /// <inheritdoc/>
    public override void Write(
        Utf8JsonWriter writer,
        SongInfo value,
        JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        writer.WriteString("cid", value.Cid);
        writer.WriteString("name", value.Name);
        writer.WriteString("albumCid", value.AlbumCid);

        // 统一写 artists
        writer.WritePropertyName("artists");
        writer.WriteStartArray();

        if (value.Artists is not null)
        {
            foreach (string artist in value.Artists)
            {
                writer.WriteStringValue(artist);
            }
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }
}
