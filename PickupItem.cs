using UnityEngine;
public class PickupItem : MonoBehaviour
{
    public string itemName = "Crystal";
    public int amount = 1;
    public float spin = 85;
    void Update() { transform.Rotate(Vector3.up, spin * Time.deltaTime); }
    void OnTriggerEnter(Collider other)
    {
        InventorySystem inv = other.GetComponentInParent<InventorySystem>();
        if (!inv) return;
        inv.Add(itemName, amount);
        PlayerStats stats = other.GetComponentInParent<PlayerStats>();
        if (stats) stats.coins += itemName == "Gold" ? amount : 0;
        Destroy(gameObject);
    }
}
