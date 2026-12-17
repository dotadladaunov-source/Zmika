using System.Text.Json;

namespace Snake.Core;

/// <summary>Saves and loads both best scores from a local JSON file.</summary>
public sealed class RecordStorage
{
    private readonly string path;
    public RecordStorage(string path) { this.path = path; }

    public Records Load(out string? warning)
    {
        warning = null;
        try
        {
            if (!File.Exists(path)) return new Records();
            var data = JsonSerializer.Deserialize<RecordData>(File.ReadAllText(path));
            if (data?.Classic is null || data.Hard is null || data.Classic < 0 || data.Hard < 0)
                throw new JsonException("Invalid scores.");
            return new Records(data.Classic.Value, data.Hard.Value);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            warning = "Не удалось загрузить рекорды. Используются нулевые значения.";
            return new Records();
        }
    }

    public bool Save(Records records)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            var data = new RecordData { Classic = records.Classic, Hard = records.Hard };
            // Write a temporary file before replacing the previous record file.
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(temp, path, overwrite: true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private sealed class RecordData
    {
        public int? Classic { get; set; }
        public int? Hard { get; set; }
    }
}
