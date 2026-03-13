using System.Xml.Serialization;

namespace JsonSerializationLab.Models;

[XmlRoot("LogBook")]
public class LogBook
{
    [XmlArray("Entries")]
    [XmlArrayItem("Entry")]
    public List<LogEntry> Entries { get; set; } = new();
}
