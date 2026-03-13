using JsonSerializationLab.Models;

namespace JsonSerializationLab.Services;

public class AppState
{
    private readonly object _sync = new();
    public StudentRegistry Registry { get; private set; } = new();
    public AppSettings Settings { get; private set; } = new();
    public XmlLogger Logger { get; private set; } = new("log.xml");

    public void Initialize()
    {
        Settings = XmlFileService.DeserializeFromXml<AppSettings>("settings.xml") ?? new AppSettings();
        if (!File.Exists("settings.xml")) XmlFileService.SerializeToXml(Settings, "settings.xml");

        Logger = new XmlLogger(Settings.XmlLogFilePath);
        Logger.Info("Програму запущено.");

        Registry = XmlFileService.DeserializeFromXml<StudentRegistry>(Settings.XmlDataFilePath) ?? new StudentRegistry();
        Logger.Info($"XML дані завантажено. Кількість записів: {Registry.Students.Count}.");

        var fromJson = JsonFileService.DeserializeFromJson<StudentRegistry>(Settings.JsonDataFilePath);
        if (fromJson is { Students.Count: > 0 })
        {
            Registry = fromJson;
            Logger.Info($"JSON дані завантажено. Кількість записів: {Registry.Students.Count}.");
        }
    }

    public List<Student> GetStudents()
    {
        lock (_sync) { return Registry.Students.OrderBy(s => s.FullName).ToList(); }
    }

    public void AddStudent(Student student)
    {
        lock (_sync)
        {
            Registry.Students.Add(student);
            Logger.Info($"Додано студента: {student.FullName}.");
        }
    }

    public void SaveAll()
    {
        lock (_sync)
        {
            XmlFileService.SerializeToXml(Registry, Settings.XmlDataFilePath);
            JsonFileService.SerializeToJson(Registry, Settings.JsonDataFilePath);
            Logger.Info("Виконано серіалізацію даних у XML та JSON.");
        }
    }

    public void UpdateSettings(string xmlDataFilePath, string jsonDataFilePath, int autoSaveMinutes)
    {
        lock (_sync)
        {
            Settings.XmlDataFilePath = string.IsNullOrWhiteSpace(xmlDataFilePath) ? "students.xml" : xmlDataFilePath.Trim();
            Settings.JsonDataFilePath = string.IsNullOrWhiteSpace(jsonDataFilePath) ? "students.json" : jsonDataFilePath.Trim();
            Settings.AutoSaveMinutes = autoSaveMinutes < 1 ? 10 : autoSaveMinutes;
            XmlFileService.SerializeToXml(Settings, "settings.xml");
            Logger.Info("Налаштування оновлено.");
        }
    }
}
