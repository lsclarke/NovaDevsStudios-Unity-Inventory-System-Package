using System.Collections;
using System.Collections.Generic;
using System.Buffers;
using System.IO;
using UnityEngine;
using static UnityEditor.Progress;

public class InventorySystem : MonoBehaviour
{

    [Range(5, 300)]
    public int maxSlot;

    [Range(300, 0)]
    public int availableSlots;

    private Dictionary<int, Item> inventory;

    [SerializeField]
    private JSONFileWriter fileWriter;

    public Dictionary<int, Item> GetInventory()
    {
        return inventory;
    }

    public void ShowInventory()
    {
        foreach (var item in inventory)
        {
            Debug.Log($"{item.Value.Name}");
            availableSlots -= 1;
            
        }

        

    }

    public void RemoveItemFromInventory(int key)
    {
        Debug.Log($"================================================");
        inventory.Remove(key);
        availableSlots += 1;
        foreach (var item in inventory)
        {
            Debug.Log($"{item.Value.Name}");
        }
    }

    private void WriteToFile()
    {
        foreach (var item in inventory)
        {
            fileWriter.WriteToJSON(item.Value);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        availableSlots = maxSlot;
        inventory = new Dictionary<int, Item>();

        inventory.Add(1, new Item(1,"Fruit Apple", ItemCategory.Food, ItemRarity.Common, 7));
        inventory.Add(2, new Item(2,"Grand Sword", ItemCategory.Weapon, ItemRarity.Uncommon, 2));
        inventory.Add(3, new Item(3,"Dodge Charger", ItemCategory.Vehicles, ItemRarity.Rare, 1));
        inventory.Add(4, new Item(1,"Pear", ItemCategory.Food, ItemRarity.Common, 2));
        inventory.Add(5, new Item(5,"Staff", ItemCategory.Weapon, ItemRarity.Rare, 1));
        inventory.Add(6, new Item(6,"M1911", ItemCategory.Weapon, ItemRarity.Rare, 1));
        inventory.Add(7, new Item(7,"Gold Coin", ItemCategory.Collectable, ItemRarity.Rare, 15));
        inventory.Add(8, new Item(8,"Diamond", ItemCategory.Collectable, ItemRarity.Rare, 1));
        inventory.Add(9, new Item(9,"Bronze Coin", ItemCategory.Collectable, ItemRarity.Common, 55));
        inventory.Add(10, new Item(10,"Silver Fish", ItemCategory.Food, ItemRarity.Common, 12));

        ShowInventory();
        WriteToFile();

    }
}
