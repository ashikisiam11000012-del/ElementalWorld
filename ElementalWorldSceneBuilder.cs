#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ElementalWorldSceneBuilder
{
    [MenuItem("Elemental World/Build Playable Demo Scene")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material green = MakeMat("Grass Green", new Color(.18f, .42f, .20f));
        Material bark = MakeMat("Tree Bark", new Color(.28f, .15f, .08f));
        Material leaf = MakeMat("Leaf Green", new Color(.08f, .32f, .12f));
        Material stone = MakeMat("Rock", new Color(.35f, .37f, .40f));
        Material hero = MakeMat("Hero Blue", new Color(.15f, .38f, .85f));
        Material enemyMat = MakeMat("Enemy Crimson", new Color(.65f, .08f, .12f));

        GameObject world = new GameObject("Procedural World");
        WorldGenerator generator = world.AddComponent<WorldGenerator>();
        generator.grassMaterial = green; generator.treeMaterial = leaf; generator.rockMaterial = stone;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        player.GetComponent<Renderer>().sharedMaterial = hero;
        Collider old = player.GetComponent<Collider>();
        Object.DestroyImmediate(old);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2; cc.radius = .45f;
        player.AddComponent<PlayerStats>();
        PlayerController pc = player.AddComponent<PlayerController>();
        PlayerCombat combat = player.AddComponent<PlayerCombat>();
        player.AddComponent<EnemyDefeatReporter>();

        GameObject cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        Camera camera = cam.AddComponent<Camera>();
        camera.fieldOfView = 65;
        cam.AddComponent<AudioListener>();
        ThirdPersonCamera tpc = cam.AddComponent<ThirdPersonCamera>();
        tpc.target = player.transform;
        pc.cameraTransform = cam.transform;

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "Forest Enemy";
        enemy.transform.position = new Vector3(0, 1, 7);
        enemy.GetComponent<Renderer>().sharedMaterial = enemyMat;
        Object.DestroyImmediate(enemy.GetComponent<Collider>());
        CharacterController ecc = enemy.AddComponent<CharacterController>();
        ecc.height = 2; ecc.radius = .45f;
        enemy.AddComponent<EnemyStats>();
        EnemyAI ai = enemy.AddComponent<EnemyAI>();
        ai.target = player.transform;

        GameObject manager = new GameObject("Game Systems");
        manager.AddComponent<GameManager>();
        QuestSystem quest = manager.AddComponent<QuestSystem>();
        SaveSystem save = manager.AddComponent<SaveSystem>();
        save.player = player.GetComponent<PlayerStats>();

        GameObject canvasObj = new GameObject("HUD Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        HUDController hud = canvasObj.AddComponent<HUDController>();
        hud.player = player.GetComponent<PlayerStats>();
        hud.combat = combat;
        hud.healthText = MakeText(canvasObj.transform, "Health", "HP: 100 / 100", new Vector2(20,-20), TextAnchor.UpperLeft);
        hud.statusText = MakeText(canvasObj.transform, "Status", "Element: Fire", new Vector2(20,-55), TextAnchor.UpperLeft);

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        Selection.activeGameObject = player;
        Debug.Log("Elemental World demo scene created. Press Play.");
    }

    static Material MakeMat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material m = new Material(shader); m.name = name; m.color = color;
        AssetDatabase.CreateAsset(m, "Assets/" + name.Replace(" ", "") + ".mat");
        return m;
    }

    static Text MakeText(Transform parent, string name, string value, Vector2 pos, TextAnchor anchor)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0,1); rt.anchorMax = new Vector2(0,1);
        rt.pivot = new Vector2(0,1); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(500,40);
        Text text = go.AddComponent<Text>();
        text.text = value; text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 22; text.color = Color.white; text.alignment = anchor;
        return text;
    }
}
#endif
