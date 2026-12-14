using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Окно «Лаборатория»: проверка уровней 1–2 и сцена уровня 3.
[InitializeOnLoad]
public class LabWindow : EditorWindow
{
    const string GuidePath = "Assets/Lab/Metodichka.html";

    List<CheckResult> results;
    string resultsTitle;
    Vector2 scroll;
    bool showSend = true;
    bool showServer;
    bool sending;
    string sendStatus;
    MessageType sendType = MessageType.Info;

    static LabWindow()
    {
        // Открываем окно один раз за сессию Unity
        EditorApplication.delayCall += () =>
        {
            if (!SessionState.GetBool("Lab.Opened", false))
            {
                SessionState.SetBool("Lab.Opened", true);
                Open();
            }
        };
    }

    [MenuItem("Лаборатория/Открыть лабораторку", priority = 0)]
    public static void Open()
    {
        var w = GetWindow<LabWindow>("Лаборатория");
        w.minSize = new Vector2(420, 360);
        w.Show();
    }

    [MenuItem("Лаборатория/Открыть методичку", priority = 1)]
    public static void OpenGuide()
    {
        string full = Path.GetFullPath(GuidePath);
        if (File.Exists(full)) Application.OpenURL("file:///" + full.Replace("\\", "/"));
        else EditorUtility.DisplayDialog("Лаборатория", "Не найден файл " + GuidePath, "OK");
    }

