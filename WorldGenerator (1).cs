using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public int worldSize = 120, resolution = 100, treeCount = 115, rockCount = 55;
    public int seed = 7842;
    public Material groundMaterial, foliageMaterial, rockMaterial, waterMaterial;
    void Start()
    {
        Random.InitState(seed);
        BuildTerrain();
        BuildScenery();
        BuildRiver();
    }
    float Height(float x, float z)
    {
        float broad = Mathf.PerlinNoise((x+seed)*.018f, (z+seed)*.018f) * 5.5f;
        float detail = Mathf.PerlinNoise((x+seed)*.065f, (z+seed)*.065f) * 1.1f;
        return broad + detail - 2.5f;
    }
    void BuildTerrain()
    {
        int n = resolution;
        Mesh mesh = new Mesh(); mesh.name = "Procedural Fantasy Terrain";
        Vector3[] v = new Vector3[(n+1)*(n+1)];
        Vector2[] uv = new Vector2[v.Length];
        int[] tris = new int[n*n*6];
        for(int z=0;z<=n;z++) for(int x=0;x<=n;x++)
        {
            float wx = ((float)x/n-.5f)*worldSize, wz=((float)z/n-.5f)*worldSize;
            int i=z*(n+1)+x; v[i]=new Vector3(wx,Height(wx,wz),wz); uv[i]=new Vector2((float)x/n*8,(float)z/n*8);
        }
        int t=0;
        for(int z=0;z<n;z++) for(int x=0;x<n;x++)
        {
            int a=z*(n+1)+x,b=a+1,c=a+n+1,d=c+1;
            tris[t++]=a;tris[t++]=c;tris[t++]=b;tris[t++]=b;tris[t++]=c;tris[t++]=d;
        }
        mesh.vertices=v;mesh.uv=uv;mesh.triangles=tris;mesh.RecalculateNormals();
        GameObject terrain=new GameObject("Fantasy Terrain"); terrain.transform.SetParent(transform);
        terrain.AddComponent<MeshFilter>().sharedMesh=mesh;
        terrain.AddComponent<MeshRenderer>().sharedMaterial=groundMaterial;
        terrain.AddComponent<MeshCollider>().sharedMesh=mesh;
    }
    void BuildScenery()
    {
        for(int i=0;i<treeCount;i++)
        {
            Vector2 p=Random.insideUnitCircle*(worldSize*.46f);
            float y=Height(p.x,p.y);
            GameObject trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name="Pine Trunk"; trunk.transform.position=new Vector3(p.x,y+1,p.y);
            trunk.transform.localScale=new Vector3(.28f,1,.28f);
            GameObject crown=GameObject.CreatePrimitive(PrimitiveType.Cone);
            crown.name="Pine Canopy"; crown.transform.position=new Vector3(p.x,y+2.6f,p.y);
            crown.transform.localScale=new Vector3(2.1f,3.2f,2.1f);
            if(foliageMaterial)crown.GetComponent<Renderer>().sharedMaterial=foliageMaterial;
        }
        for(int i=0;i<rockCount;i++)
        {
            Vector2 p=Random.insideUnitCircle*(worldSize*.47f);
            GameObject rock=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name="Boulder"; rock.transform.position=new Vector3(p.x,Height(p.x,p.y)+.4f,p.y);
            rock.transform.localScale=Vector3.one*Random.Range(.7f,2.4f);
            if(rockMaterial)rock.GetComponent<Renderer>().sharedMaterial=rockMaterial;
        }
    }
    void BuildRiver()
    {
        GameObject river=GameObject.CreatePrimitive(PrimitiveType.Cube);
        river.name="Blue River"; river.transform.position=new Vector3(0,-.2f,0);
        river.transform.localScale=new Vector3(9,.12f,worldSize*.92f);
        if(waterMaterial)river.GetComponent<Renderer>().sharedMaterial=waterMaterial;
    }
}
