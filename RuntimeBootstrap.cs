using UnityEngine;
using UnityEngine.UI;

public class RuntimeBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureWorld()
    {
        if (FindObjectOfType<WorldGenerator>()) return;
        GameObject world = new GameObject("Procedural World");
        world.AddComponent<WorldGenerator>();
    }
}
