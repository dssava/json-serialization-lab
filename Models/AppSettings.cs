using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace JsonSerializationLab.Models;

[DataContract]
[XmlRoot("AppSettings")]
public class AppSettings
{
    [DataMember] [XmlAttribute] public string XmlDataFilePath { get; set; } = "students.xml";
    [DataMember] [XmlAttribute] public string JsonDataFilePath { get; set; } = "students.json";
    [DataMember] [XmlAttribute] public int AutoSaveMinutes { get; set; } = 10;
    [DataMember] [XmlAttribute] public string XmlLogFilePath { get; set; } = "log.xml";
}
