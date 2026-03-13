using System.Runtime.Serialization.Json;

namespace JsonSerializationLab.Services;

public static class JsonFileService
{
    public static void SerializeToJson<T>(T data, string filePath)
    {
        using FileStream stream = new FileStream(filePath, FileMode.Create);
        var serializer = new DataContractJsonSerializer(typeof(T));
        serializer.WriteObject(stream, data);
    }

    public static T? DeserializeFromJson<T>(string filePath)
    {
        if (!File.Exists(filePath)) return default;
        using FileStream stream = new FileStream(filePath, FileMode.Open);
        var serializer = new DataContractJsonSerializer(typeof(T));
        return (T?)serializer.ReadObject(stream);
    }

    public static string ReadJsonText(string filePath)
    {
        return File.Exists(filePath) ? File.ReadAllText(filePath) : "";
    }
}
