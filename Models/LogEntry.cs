using System.Xml.Serialization;

namespace JsonSerializationLab.Models;

public class LogEntry
{
    [XmlAttribute] public string Timestamp { get; set; } = "";
    [XmlAttribute] public string Level { get; set; } = "";
    [XmlAttribute] public string Message { get; set; } = "";
}
