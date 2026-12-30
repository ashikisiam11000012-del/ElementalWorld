using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class InventoryEntry { public string itemName; public int amount; }
public class InventorySystem : MonoBehaviour
{
    public List<InventoryEntry> items = new List<InventoryEntry>();
    public void Add(string item, int amount)
    {
        InventoryEntry entry = items.Find(x => x.itemName == item);
        if (entry == null) { entry = new InventoryEntry { itemName = item, amount = 0 }; items.Add(entry); }
        entry.amount += amount;
    }
    public int Count(string item)
    {
        InventoryEntry entry = items.Find(x => x.itemName == item);
        return entry == null ? 0 : entry.amount;
    }
}
