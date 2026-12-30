using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("World")]
    public int size = 100;
    public int treeCount = 90;
    public int rockCount = 45;
    public int seed = 1234;
    public Material grassMaterial;
    public Material treeMaterial;
    public Material rockMaterial;

    void Start()
    {
        Random.InitState(seed);
        GenerateGround();
        GenerateScenery();
        CreateSun();
    }

    void GenerateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "World Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(size / 10f, 1, size / 10f);
        if (grassMaterial) ground.GetComponent<Renderer>().sharedMaterial = grassMaterial;
    }

    void GenerateScenery()
    {
        for (int i = 0; i < treeCount; i++)
        {
            Vector3 p = RandomPoint();
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Procedural Tree Trunk";
            trunk.transform.position = p + Vector3.up * 1.1f;
            trunk.transform.localScale = new Vector3(.35f, 1.1f, .35f);
            if (treeMaterial) trunk.GetComponent<Renderer>().sharedMaterial = treeMaterial;

            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Tree Crown";
            crown.transform.position = p + Vector3.up * 2.8f;
            crown.transform.localScale = new Vector3(2.2f, 2.5f, 2.2f);
            if (treeMaterial) crown.GetComponent<Renderer>().sharedMaterial = treeMaterial;
        }

        for (int i = 0; i < rockCount; i++)
        {
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "World Rock";
            rock.transform.position = RandomPoint() + Vector3.up * .45f;
            float s = Random.Range(.5f, 1.8f);
            rock.transform.localScale = new Vector3(s * 1.4f, s, s);
            if (rockMaterial) rock.GetComponent<Renderer>().sharedMaterial = rockMaterial;
        }
    }

    Vector3 RandomPoint()
    {
        Vector2 p = Random.insideUnitCircle * (size * .47f);
        return new Vector3(p.x, 0, p.y);
    }

    void CreateSun()
    {
        if (FindObjectOfType<Light>()) return;
        GameObject sun = new GameObject("World Sun");
        Light l = sun.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
    }
}
