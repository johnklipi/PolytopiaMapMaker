using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using PolytopiaMapManager.Data;

namespace PolytopiaMapManager;

internal static class MapCode
{
    private const string PREFIX = "PMM1:";
    private const int MAX_JSON_BYTES = 8 * 1024 * 1024;
    private static readonly Regex CODE_PATTERN = new(PREFIX + "([A-Za-z0-9+/]+=*)");
    private static readonly JsonSerializerOptions JSON_OPTIONS = new()
    {
        IncludeFields = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new WorldCoordinates2Json() }
    };

    private class Content
    {
        public string name = "";
        public ushort size;
        public List<MapTile> tiles = new();
        public List<int> map = new();
        public List<Capital> capitals = new();
    }

    internal static string Encode(string name, MapInfo mapInfo)
    {
        Content content = new() { name = name, size = mapInfo.size, capitals = mapInfo.capitals };
        Dictionary<string, int> tileIndexes = new();
        foreach (MapTile tile in mapInfo.map)
        {
            string key = JsonSerializer.Serialize(tile, JSON_OPTIONS);
            if (!tileIndexes.TryGetValue(key, out int index))
            {
                index = content.tiles.Count;
                tileIndexes[key] = index;
                content.tiles.Add(tile);
            }
            content.map.Add(index);
        }
        return PREFIX + Convert.ToBase64String(Compress(JsonSerializer.SerializeToUtf8Bytes(content, JSON_OPTIONS)));
    }

    internal static bool TryDecode(string? text, out string name, out MapInfo mapInfo)
    {
        name = "";
        mapInfo = new MapInfo();
        Match match = CODE_PATTERN.Match(text ?? "");
        if (!match.Success)
            return false;

        try
        {
            byte[] json = Decompress(Convert.FromBase64String(match.Groups[1].Value));
            Content content = JsonSerializer.Deserialize<Content>(json, JSON_OPTIONS)!;
            if (!IsValid(content))
                return false;

            name = content.name ?? "";
            mapInfo.size = content.size;
            mapInfo.map = content.map.Select(index => content.tiles[index]).ToList();
            mapInfo.capitals = content.capitals;
            return true;
        }
        catch (Exception exception)
        {
            Main.modLogger?.LogWarning($"Failed to read map code: {exception.Message}");
            return false;
        }
    }

    private static bool IsValid(Content content)
    {
        return content.size >= Loader.MIN_MAP_SIZE
            && content.size <= Loader.MAX_MAP_SIZE
            && content.map.Count == content.size * content.size
            && content.tiles.All(tile => tile != null)
            && content.map.All(index => index >= 0 && index < content.tiles.Count)
            && content.capitals.All(capital => IsInside(capital.coordinates, content.size));
    }

    private static bool IsInside(WorldCoordinates coordinates, int size)
    {
        return coordinates.x >= 0 && coordinates.y >= 0 && coordinates.x < size && coordinates.y < size;
    }

    private static byte[] Compress(byte[] bytes)
    {
        using MemoryStream output = new();
        using (GZipStream gzip = new(output, CompressionLevel.SmallestSize))
            gzip.Write(bytes);
        return output.ToArray();
    }

    private static byte[] Decompress(byte[] bytes)
    {
        using GZipStream gzip = new(new MemoryStream(bytes), CompressionMode.Decompress);
        using MemoryStream output = new();
        byte[] buffer = new byte[81920];
        int read;
        while ((read = gzip.Read(buffer)) > 0)
        {
            if (output.Length + read > MAX_JSON_BYTES)
                throw new InvalidDataException("The map code is too big.");
            output.Write(buffer, 0, read);
        }
        return output.ToArray();
    }
}
