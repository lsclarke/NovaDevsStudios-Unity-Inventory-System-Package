using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Apple : Item
{

    public InventorySystem inventorySystem;

    public Apple(int id, string name, ItemCategory category, ItemRarity rarity, int quantity) : base(id, name, category, rarity, quantity)
    {
        id = 1;
        name = "Fruit Apple";
        category = ItemCategory.Food;
        rarity = ItemRarity.Common;
        quantity = 3;
    }

    public void AddToInventory()
    {
        inventorySystem.GetInventory().Add(1,this);
    }
    

    private IEnumerator startFunc()
    {
        yield return new WaitForSeconds(2f);
        inventorySystem.GetInventory().Add(ID, this);
        yield return new WaitForSeconds(1f);
        Destroy(this.gameObject);
        inventorySystem.ShowInventory();
    }

    private void Start()
    {
        //StartCoroutine(startFunc());
    }


}
