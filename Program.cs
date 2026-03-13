using System.Net;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using JsonSerializationLab.Models;
using JsonSerializationLab.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<AppState>();

var app = builder.Build();
var state = app.Services.GetRequiredService<AppState>();
state.Initialize();

var interval = Math.Max(1, state.Settings.AutoSaveMinutes);
var timer = new PeriodicTimer(TimeSpan.FromMinutes(interval));
_ = Task.Run(async () =>
{
    while (await timer.WaitForNextTickAsync())
    {
        try { state.SaveAll(); }
        catch (Exception ex) { state.Logger.Error("Помилка автозбереження: " + ex.Message); }
    }
});

app.Lifetime.ApplicationStopping.Register(() =>
{
    try
    {
        state.SaveAll();
        state.Logger.Info("Програму завершено. Дані збережено.");
    }
    catch (Exception ex)
    {
        state.Logger.Error("Помилка при завершенні програми: " + ex.Message);
    }
});

app.MapGet("/", () =>
{
    var students = state.GetStudents();
    var jsonText = JsonFileService.ReadJsonText(state.Settings.JsonDataFilePath);
    return Results.Content(BuildPage(students, state.Settings, jsonText), "text/html; charset=utf-8", Encoding.UTF8);
});

app.MapPost("/add", async (HttpContext ctx) =>
{
    var form = await ctx.Request.ReadFormAsync();
    var student = new Student
    {
        FullName = form["FullName"].ToString(),
        GroupName = form["GroupName"].ToString(),
        Age = int.TryParse(form["Age"], out var age) ? age : 0,
        AverageScore = double.TryParse(form["AverageScore"], out var score) ? score : 0
    };
    if (!string.IsNullOrWhiteSpace(student.FullName) && !string.IsNullOrWhiteSpace(student.GroupName))
    {
        state.AddStudent(student);
        state.SaveAll();
    }
    return Results.Redirect("/");
});

app.MapPost("/save", () =>
{
    state.SaveAll();
    return Results.Redirect("/");
});

app.MapPost("/settings", async (HttpContext ctx) =>
{
    var form = await ctx.Request.ReadFormAsync();
    var xmlDataFilePath = form["XmlDataFilePath"].ToString();
    var jsonDataFilePath = form["JsonDataFilePath"].ToString();
    var autoSaveMinutes = int.TryParse(form["AutoSaveMinutes"], out var minutes) ? minutes : 10;
    state.UpdateSettings(xmlDataFilePath, jsonDataFilePath, autoSaveMinutes);
    state.SaveAll();
    return Results.Redirect("/");
});

app.Run("http://localhost:5100");

static string BuildPage(List<Student> students, AppSettings settings, string jsonText)
{
    var rows = students.Count == 0
        ? "<tr><td colspan='4'>Дані відсутні</td></tr>"
        : string.Join("", students.Select(s => $@"
            <tr>
                <td>{WebUtility.HtmlEncode(s.FullName)}</td>
                <td>{WebUtility.HtmlEncode(s.GroupName)}</td>
                <td>{s.Age}</td>
                <td>{s.AverageScore:F1}</td>
            </tr>"));

    var encodedJson = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(jsonText) ? "{ }" : jsonText);

    return $@"<!DOCTYPE html>
<html lang='uk'>
<head>
<meta charset='utf-8'>
<meta name='viewport' content='width=device-width, initial-scale=1'>
<title>Практична робота 5 — JSON</title>
<style>
body {{ font-family: Arial, sans-serif; margin: 24px; background:#f5f7fb; color:#222; }}
h1, h2 {{ margin-bottom: 12px; }}
.grid {{ display:grid; grid-template-columns: 1fr 1fr; gap:20px; align-items:start; }}
.card {{ background:#fff; padding:18px; border-radius:14px; box-shadow:0 2px 10px rgba(0,0,0,.08); }}
label {{ display:block; margin-top:10px; font-weight:600; }}
input {{ width:100%; padding:10px; margin-top:4px; border:1px solid #ccd3dd; border-radius:10px; box-sizing:border-box; }}
button {{ margin-top:14px; padding:10px 16px; border:none; border-radius:10px; cursor:pointer; background:#2563eb; color:white; }}
button.secondary {{ background:#475569; }}
table {{ width:100%; border-collapse:collapse; background:#fff; }}
th, td {{ border:1px solid #d7deea; padding:10px; text-align:left; }}
th {{ background:#e9eef8; }}
.hint {{ color:#4b5563; font-size:14px; }}
pre {{ white-space:pre-wrap; background:#0f172a; color:#e2e8f0; padding:14px; border-radius:12px; overflow:auto; }}
@media (max-width: 900px) {{ .grid {{ grid-template-columns: 1fr; }} }}
</style>
</head>
<body>
<h1>Практична робота 5. Серіалізація та десеріалізація даних у форматі JSON</h1>
<p class='hint'>Додано JSON-серіалізацію через DataContractJsonSerializer. Варіант: студент / група.</p>

<div class='grid'>
<div class='card'>
<h2>Додати студента</h2>
<form method='post' action='/add'>
<label>ПІБ</label>
<input name='FullName' required />
<label>Група</label>
<input name='GroupName' required />
<label>Вік</label>
<input name='Age' type='number' min='0' max='100' value='18' />
<label>Середній бал</label>
<input name='AverageScore' type='number' min='0' max='100' step='0.1' value='75' />
<button type='submit'>Додати</button>
</form>
<form method='post' action='/save'>
<button class='secondary' type='submit'>Зберегти зараз</button>
</form>
</div>

<div class='card'>
<h2>Налаштування</h2>
<form method='post' action='/settings'>
<label>XML файл даних</label>
<input name='XmlDataFilePath' value={WebUtility.HtmlEncode(settings.XmlDataFilePath)}' />
<label>JSON файл даних</label>
<input name='JsonDataFilePath' value={WebUtility.HtmlEncode(settings.JsonDataFilePath)}' />
<label>Період автозбереження (хв.)</label>
<input name='AutoSaveMinutes' type='number' min='1' value={settings.AutoSaveMinutes}' />
<button type='submit'>Зберегти налаштування</button>
</form>
</div>
</div>

<div class='card' style='margin-top:20px;'>
<h2>Перелік студентів</h2>
<table>
<thead><tr><th>ПІБ</th><th>Група</th><th>Вік</th><th>Середній бал</th></tr></thead>
<tbody>{rows}</tbody>
</table>
</div>

<div class='card' style='margin-top:20px;'>
<h2>Результат серіалізації у JSON</h2>
<pre>{encodedJson}</pre>
</div>
</body>
</html>";
}
