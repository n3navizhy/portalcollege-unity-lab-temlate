using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

// Сдача работы на GitHub и получение новых заданий. Студентам менять не нужно.
// Нужен установленный Git для Windows (в нём есть Git Credential Manager — окно входа в GitHub).
public static class LabGit
{
    public static bool Busy { get; private set; }
    public static string Log { get; private set; } = "";

    static string Root => Path.GetDirectoryName(Application.dataPath);

    // Снимок данных Unity, собранный до перехода в фоновый поток.
    sealed class GitContext
    {
        public string Root;
        public string StudentName;
        public string GitHubLogin;
    }

    struct GitResult { public int Code; public string Out; }

    static GitResult Git(GitContext context, string args, string stdin = null, int timeoutMs = 180000)
    {
        var psi = new ProcessStartInfo("git", args)
        {
            WorkingDirectory = context.Root,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = stdin != null,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        psi.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0";
        try
        {
            using (var p = Process.Start(psi))
            {
                if (stdin != null) { p.StandardInput.Write(stdin); p.StandardInput.Close(); }
                var outTask = p.StandardOutput.ReadToEndAsync();
                var errTask = p.StandardError.ReadToEndAsync();
                if (!p.WaitForExit(timeoutMs))
                {
                    try { p.Kill(); } catch { }
                    return new GitResult { Code = -2, Out = "Git не ответил за " + timeoutMs / 1000 + " с" };
                }
                return new GitResult { Code = p.ExitCode, Out = (outTask.Result + errTask.Result).Trim() };
            }
        }
        catch (Exception e)
        {
            return new GitResult { Code = -1, Out = "Не удалось запустить git: " + e.Message };
        }
    }

    // Запуск в фоне, чтобы Unity не зависал. done вызывается в главном потоке.
    static void RunAsync(Func<StringBuilder, GitContext, bool> work, Action<bool> done)
    {
        if (Busy) return;
        var context = new GitContext
        {
            Root = Root,
            StudentName = LabSubmit.StudentName.Trim(),
            GitHubLogin = LabSubmit.GitHubLogin.Trim()
        };
        Busy = true;
        var log = new StringBuilder();
        Task.Run(() =>
        {
            bool ok;
            try { ok = work(log, context); }
            catch (Exception e) { log.AppendLine("Ошибка: " + e.Message); ok = false; }
            string text = log.ToString().Trim();
            EditorApplication.delayCall += () =>
            {
                Busy = false;
                Log = text;
                done?.Invoke(ok);
            };
        });
    }

    static bool Step(StringBuilder log, string title, GitResult r, bool mustSucceed = true)
    {
        if (r.Code == 0 || !mustSucceed) return true;
        log.AppendLine("✘ " + title);
        if (!string.IsNullOrEmpty(r.Out)) log.AppendLine(Short(r.Out));
        return false;
    }

    static string Short(string s) => s.Length > 600 ? s.Substring(s.Length - 600) : s;

    // Общие проверки перед любой операцией
    static bool Prepare(StringBuilder log, GitContext context)
    {
        var v = Git(context, "--version");
        if (v.Code != 0)
        {
            log.AppendLine("✘ Git не найден. Попросите преподавателя установить Git для Windows (git-scm.com).");
            return false;
        }
        var repo = Git(context, "rev-parse --is-inside-work-tree");
        if (repo.Code != 0)
        {
            log.AppendLine("✘ Этот проект не скачан с GitHub (нет папки .git).");
            log.AppendLine("Склонируйте свой репозиторий по методичке и откройте его в Unity.");
            return false;
        }
        // Имя автора коммитов — из полей окна
        string name = context.StudentName;
        string login = context.GitHubLogin;
        if (name.Length > 0) Git(context, "config user.name \"" + name.Replace("\"", "") + "\"");
        if (login.Length > 0) Git(context, "config user.email \"" + login.Replace("\"", "") + "@users.noreply.github.com\"");
        return true;
    }

    static bool CommitAll(StringBuilder log, GitContext context, string message)
    {
        if (!Step(log, "Не удалось добавить файлы", Git(context, "add -A"))) return false;
        var c = Git(context, "commit -m \"" + message.Replace("\"", "'") + "\"");
        if (c.Code != 0 && !c.Out.Contains("nothing to commit") && !c.Out.Contains("нечего коммитить"))
            return Step(log, "Не удалось сохранить коммит", c);
        return true;
    }

    // ---------- Сдать ----------
    public static void Submit(Action<bool> done)
    {
        // Результаты проверок собираем в главном потоке (там запускается код студента)
        string json, summary;
        try
        {
            json = LabSubmit.BuildJson();
            var l1 = LabChecks.Level1(); var l2 = LabChecks.Level2(); var l4 = LabChecks4.Level4(); var l5 = LabChecks5.Level5();
            summary = $"Сдача: уровень 1 {Passed(l1)}/{l1.Count}, уровень 2 {Passed(l2)}/{l2.Count}, уровень 4 {Passed(l4)}/{l4.Count}, уровень 5 {Passed(l5)}/{l5.Count}";
            File.WriteAllText(Path.Combine(Root, "lab-results.json"), json, new UTF8Encoding(false));
        }
        catch (Exception e)
        {
            Log = "✘ Не удалось собрать результаты: " + e.Message;
            done?.Invoke(false);
            return;
        }

        RunAsync((log, context) =>
        {
            if (!Prepare(log, context)) return false;
            if (!CommitAll(log, context, summary)) return false;

            var pull = Git(context, "pull --no-rebase --no-edit origin main");
            if (pull.Code != 0 && !pull.Out.Contains("couldn't find remote ref"))
            {
                Git(context, "merge --abort");
                log.AppendLine("✘ Не удалось получить изменения с GitHub. Позовите преподавателя.");
                log.AppendLine(Short(pull.Out));
                return false;
            }

            var push = Git(context, "push origin HEAD:main");
            if (!Step(log, "Не удалось отправить на GitHub (проверьте вход в аккаунт и интернет)", push)) return false;

            log.AppendLine("✔ Работа сдана: " + summary);
            var url = Git(context, "remote get-url origin");
            if (url.Code == 0) log.AppendLine("Репозиторий: " + url.Out.Replace(".git", ""));
            log.AppendLine("Через 1–2 минуты на GitHub появится результат автопроверки (вкладка Actions).");
            return true;
        }, done);
    }

    static int Passed(System.Collections.Generic.List<CheckResult> list)
    {
        int n = 0;
        foreach (var r in list) if (r.Status == CheckStatus.Pass) n++;
        return n;
    }

    // ---------- Получить новые задания ----------
    public static void Update(Action<bool> done)
    {
        RunAsync((log, context) =>
        {
            if (!Prepare(log, context)) return false;

            string upstream = ReadUpstream(context);
            if (string.IsNullOrEmpty(upstream))
            {
                log.AppendLine("✘ В файле .lab/config.json не указан адрес репозитория с заданиями.");
                return false;
            }
            if (Git(context, "remote get-url upstream").Code != 0)
                Git(context, "remote add upstream " + upstream);
            else
                Git(context, "remote set-url upstream " + upstream);

            if (!CommitAll(log, context, "Автосохранение перед получением заданий")) return false;

            if (!Step(log, "Не удалось скачать задания", Git(context, "fetch upstream"))) return false;

            var merge = Git(context, "merge upstream/main --no-edit -m \"Новые задания от преподавателя\"");
            if (merge.Code != 0)
            {
                Git(context, "merge --abort");
                log.AppendLine("✘ Новые задания конфликтуют с вашими файлами. Ничего не изменено — позовите преподавателя.");
                log.AppendLine(Short(merge.Out));
                return false;
            }

            Git(context, "push origin HEAD:main");
            log.AppendLine(merge.Out.Contains("Already up to date") || merge.Out.Contains("Уже актуально")
                ? "✔ Новых заданий нет — у вас всё актуально."
                : "✔ Новые задания получены. Unity сейчас обновит файлы.");
            return true;
        }, ok =>
        {
            if (ok) AssetDatabase.Refresh();
            done?.Invoke(ok);
        });
    }

    static string ReadUpstream(GitContext context)
    {
        try
        {
            string path = Path.Combine(context.Root, ".lab", "config.json");
            if (!File.Exists(path)) return null;
            var m = Regex.Match(File.ReadAllText(path), "\"upstream\"\\s*:\\s*\"([^\"]+)\"");
            return m.Success ? m.Groups[1].Value : null;
        }
        catch { return null; }
    }

    // ---------- Выйти ----------
    public static void Logout(Action<bool> done)
    {
        RunAsync((log, context) =>
        {
            Git(context, "credential reject", "protocol=https\nhost=github.com\n\n");
            Git(context, "config --unset user.name");
            Git(context, "config --unset user.email");
            log.AppendLine("✔ Вход в GitHub на этом компьютере сброшен. Следующий студент войдёт под своим аккаунтом.");
            return true;
        }, ok =>
        {
            LabSubmit.StudentName = "";
            LabSubmit.Group = "";
            LabSubmit.GitHubLogin = "";
            done?.Invoke(ok);
        });
    }
}
