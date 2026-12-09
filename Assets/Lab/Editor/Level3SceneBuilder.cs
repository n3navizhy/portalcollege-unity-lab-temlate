using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Создаёт сцену уровня 3 со всеми «станциями». Студентам менять не нужно.
public static class Level3SceneBuilder
{
    const string ScenePath = "Assets/Lab/Level3/Level3_Forces.unity";
    const string MatFolder = "Assets/Lab/Level3/Materials";

    [MenuItem("Лаборатория/Уровень 3: создать или открыть сцену", priority = 20)]
    public static void BuildOrOpen()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            int choice = EditorUtility.DisplayDialogComplex("Уровень 3",
                "Сцена уже создана. Открыть её или пересоздать с нуля?\n(Ваши скрипты не пострадают, пересоздаётся только сцена.)",
                "Открыть", "Отмена", "Пересоздать");
            if (choice == 0) { EditorSceneManager.OpenScene(ScenePath); return; }
            if (choice == 1) return;
        }
        Build();
    }

    static void Build()
    {
        EnsureFolder("Assets/Lab/Level3", "Materials");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Material grey = Mat("Ground", new Color(0.55f, 0.57f, 0.6f));
        Material white = Mat("Player", new Color(1f, 0.85f, 0.3f));
        Material blue = Mat("Trampoline", new Color(0.25f, 0.45f, 0.95f));
        Material cyan = Mat("Wind", new Color(0.5f, 0.9f, 0.95f));
        Material green = Mat("Planet", new Color(0.3f, 0.75f, 0.4f));
        Material moon = Mat("Moon", new Color(0.9f, 0.9f, 0.95f));
        Material orange = Mat("Drone", new Color(1f, 0.55f, 0.15f));
        Material red = Mat("Crate", new Color(0.85f, 0.3f, 0.3f));

        // Пол
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(6f, 1f, 6f);
        Paint(ground, grey);

        // Игрок
        var player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        Paint(player, white);
        var prb = player.AddComponent<Rigidbody>();
        prb.mass = 1f;
        prb.interpolation = RigidbodyInterpolation.Interpolate;
        player.AddComponent<BallController>();
        player.AddComponent<Magnet>();

        // Камера
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 9f, -11f);
            cam.transform.LookAt(player.transform);
            cam.gameObject.AddComponent<CameraFollow>().target = player.transform;
        }

        // 3.1 Батут
        var tramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tramp.name = "3.1 Trampoline";
        tramp.transform.position = new Vector3(9f, 0.15f, 0f);
        tramp.transform.localScale = new Vector3(3f, 0.3f, 3f);
        Paint(tramp, blue);
        tramp.AddComponent<Trampoline>();
        for (int i = 0; i < 2; i++)
            Crate(new Vector3(8.5f + i, 4f + i * 1.5f, 0f), red, 0.6f, 0.5f);
        Label("3.1 Батут", new Vector3(9f, 3.5f, 2f));

        // 3.2 Зона ветра
        var wind = new GameObject("3.2 WindArea");
        wind.transform.position = new Vector3(0f, 1.5f, 12f);
        var box = wind.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(6f, 3f, 10f);
        wind.AddComponent<WindArea>();
        var windFloor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        windFloor.name = "WindFloorMarker";
        windFloor.transform.position = new Vector3(0f, 0.01f, 12f);
        windFloor.transform.localScale = new Vector3(6f, 0.02f, 10f);
        Object.DestroyImmediate(windFloor.GetComponent<BoxCollider>());
        Paint(windFloor, cyan);
        for (int i = 0; i < 3; i++)
            Crate(new Vector3(-1.5f, 0.3f, 9f + i * 3f), red, 0.5f, 0.4f);
        Label("3.2 Ветер", new Vector3(0f, 3.5f, 7f));

        // 3.3 Орбита
        var planet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        planet.name = "3.3 Planet";
        planet.transform.position = new Vector3(-14f, 3f, 0f);
        planet.transform.localScale = Vector3.one * 2.5f;
        Paint(planet, green);
        var sat = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sat.name = "3.3 Moon";
        sat.transform.position = new Vector3(-14f, 3f, 4.5f);
        sat.transform.localScale = Vector3.one * 0.6f;
        Paint(sat, moon);
        var srb = sat.AddComponent<Rigidbody>();
        srb.mass = 0.5f;
        srb.interpolation = RigidbodyInterpolation.Interpolate;
        sat.AddComponent<OrbitBody>().center = planet.transform;
        Label("3.3 Орбита", new Vector3(-14f, 6.5f, -2f));

        // 3.4 Дрон
        var drone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        drone.name = "3.4 HoverDrone";
        drone.transform.position = new Vector3(10f, 1f, 12f);
        drone.transform.localScale = new Vector3(1.2f, 0.3f, 1.2f);
        Paint(drone, orange);
        var drb = drone.AddComponent<Rigidbody>();
        drb.interpolation = RigidbodyInterpolation.Interpolate;
        drone.AddComponent<HoverDrone>();
        Label("3.4 Дрон", new Vector3(10f, 5f, 10f));

        // 3.5 Магнит — ящики
        for (int x = 0; x < 4; x++)
            for (int z = 0; z < 3; z++)
                Crate(new Vector3(-9f + x * 1.3f, 0.3f, 10f + z * 1.3f), red, 0.5f, 0.3f);
        Label("3.5 Магнит (E / Q)", new Vector3(-7f, 3f, 8f));

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = player;
        Debug.Log("Сцена уровня 3 создана: " + ScenePath + ". Нажмите Play.");
    }

    static GameObject Crate(Vector3 pos, Material m, float size, float mass)
    {
        var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = "Crate";
        c.transform.position = pos;
        c.transform.localScale = Vector3.one * size;
        Paint(c, m);
        c.AddComponent<Rigidbody>().mass = mass;
        return c;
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

        // Берём материал по умолчанию у примитива — он подходит к любому конвейеру рендера
        var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var baseMat = temp.GetComponent<Renderer>().sharedMaterial;
        Object.DestroyImmediate(temp);

        var m = new Material(baseMat) { color = color };
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }
}
