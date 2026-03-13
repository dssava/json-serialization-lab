using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace JsonSerializationLab.Models;

[DataContract]
[XmlRoot("StudentRegistry")]
public class StudentRegistry
{
    [DataMember]
    [XmlArray("Students")]
    [XmlArrayItem("Student")]
    public List<Student> Students { get; set; } = new();
}
