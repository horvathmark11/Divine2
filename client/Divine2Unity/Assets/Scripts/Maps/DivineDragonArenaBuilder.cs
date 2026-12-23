#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Creates a replaceable gameplay greybox for the Divine Dragon encounter.
/// Menu: Divine2 > Build Divine Dragon Arena.
/// All generated geometry is native Unity geometry; replace it with authored assets later.
/// </summary>
public static class DivineDragonArenaBuilder
{
    private const string ScenePath = "Assets/Scenes/DivineDragonArena.unity";

    [MenuItem("Divine2/Build Divine Dragon Arena")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "DivineDragonArena";

        Material basalt = MakeMaterial("Basalt", new Color(0.12f, 0.10f, 0.11f));
        Material darkStone = MakeMaterial("Obsidian", new Color(0.055f, 0.045f, 0.055f));
        Material lava = MakeMaterial("MoltenLava", new Color(1f, 0.16f, 0.015f), true);
        Material gold = MakeMaterial("AncientGold", new Color(0.72f, 0.39f, 0.08f), true);

        GameObject root = new GameObject("DIVINE2_DRAGON_REALM");
        CreateArenaFloor(root.transform, basalt, darkStone, lava);
        CreatePerimeter(root.transform, basalt, gold);
        CreateLavaChannels(root.transform, lava);
        GameObject dragon = CreateDragonPlaceholder(root.transform, basalt, lava, gold);
        dragon.transform.position = new Vector3(0f, 0f, 10f);
        CreatePlayerSpawn(root.transform);

        RenderSettings.ambientLight = new Color(0.24f, 0.20f, 0.22f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.19f, 0.13f, 0.14f);
        RenderSettings.fogDensity = 0.006f;

        var lightObject = new GameObject("Lava_Rim_Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.22f, 0.06f);
        light.intensity = 5f;
        light.range = 42f;
        lightObject.transform.position = new Vector3(0f, 8f, 10f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        Selection.activeGameObject = dragon;
        Debug.Log("Divine Dragon Arena greybox created at " + ScenePath +
                  ". Replace the dragon placeholder with the final rigged dragon FBX.");
    }

    private static Material MakeMaterial(string name, Color color, bool emissive = false)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader) { name = name };
        material.color = color;
        if (emissive && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 2.5f);
        }
        return material;
    }

    private static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private static void CreateArenaFloor(Transform root, Material basalt, Material darkStone, Material lava)
    {
        Cube(root, "Arena_Base", new Vector3(0f, -1f, 0f), new Vector3(100f, 2f, 100f), darkStone);
        for (int x = -4; x <= 4; x++)
        for (int z = -4; z <= 4; z++)
        {
            Cube(root, "Basalt_Tile", new Vector3(x * 8f, 0.04f, z * 8f),
                new Vector3(7.7f, 0.18f, 7.7f), basalt);
        }
        var altar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        altar.name = "Dragon_Altar";
        altar.transform.SetParent(root);
        altar.transform.localPosition = new Vector3(0f, 0.2f, 12f);
        altar.transform.localScale = new Vector3(15f, 0.35f, 15f);
        altar.GetComponent<Renderer>().sharedMaterial = lava;
    }

    private static void CreatePerimeter(Transform root, Material stone, Material gold)
    {
        for (int i = 0; i < 16; i++)
        {
            float angle = i * Mathf.PI * 2f / 16f;
            Vector3 p = new Vector3(Mathf.Cos(angle) * 43f, 0f, Mathf.Sin(angle) * 43f);
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Ruined_Obsidian_Pillar";
            pillar.transform.SetParent(root);
            pillar.transform.localPosition = p + Vector3.up * 5f;
            pillar.transform.localScale = new Vector3(2.4f, 5f, 2.4f);
            pillar.GetComponent<Renderer>().sharedMaterial = stone;
            Cube(root, "Gold_Rune", p + Vector3.up * 10.1f, new Vector3(2.7f, 0.25f, 2.7f), gold);
        }
    }

    private static void CreateLavaChannels(Transform root, Material lava)
    {
        for (int i = -3; i <= 3; i++)
        {
            Cube(root, "Lava_Channel_X", new Vector3(i * 11f, 0.17f, 0f),
                new Vector3(0.55f, 0.12f, 76f), lava);
            Cube(root, "Lava_Channel_Z", new Vector3(0f, 0.18f, i * 11f),
                new Vector3(76f, 0.12f, 0.55f), lava);
        }
    }

    private static GameObject CreateDragonPlaceholder(Transform root, Material scales, Material magma, Material gold)
    {
        var dragon = new GameObject("Divine_Sarkany_Hadur_PLACEHOLDER");
        dragon.transform.SetParent(root);
        AddSphere(dragon.transform, "Torso", new Vector3(0f, 5.2f, 0f), new Vector3(5.5f, 4.2f, 9f), scales);
        AddSphere(dragon.transform, "Chest_Armor", new Vector3(0f, 5.1f, 4.4f), new Vector3(5.7f, 4.6f, 3.2f), gold);
        AddSphere(dragon.transform, "Neck", new Vector3(0f, 7.2f, 6.5f), new Vector3(2.5f, 3.2f, 4.2f), scales);
        AddSphere(dragon.transform, "Head", new Vector3(0f, 8.5f, 9.2f), new Vector3(3.2f, 2.5f, 3.6f), scales);
        AddSphere(dragon.transform, "Jaw_Magma", new Vector3(0f, 7.3f, 10.3f), new Vector3(2.5f, 0.8f, 2.4f), magma);
        AddHorn(dragon.transform, "Horn_L", new Vector3(-1.5f, 10.3f, 8.6f), gold);
        AddHorn(dragon.transform, "Horn_R", new Vector3(1.5f, 10.3f, 8.6f), gold);
        AddSphere(dragon.transform, "Wing_L", new Vector3(-7f, 8f, -0.5f), new Vector3(7f, 0.35f, 8f), magma);
        AddSphere(dragon.transform, "Wing_R", new Vector3(7f, 8f, -0.5f), new Vector3(7f, 0.35f, 8f), magma);
        AddLeg(dragon.transform, "Front_Leg_L", new Vector3(-2.6f, 2.5f, 4.4f), scales, gold);
        AddLeg(dragon.transform, "Front_Leg_R", new Vector3(2.6f, 2.5f, 4.4f), scales, gold);
        AddLeg(dragon.transform, "Rear_Leg_L", new Vector3(-2.4f, 2.2f, -4.2f), scales, gold);
        AddLeg(dragon.transform, "Rear_Leg_R", new Vector3(2.4f, 2.2f, -4.2f), scales, gold);
        AddSphere(dragon.transform, "Tail", new Vector3(0f, 4.1f, -8f), new Vector3(1.5f, 1.5f, 7f), scales);

        var boss = dragon.AddComponent<DivineDragonBoss>();
        var mouth = new GameObject("MouthSocket").transform;
        mouth.SetParent(dragon.transform);
        mouth.localPosition = new Vector3(0f, 7.7f, 11f);
        mouth.localRotation = Quaternion.identity;
        SetPrivateField(boss, "mouthSocket", mouth);
        var left = new GameObject("LeftClawSocket").transform;
        left.SetParent(dragon.transform);
        left.localPosition = new Vector3(-3f, 2f, 6f);
        var right = new GameObject("RightClawSocket").transform;
        right.SetParent(dragon.transform);
        right.localPosition = new Vector3(3f, 2f, 6f);
        SetPrivateField(boss, "leftClawSocket", left);
        SetPrivateField(boss, "rightClawSocket", right);
        return dragon;
    }

    private static void AddSphere(Transform parent, string name, Vector3 pos, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static void AddHorn(Transform parent, string name, Vector3 pos, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cone);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(0.65f, 2.4f, 0.65f);
        go.transform.localRotation = Quaternion.Euler(0f, 0f, name.EndsWith("L") ? 25f : -25f);
        go.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static void AddLeg(Transform parent, string name, Vector3 pos, Material scales, Material claws)
    {
        AddSphere(parent, name, pos, new Vector3(1.8f, 3.6f, 2f), scales);
        AddSphere(parent, name + "_Claw", pos + new Vector3(0f, -1.6f, 0.8f),
            new Vector3(2.2f, 0.55f, 1.7f), claws);
    }

    private static void CreatePlayerSpawn(Transform root)
    {
        var spawn = new GameObject("PlayerSpawn");
        spawn.transform.SetParent(root);
        spawn.transform.position = new Vector3(0f, 0.2f, -30f);
        spawn.AddComponent<Transform>();
    }

    private static void SetPrivateField(object target, string field, object value)
    {
        var info = target.GetType().GetField(field, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic);
        if (info != null) info.SetValue(target, value);
    }
}
#endif