    void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);
        Body();
        EditorGUILayout.EndScrollView();
    }

    void Update()
    {
        if (LabGit.Busy) Repaint();
    }

    void Body()
    {
        var title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 16 };
        GUILayout.Label("Лабораторная: классы, списки, словари, силы", title);
        EditorGUILayout.HelpBox(
            "Уровень 1 — Assets/Lab/Level1/Inventory.cs\n" +
            "Уровень 2 — Assets/Lab/Level2/CraftingSystem.cs\n" +
            "Уровень 3 — Assets/Lab/Level3/Scripts (Unity, силы)\n" +
            "Уровень 4 — Assets/Lab/Level4/Code и Level4/Unity (наследование, интерфейсы)\n" +
            "Уровень 5 — Assets/Lab/Level5 и Level5/Unity (боулинг: списки, словари, силы)\n\n" +
            "Напишите методы, сохраните файл, дождитесь, пока Unity перекомпилирует, и нажмите «Проверить».",
            MessageType.Info);

        if (GUILayout.Button("Открыть методичку", GUILayout.Height(26))) OpenGuide();

        GUILayout.Space(6);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Проверить уровень 1", GUILayout.Height(32)))
        {
            results = LabChecks.Level1(); resultsTitle = "Уровень 1 — Инвентарь героя";
        }
        if (GUILayout.Button("Проверить уровень 2", GUILayout.Height(32)))
        {
            results = LabChecks.Level2(); resultsTitle = "Уровень 2 — Система крафта";
        }
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("Уровень 3: создать / открыть сцену с силами", GUILayout.Height(32)))
            Level3SceneBuilder.BuildOrOpen();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Проверить уровень 4", GUILayout.Height(32)))
        {
            results = LabChecks4.Level4(); resultsTitle = "Уровень 4 — Наследование и интерфейсы";
        }
        if (GUILayout.Button("Уровень 4: сцена с врагами", GUILayout.Height(32)))
            Level4SceneBuilder.BuildOrOpen();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Проверить уровень 5", GUILayout.Height(32)))
        {
            results = LabChecks5.Level5(); resultsTitle = "Уровень 5 — Боулинг: счёт и рекорды";
        }
        if (GUILayout.Button("Уровень 5: создать дорожку", GUILayout.Height(32)))
            Level5SceneBuilder.BuildOrOpen();
        EditorGUILayout.EndHorizontal();

        DrawSend();

        if (results == null) return;

        GUILayout.Space(8);
        int pass = 0, main = 0, mainPass = 0;
        foreach (var r in results)
        {
            if (r.Status == CheckStatus.Pass) pass++;
            if (!r.Bonus) { main++; if (r.Status == CheckStatus.Pass) mainPass++; }
        }
        GUILayout.Label($"{resultsTitle}: основные {mainPass}/{main}, всего {pass}/{results.Count}", EditorStyles.boldLabel);
        if (mainPass == main)
            EditorGUILayout.HelpBox("Все основные задачи решены! Беритесь за бонусы или следующий уровень.", MessageType.None);

        var rich = new GUIStyle(EditorStyles.label) { richText = true, wordWrap = true };
        foreach (var r in results)
        {
            string mark, color;
            switch (r.Status)
            {
                case CheckStatus.Pass: mark = "✔"; color = "#3BA55C"; break;
                case CheckStatus.NotDone: mark = "…"; color = "#9A9A9A"; break;
                default: mark = "✘"; color = "#E05252"; break;
            }
            GUILayout.Label($"<color={color}><b>{mark}</b></color>  {r.Name}", rich);
            if (r.Status != CheckStatus.Pass && !string.IsNullOrEmpty(r.Message))
                GUILayout.Label($"      <color={color}>{r.Message}</color>", rich);
        }
    }

    void DrawSend()
    {
        GUILayout.Space(6);
        showSend = EditorGUILayout.Foldout(showSend, "Отправить результат преподавателю", true, EditorStyles.foldoutHeader);
        if (!showSend) return;

        EditorGUI.indentLevel++;
        LabSubmit.StudentName = EditorGUILayout.TextField("Фамилия и имя", LabSubmit.StudentName);
        LabSubmit.Group = EditorGUILayout.TextField("Группа", LabSubmit.Group);
        LabSubmit.GitHubLogin = EditorGUILayout.TextField("Логин GitHub", LabSubmit.GitHubLogin);

        GUILayout.Label("Уровни 3–5 — отметьте, что работает (проверю по видео):", EditorStyles.miniBoldLabel);
        for (int i = 0; i < LabSubmit.Level3Items.Length; i++)
        {
            bool v = LabSubmit.GetL3(i);
            bool nv = EditorGUILayout.ToggleLeft(LabSubmit.Level3Items[i], v);
            if (nv != v) LabSubmit.SetL3(i, nv);
        }

        showServer = EditorGUILayout.Foldout(showServer, "Адрес сервера", true);
        if (showServer)
        {
            LabSubmit.Server = EditorGUILayout.TextField("Сервер", LabSubmit.Server);
            if (GUILayout.Button("Сбросить адрес", GUILayout.Width(140))) LabSubmit.Server = LabSubmit.DefaultServer;
        }
        EditorGUI.indentLevel--;

        bool ready = !string.IsNullOrWhiteSpace(LabSubmit.StudentName) && !string.IsNullOrWhiteSpace(LabSubmit.Group);
        EditorGUILayout.BeginHorizontal();
        GUI.enabled = ready && !sending;
        if (GUILayout.Button(sending ? "Отправляю…" : "Отправить результат", GUILayout.Height(30)))
        {
            sending = true;
            sendStatus = "Проверяю все уровни и отправляю…";
            sendType = MessageType.Info;
            LabSubmit.Send((ok, msg) =>
            {
                sending = false;
                sendStatus = msg;
                sendType = ok ? MessageType.Info : MessageType.Error;
                Repaint();
            });
        }
        GUI.enabled = ready;
        if (GUILayout.Button("Сохранить в файл", GUILayout.Height(30), GUILayout.Width(150))) LabSubmit.SaveToFile();
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(4);
        GUILayout.Label("GitHub", EditorStyles.miniBoldLabel);
        EditorGUILayout.BeginHorizontal();
        GUI.enabled = ready && !LabGit.Busy && !string.IsNullOrWhiteSpace(LabSubmit.GitHubLogin);
        if (GUILayout.Button(LabGit.Busy ? "Работаю…" : "Сдать на GitHub", GUILayout.Height(30)))
            LabGit.Submit(_ => Repaint());
        GUI.enabled = !LabGit.Busy;
        if (GUILayout.Button("Получить новые задания", GUILayout.Height(30)))
            LabGit.Update(_ => Repaint());
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();
        GUI.enabled = !LabGit.Busy;
        if (GUILayout.Button("Выйти из GitHub (в конце пары)", GUILayout.Height(22)))
        {
            if (EditorUtility.DisplayDialog("Выйти из GitHub",
                "Сбросить вход в GitHub на этом компьютере и очистить ваше имя в окне?", "Выйти", "Отмена"))
                LabGit.Logout(_ => Repaint());
        }
        GUI.enabled = true;
        if (!string.IsNullOrEmpty(LabGit.Log))
            EditorGUILayout.HelpBox(LabGit.Log, LabGit.Log.StartsWith("✘") || LabGit.Log.Contains("\n✘") ? MessageType.Error : MessageType.Info);

        if (!ready) EditorGUILayout.HelpBox("Заполните фамилию, имя и группу.", MessageType.Warning);
        if (!string.IsNullOrEmpty(sendStatus)) EditorGUILayout.HelpBox(sendStatus, sendType);
        if (sendType == MessageType.Error && !sending)
            EditorGUILayout.HelpBox("Нет связи? Нажмите «Сохранить в файл» и отправьте файл в Discord.", MessageType.None);
    }
}
