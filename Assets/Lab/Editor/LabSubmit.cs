using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

// Отправка результатов лабораторки преподавателю. Студентам менять не нужно.
public static class LabSubmit
{
    public const string DefaultServer = "http://stem.ilim.kg/platform";
    public const string LabId = "unity-lab-collections-forces";

    // Пункты уровня 3 — студент отмечает сам, преподаватель проверяет по видео
    public static readonly string[] Level3Items =
    {
        "3.1 Батут", "3.2 Ветер", "3.3 Орбита", "3.4 Дрон", "3.5 Магнит", "3.6 Рывок (бонус)",
        "4.3.1 Прыгун", "4.3.2 Тяжеловес", "4.3.3 Летун", "4.3.4 Делитель (бонус)",
        "5.3 Дорожка: партия из 10 фреймов", "5.3 Эксперименты в answers.txt",
        "5.4 Кручёный бросок (повышенная)", "5.4★ Масляная дорожка (бонус)", "5.4★★ Прицел (бонус)"
    };

    public static string StudentName
    {
        get => EditorPrefs.GetString("Lab.StudentName", "");
        set => EditorPrefs.SetString("Lab.StudentName", value);
    }

    public static string Group
    {
        get => EditorPrefs.GetString("Lab.Group", "");
        set => EditorPrefs.SetString("Lab.Group", value);
    }

    public static string GitHubLogin
    {
        get => EditorPrefs.GetString("Lab.GitHubLogin", "");
        set => EditorPrefs.SetString("Lab.GitHubLogin", value);
    }

    public static string Server
    {
        get => EditorPrefs.GetString("Lab.Server", DefaultServer);
        set => EditorPrefs.SetString("Lab.Server", value);
    }

    public static bool GetL3(int i) => EditorPrefs.GetBool("Lab.L3." + i, false);
    public static void SetL3(int i, bool v) => EditorPrefs.SetBool("Lab.L3." + i, v);

    static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

