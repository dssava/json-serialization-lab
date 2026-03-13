using System.Text;
using System.Xml.Serialization;

namespace JsonSerializationLab.Services;

public static class XmlFileService
{
    public static void SerializeToXml<T>(T data, string filePath)
    {
        var serializer = new XmlSerializer(typeof(T));
        using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
        serializer.Serialize(writer, data);
    }

    public static T? DeserializeFromXml<T>(string filePath)
    {
        if (!File.Exists(filePath)) return default;
        var serializer = new XmlSerializer(typeof(T));
        using var reader = new StreamReader(filePath, Encoding.UTF8);
        return (T?)serializer.Deserialize(reader);
    }
}
