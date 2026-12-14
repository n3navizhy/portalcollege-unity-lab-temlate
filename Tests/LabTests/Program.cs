using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// Запускает те же проверки, что и окно «Лаборатория», и пишет grade.json.
public static class Program
{
    public static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var l1 = LabChecks.Level1();
        var l2 = LabChecks.Level2();
        var l4 = LabChecks4.Level4();
        var l5 = LabChecks5.Level5();

        var md = new StringBuilder();
        md.AppendLine("## Результаты автопроверки");
        Print("Уровень 1 — Инвентарь героя", l1, md);
        Print("Уровень 2 — Система крафта", l2, md);
        Print("Уровень 4 — Наследование и интерфейсы", l4, md);
        Print("Уровень 5 — Боулинг: счёт и рекорды", l5, md);

        string json = "{"
            + "\"level1\":" + Score(l1) + ","
            + "\"level2\":" + Score(l2) + ","
            + "\"level4\":" + Score(l4) + ","
            + "\"level5\":" + Score(l5) + ","
            + "\"commit\":\"" + (Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "") + "\","
            + "\"checkedAt\":\"" + DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ") + "\""
            + "}";
        File.WriteAllText("grade.json", json, new UTF8Encoding(false));

        string summary = Environment.GetEnvironmentVariable("GITHUB_STEP_SUMMARY");
        if (!string.IsNullOrEmpty(summary)) File.AppendAllText(summary, md.ToString());

        Console.WriteLine(json);
        return 0;
    }

    static void Print(string title, List<CheckResult> list, StringBuilder md)
    {
        Console.WriteLine();
        Console.WriteLine("=== " + title + " ===");
        md.AppendLine();
        md.AppendLine("### " + title);
        md.AppendLine();
        md.AppendLine("| | Проверка | Комментарий |");
        md.AppendLine("|---|---|---|");
        foreach (var r in list)
        {
            string mark = r.Status == CheckStatus.Pass ? "✔" : r.Status == CheckStatus.NotDone ? "…" : "✘";
            Console.WriteLine(mark + " " + r.Name + (string.IsNullOrEmpty(r.Message) || r.Status == CheckStatus.Pass ? "" : " — " + r.Message));
            string msg = r.Status == CheckStatus.Pass ? "" : (r.Message ?? "").Replace("|", "/");
            md.AppendLine("| " + mark + " | " + r.Name + " | " + msg + " |");
        }
    }

    static string Score(List<CheckResult> list)
    {
        int pass = 0, main = 0, mainPass = 0;
        foreach (var r in list)
        {
            if (r.Status == CheckStatus.Pass) pass++;
            if (!r.Bonus) { main++; if (r.Status == CheckStatus.Pass) mainPass++; }
        }
        return "{\"passed\":" + pass + ",\"total\":" + list.Count
             + ",\"mainPassed\":" + mainPass + ",\"mainTotal\":" + main + "}";
    }
}
