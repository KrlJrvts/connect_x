using System.Text.Json;

namespace Utils;

public static class JsonFileStorage
{
    private static readonly string BasePath = Path.Combine(AppContext.BaseDirectory, "Data");

    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        WriteIndented = true
    };

    public static void Save<T>(string relativeFolder, string fileName, T data)
    {
        var folder = EnsureFolderExists(relativeFolder);
        var path = Path.Combine(folder, fileName + ".json");
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    public static T? Load<T>(string relativeFolder, string fileName)
    {
        var folder = EnsureFolderExists(relativeFolder);
        var path = Path.Combine(folder, fileName + ".json");
        if (!File.Exists(path)) return default;
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(json, JsonSerializerOptions);
    }

    public static List<T> LoadAll<T>(string relativeFolder, string fileName)
    {
        var folder = EnsureFolderExists(relativeFolder);
        var savesList = new List<T>();
        foreach (var jsonFilePath in Directory.EnumerateFiles(folder,  "*.json"))
        {
            var json = File.ReadAllText(jsonFilePath);
            var savedData = JsonSerializer.Deserialize<T>(json, JsonSerializerOptions);
            if(savedData != null) savesList.Add(savedData);
        }
        return savesList;
    }
    
    public static void Delete(string relativeFolder, string fileName)
    {
        var folder = EnsureFolderExists(relativeFolder);
        var path = Path.Combine(folder, fileName + ".json");
        if (File.Exists(path)) File.Delete(path);
    }

    public static string CleanFileName(string fileName)
    {
        var invalid = Path.GetInvalidFileNameChars();
        string cleanFileName = string.Concat(fileName.Select(ch => invalid.Contains(ch)?'_':ch));
        return cleanFileName;
    }


    private static string EnsureFolderExists(string relativeFolder)
    {

        var folder = Path.Combine(BasePath, relativeFolder);
        Directory.CreateDirectory(folder);
        return folder;
    }
}