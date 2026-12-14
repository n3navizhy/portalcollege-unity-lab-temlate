using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Создаёт сцену уровня 5: дорожку, шар, 10 кеглей и табло. Студентам менять не нужно.
public static class Level5SceneBuilder
{
    const string ScenePath = "Assets/Lab/Level5/Level5_Bowling.unity";
    const string MatFolder = "Assets/Lab/Level5/Materials";

    const float LaneLength = 18f;
    const float LaneWidth = 1.05f;
    const float HeadPinZ = 16f;
    const float PinSpacing = 0.305f;

    [MenuItem("Лаборатория/Уровень 5: создать или открыть дорожку", priority = 22)]
    public static void BuildOrOpen()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            int choice = EditorUtility.DisplayDialogComplex("Уровень 5",
                "Дорожка уже создана. Открыть её или пересоздать с нуля?\n(Ваши скрипты не пострадают.)",
                "Открыть", "Отмена", "Пересоздать");
            if (choice == 0) { EditorSceneManager.OpenScene(ScenePath); return; }
            if (choice == 1) return;
        }
        Build();
    }

    static void Build()
    {
        if (!AssetDatabase.IsValidFolder(MatFolder)) AssetDatabase.CreateFolder("Assets/Lab/Level5", "Materials");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Material wood = Mat("Lane5", new Color(0.86f, 0.7f, 0.48f));
        Material gutter = Mat("Gutter5", new Color(0.35f, 0.35f, 0.4f));
        Material floor = Mat("Floor5", new Color(0.2f, 0.22f, 0.26f));
        Material ballMat = Mat("Ball5", new Color(0.2f, 0.35f, 0.9f));
        Material pinMat = Mat("Pin5", new Color(0.97f, 0.97f, 0.95f));
        Material line = Mat("Line5", new Color(0.85f, 0.2f, 0.2f));

        // Дорожка: верх на высоте 0, от z = 0 до z = 18
        Box("Lane", new Vector3(0f, -0.1f, LaneLength / 2f), new Vector3(LaneWidth, 0.2f, LaneLength), wood);
        Box("Foul line", new Vector3(0f, 0.001f, 1.2f), new Vector3(LaneWidth, 0.002f, 0.03f), line, false);
        // Желоба по бокам — чуть ниже дорожки
        float gx = LaneWidth / 2f + 0.12f;
        Box("Gutter L", new Vector3(-gx, -0.2f, LaneLength / 2f), new Vector3(0.24f, 0.2f, LaneLength), gutter);
        Box("Gutter R", new Vector3(gx, -0.2f, LaneLength / 2f), new Vector3(0.24f, 0.2f, LaneLength), gutter);
        Box("Wall L", new Vector3(-gx - 0.17f, 0.1f, LaneLength / 2f + 1f), new Vector3(0.1f, 0.8f, LaneLength + 2f), gutter);
        Box("Wall R", new Vector3(gx + 0.17f, 0.1f, LaneLength / 2f + 1f), new Vector3(0.1f, 0.8f, LaneLength + 2f), gutter);
        // Яма за кеглями и пол, который ловит всё, что упало
        Box("Pit back", new Vector3(0f, 0.2f, LaneLength + 1.6f), new Vector3(LaneWidth + 0.8f, 1.2f, 0.1f), gutter);
        Box("Floor", new Vector3(0f, -0.65f, LaneLength / 2f), new Vector3(6f, 0.1f, LaneLength + 6f), floor);

        // Шар: радиус 11 см, масса 6
        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Ball";
        ball.transform.localScale = Vector3.one * 0.22f;
        ball.transform.position = new Vector3(0f, 0.115f, 0.5f);
        Paint(ball, ballMat);
        var brb = ball.AddComponent<Rigidbody>();
        brb.mass = 6f;
        brb.interpolation = RigidbodyInterpolation.Interpolate;
        brb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        brb.isKinematic = true;
        var launcher = ball.AddComponent<BallLauncher>();
        var hook = ball.AddComponent<HookBall>();
        hook.pinsZ = HeadPinZ;

        // 10 кеглей треугольником внутри PinRack: высота 38 см, масса 1,5
        var rack = new GameObject("PinRack");
        var setter = rack.AddComponent<PinSetter>();
        int number = 1;
        float rowStep = PinSpacing * 0.866f;
        for (int row = 0; row < 4; row++)
        {
            for (int i = 0; i <= row; i++)
            {
                // Цилиндр с плоским дном, чтобы кегля стояла сама
                var pin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pin.name = "Pin " + number++;
                Object.DestroyImmediate(pin.GetComponent<Collider>());
                pin.AddComponent<MeshCollider>().convex = true;
                pin.transform.SetParent(rack.transform);
                pin.transform.localScale = new Vector3(0.12f, 0.19f, 0.12f);
                pin.transform.position = new Vector3((i - row / 2f) * PinSpacing, 0.19f, HeadPinZ + row * rowStep);
                Paint(pin, pinMat);
                var prb = pin.AddComponent<Rigidbody>();
                prb.mass = 1.5f;
                prb.interpolation = RigidbodyInterpolation.Interpolate;
            }
        }

        // Табло и правила партии
        var ctrl = new GameObject("BowlingController").AddComponent<BowlingController>();
        ctrl.ball = launcher;
        ctrl.pins = setter;
        ctrl.pinsZ = HeadPinZ;

        var cam = Camera.main;
        if (cam != null)
        {
            var follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = ball.transform;
            follow.offset = new Vector3(0f, 1.1f, -2.6f);
            follow.smooth = 3f;
            cam.transform.position = ball.transform.position + follow.offset;
            cam.transform.LookAt(ball.transform.position + Vector3.up * 0.5f);
            cam.farClipPlane = 100f;
        }

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Дорожка уровня 5 создана: " + ScenePath + ". Нажмите Play: A/D — прицел, держите пробел — сила, отпустите — бросок.");
    }

    static GameObject Box(string name, Vector3 pos, Vector3 size, Material m, bool collider = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = size;
        Paint(go, m);
        if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    static void Paint(GameObject go, Material m)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null && m != null) r.sharedMaterial = m;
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