    // Собирает JSON со всеми результатами и кодом студента
    public static string BuildJson()
    {
        var l1 = LabChecks.Level1();
        var l2 = LabChecks.Level2();

        var sb = new StringBuilder();
        sb.Append("{");
        Prop(sb, "lab", LabId); sb.Append(",");
        Prop(sb, "student", StudentName.Trim()); sb.Append(",");
        Prop(sb, "group", Group.Trim()); sb.Append(",");
        Prop(sb, "github", GitHubLogin.Trim()); sb.Append(",");
        Prop(sb, "unity", Application.unityVersion); sb.Append(",");
        Prop(sb, "sentAt", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz")); sb.Append(",");
        Level(sb, "level1", l1); sb.Append(",");
        Level(sb, "level2", l2); sb.Append(",");
        Level(sb, "level4", LabChecks4.Level4()); sb.Append(",");
        Level(sb, "level5", LabChecks5.Level5()); sb.Append(",");

        sb.Append("\"level3\":{\"items\":[");
        int l3done = 0;
        for (int i = 0; i < Level3Items.Length; i++)
        {
            bool done = GetL3(i);
            if (done) l3done++;
            if (i > 0) sb.Append(",");
            sb.Append("{"); Prop(sb, "name", Level3Items[i]); sb.Append(",\"done\":").Append(done ? "true" : "false").Append("}");
        }
        sb.Append("],\"done\":").Append(l3done).Append(",\"total\":").Append(Level3Items.Length).Append("},");

        sb.Append("\"code\":{");
        Prop(sb, "Inventory.cs", ReadFile("Assets/Lab/Level1/Inventory.cs")); sb.Append(",");
        Prop(sb, "CraftingSystem.cs", ReadFile("Assets/Lab/Level2/CraftingSystem.cs"));
        foreach (var f in new[] { "Trampoline", "WindArea", "OrbitBody", "HoverDrone", "Magnet", "BallController" })
        {
            sb.Append(",");
            Prop(sb, f + ".cs", ReadFile("Assets/Lab/Level3/Scripts/" + f + ".cs"));
        }
        foreach (var f in new[] { "Weapon", "Armor", "Potion", "ItemActions", "Crate", "Goblin", "Battle" })
        {
            sb.Append(",");
            Prop(sb, f + ".cs", ReadFile("Assets/Lab/Level4/Code/" + f + ".cs"));
        }
        foreach (var f in new[] { "JumperEnemy", "HeavyEnemy", "FloatEnemy", "SplitterEnemy" })
        {
            sb.Append(",");
            Prop(sb, f + ".cs", ReadFile("Assets/Lab/Level4/Unity/" + f + ".cs"));
        }
        foreach (var f in new[] { "BowlingGame", "Leaderboard" })
        {
            sb.Append(",");
            Prop(sb, f + ".cs", ReadFile("Assets/Lab/Level5/" + f + ".cs"));
        }
        foreach (var f in new[] { "PinSetter", "BallLauncher", "HookBall" })
        {
            sb.Append(",");
            Prop(sb, f + ".cs", ReadFile("Assets/Lab/Level5/Unity/" + f + ".cs"));
        }
        sb.Append(",");
        Prop(sb, "answers5.txt", ReadFile("Assets/Lab/Level5/answers.txt"));
        sb.Append("}}");
        return sb.ToString();
    }

    static void Level(StringBuilder sb, string key, List<CheckResult> results)
    {
        int pass = 0, main = 0, mainPass = 0;
        foreach (var r in results)
        {
            if (r.Status == CheckStatus.Pass) pass++;
            if (!r.Bonus) { main++; if (r.Status == CheckStatus.Pass) mainPass++; }
        }
        sb.Append("\"").Append(key).Append("\":{");
        sb.Append("\"passed\":").Append(pass).Append(",\"total\":").Append(results.Count);
        sb.Append(",\"mainPassed\":").Append(mainPass).Append(",\"mainTotal\":").Append(main);
        sb.Append(",\"checks\":[");
        for (int i = 0; i < results.Count; i++)
        {
            var r = results[i];
            if (i > 0) sb.Append(",");
            sb.Append("{");
            Prop(sb, "name", r.Name); sb.Append(",");
            Prop(sb, "status", r.Status == CheckStatus.Pass ? "pass" : r.Status == CheckStatus.NotDone ? "notdone" : "fail"); sb.Append(",");
            sb.Append("\"bonus\":").Append(r.Bonus ? "true" : "false");
            if (!string.IsNullOrEmpty(r.Message)) { sb.Append(","); Prop(sb, "message", r.Message); }
            sb.Append("}");
        }
        sb.Append("]}");
    }

    static string ReadFile(string path)
    {
        try { return File.Exists(path) ? File.ReadAllText(path) : ""; }
        catch { return ""; }
    }

    static void Prop(StringBuilder sb, string key, string value)
    {
        sb.Append("\"").Append(Escape(key)).Append("\":\"").Append(Escape(value ?? "")).Append("\"");
    }

    static string Escape(string s)
    {
        var sb = new StringBuilder(s.Length + 16);
        foreach (char c in s)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                    else sb.Append(c);
                    break;
            }
        }
        return sb.ToString();
    }

    // Отправка в фоне. callback вызывается в главном потоке: (успех, сообщение)
    public static void Send(Action<bool, string> callback)
    {
        string json;
        try { json = BuildJson(); }
        catch (Exception e) { callback(false, "Не удалось собрать результаты: " + e.Message); return; }

        string url = Server.TrimEnd('/') + "/api/lab-result";
        Task.Run(async () =>
        {
            bool ok; string msg;
            try
            {
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await http.PostAsync(url, content);
                string body = await resp.Content.ReadAsStringAsync();
                ok = resp.IsSuccessStatusCode;
                msg = ok ? "Результаты отправлены преподавателю ✔" : $"Сервер ответил {(int)resp.StatusCode}: {Short(body)}";
            }
            catch (Exception e)
            {
                ok = false;
                msg = "Нет связи с сервером: " + (e.InnerException?.Message ?? e.Message);
            }
            EditorApplication.delayCall += () => callback(ok, msg);
        });
    }

    static string Short(string s) => string.IsNullOrEmpty(s) ? "" : (s.Length > 200 ? s.Substring(0, 200) + "…" : s);

    // Запасной путь: сохранить файл результата, чтобы отправить его вручную
    public static void SaveToFile()
    {
        string safeName = string.IsNullOrWhiteSpace(StudentName) ? "result" : StudentName.Trim().Replace(' ', '_');
        string path = EditorUtility.SaveFilePanel("Сохранить результат", "", "lab_" + safeName + ".json", "json");
        if (string.IsNullOrEmpty(path)) return;
        File.WriteAllText(path, BuildJson(), new UTF8Encoding(false));
        EditorUtility.RevealInFinder(path);
    }
}
