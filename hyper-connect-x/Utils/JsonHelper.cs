using System.Text.Json;

namespace Utils;

public class JsonHelper
{
    public static string ToJson<T>(T value) => 
    JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true });
    
    public static T? FromJson<T>(string json) => JsonSerializer.Deserialize<T>(json);
}