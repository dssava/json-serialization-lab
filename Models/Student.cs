using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace JsonSerializationLab.Models;

[DataContract]
public class Student
{
    [DataMember] [XmlAttribute] public string FullName { get; set; } = "";
    [DataMember] [XmlAttribute] public string GroupName { get; set; } = "";
    [DataMember] [XmlAttribute] public int Age { get; set; }
    [DataMember] [XmlAttribute] public double AverageScore { get; set; }
}
