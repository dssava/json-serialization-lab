using JsonSerializationLab.Models;

namespace JsonSerializationLab.Services;

public class XmlLogger
{
    private readonly string _logFilePath;
    private readonly object _sync = new();

    public XmlLogger(string logFilePath) => _logFilePath = logFilePath;

    public void Info(string message) => Write("INFO", message);
    public void Error(string message) => Write("ERROR", message);

    private void Write(string level, string message)
    {
        lock (_sync)
        {
            var logBook = XmlFileService.DeserializeFromXml<LogBook>(_logFilePath) ?? new LogBook();
            logBook.Entries.Add(new LogEntry
            {
                Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Level = level,
                Message = message
            });
            XmlFileService.SerializeToXml(logBook, _logFilePath);
        }
    }
}
