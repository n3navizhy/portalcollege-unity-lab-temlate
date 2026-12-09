using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Создаёт сцену уровня 4 с врагами. Студентам менять не нужно.
public static class Level4SceneBuilder
{
    const string ScenePath = "Assets/Lab/Level4/Level4_Enemies.unity";
    const string MatFolder = "Assets/Lab/Level4/Materials";

    [MenuItem("Лаборатория/Уровень 4: создать или открыть сцену", priority = 21)]
    public static void BuildOrOpen()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            int choice = EditorUtility.DisplayDialogComplex("Уровень 4",
                "Сцена уже создана. Открыть её или пересоздать с нуля?\n(Ваши скрипты не пострадают.)",
                "Открыть", "Отмена", "Пересоздать");
            if (choice == 0) { EditorSceneManager.OpenScene(ScenePath); return; }
            if (choice == 1) return;
        }
        Build();
    }

    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(MatFolder)) AssetDatabase.CreateFolder("Assets/Lab/Level4", "Materials");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(5f, 1f, 5f);
        Paint(ground, Mat("Ground4", new Color(0.55f, 0.57f, 0.6f)));

        var player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, -8f);
        Paint(player, Mat("Player4", new Color(1f, 0.85f, 0.3f)));
        var prb = player.AddComponent<Rigidbody>();
        prb.interpolation = RigidbodyInterpolation.Interpolate;
        player.AddComponent<BallController>();
        player.AddComponent<EnemyHitter>();

        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = player.transform.position + new Vector3(0f, 9f, -11f);
            cam.transform.LookAt(player.transform);
            cam.gameObject.AddComponent<CameraFollow>().target = player.transform;
        }

        Material grey = Mat("Enemy", new Color(0.6f, 0.6f, 0.65f));
        Material green = Mat("Jumper", new Color(0.3f, 0.8f, 0.4f));
        Material dark = Mat("Heavy", new Color(0.35f, 0.25f, 0.25f));
        Material violet = Mat("Float", new Color(0.65f, 0.4f, 0.95f));
        Material pink = Mat("Splitter", new Color(1f, 0.45f, 0.65f));

        Spawn<Enemy>("Обычный", new Vector3(-8f, 0.5f, 0f), grey, PrimitiveType.Cube, 1f);
        for (int i = 0; i < 3; i++) Spawn<JumperEnemy>("Прыгун", new Vector3(-4f + i * 1.5f, 0.5f, 3f), green, PrimitiveType.Cube, 0.9f);
        for (int i = 0; i < 2; i++) Spawn<HeavyEnemy>("Тяжеловес", new Vector3(3f + i * 2.2f, 0.8f, 3f), dark, PrimitiveType.Cube, 1.6f);
        for (int i = 0; i < 3; i++) Spawn<FloatEnemy>("Летун", new Vector3(-3f + i * 2f, 2f, 8f), violet, PrimitiveType.Sphere, 0.8f);
        Spawn<SplitterEnemy>("Делитель", new Vector3(7f, 0.7f, 8f), pink, PrimitiveType.Cube, 1.3f);

        Label("Обычный", new Vector3(-8f, 2.5f, 0f));
        Label("Прыгуны", new Vector3(-2.5f, 2.5f, 3f));
        Label("Тяжеловесы", new Vector3(4f, 3f, 3f));
        Label("Летуны", new Vector3(-1f, 4f, 8f));
        Label("Делитель (бонус)", new Vector3(7f, 3f, 8f));

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Сцена уровня 4 создана: " + ScenePath + ". Нажмите Play и тараньте врагов шаром.");
    }

    static void Spawn<T>(string name, Vector3 pos, Material m, PrimitiveType shape, float size) where T : Enemy
    {
        var go = GameObject.CreatePrimitive(shape);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * size;
        Paint(go, m);
        var rb = go.AddComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        go.AddComponent<T>();
    }

    static void Paint(GameObject go, Material m)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null && m != null) r.sharedMaterial = m;
    }

    static void Label(string text, Vector3 pos)
    {
        var go = new GameObject("Label " + text);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.characterSize = 0.12f;
        tm.fontSize = 64;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = Color.black;
        Font font = null;
        try
        {
#if UNITY_2022_2_OR_NEWER
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        }
        catch { }
        if (font != null)
        {
            tm.font = font;
            go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }
    }

    static Material Mat(string name, Color color)
    {
        string path = MatFolder + "/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var baseMat = temp.GetComponent<Renderer>().sharedMaterial;
        Object.DestroyImmediate(temp);
        var m = new Material(baseMat) { color = color };
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
