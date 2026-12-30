#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ElementalWorldSceneBuilder
{
    [MenuItem("Elemental World/Build Ultra Demo Scene")]
    public static void Build()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets","Scenes");
        Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Material grass=Mat("Meadow",new Color(.18f,.38f,.17f));
        Material leaves=Mat("Forest Green",new Color(.08f,.28f,.10f));
        Material stone=Mat("Granite",new Color(.35f,.37f,.4f));
        Material water=Mat("River Blue",new Color(.04f,.35f,.72f));
        Material hero=Mat("Hero Azure",new Color(.12f,.32f,.9f));
        Material enemyMat=Mat("Enemy Ruby",new Color(.68f,.06f,.1f));

        GameObject world=new GameObject("Generated Fantasy World");
        WorldGenerator wg=world.AddComponent<WorldGenerator>();
        wg.groundMaterial=grass;wg.foliageMaterial=leaves;wg.rockMaterial=stone;wg.waterMaterial=water;

        GameObject player=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name="Player Hero";player.tag="Player";player.transform.position=new Vector3(0,3,-12);
        player.GetComponent<Renderer>().sharedMaterial=hero;
        Object.DestroyImmediate(player.GetComponent<Collider>());
        CharacterController cc=player.AddComponent<CharacterController>();cc.height=2;cc.radius=.45f;
        PlayerStats stats=player.AddComponent<PlayerStats>();
        player.AddComponent<InventorySystem>();
        PlayerController pc=player.AddComponent<PlayerController>();pc.stats=stats;
        PlayerCombat combat=player.AddComponent<PlayerCombat>();
        LockOnSystem lockon=player.AddComponent<LockOnSystem>();

        GameObject cameraObj=new GameObject("Main Camera");cameraObj.tag="MainCamera";
        cameraObj.AddComponent<Camera>();cameraObj.AddComponent<AudioListener>();
        ThirdPersonCamera cam=cameraObj.AddComponent<ThirdPersonCamera>();cam.target=player.transform;
        pc.cameraTransform=cameraObj.transform;

        for(int i=0;i<7;i++)
        {
            GameObject enemy=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name=i==6?"Forest Guardian Boss":"Forest Wraith";
            enemy.transform.position=new Vector3(Random.Range(-12,12),3,Random.Range(4,32));
            enemy.GetComponent<Renderer>().sharedMaterial=enemyMat;
            Object.DestroyImmediate(enemy.GetComponent<Collider>());
            CharacterController ec=enemy.AddComponent<CharacterController>();ec.height=2;ec.radius=.5f;
            EnemyStats es=enemy.AddComponent<EnemyStats>();es.isBoss=i==6;es.maxHealth=i==6?500:70;es.health=es.maxHealth;es.damage=i==6?25:12;es.xpReward=i==6?300:35;
            EnemyAI ai=enemy.AddComponent<EnemyAI>();ai.target=player.transform;ai.moveSpeed=i==6?3.2f:2.7f;
        }

        GameObject systems=new GameObject("Game Systems");
        QuestSystem quest=systems.AddComponent<QuestSystem>();
        SaveSystem save=systems.AddComponent<SaveSystem>();save.player=stats;
        GameObject sunObj=new GameObject("Sun");Light sun=sunObj.AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.2f;sunObj.transform.rotation=Quaternion.Euler(45,-35,0);
        DayNightCycle cycle=systems.AddComponent<DayNightCycle>();cycle.sun=sun;

        GameObject canvas=new GameObject("HUD");RuntimeHUD hud=canvas.AddComponent<RuntimeHUD>();hud.player=stats;hud.combat=combat;hud.quest=quest;

        GameObject esys=new GameObject("EventSystem");esys.AddComponent<UnityEngine.EventSystems.EventSystem>();esys.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true)};
        Selection.activeGameObject=player;
        Debug.Log("Ultra demo scene generated. Press Play to test.");
    }

    static Material Mat(string name,Color color)
    {
        Shader s=Shader.Find("Universal Render Pipeline/Lit");if(!s)s=Shader.Find("Standard");
        Material m=new Material(s);m.name=name;m.color=color;
        string path="Assets/"+name.Replace(" ","")+".mat";
        AssetDatabase.CreateAsset(m,path);return m;
    }
}
#endif
