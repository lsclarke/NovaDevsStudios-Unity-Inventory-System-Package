using System;
using UnityEngine;

/// <summary>
/// The ItemData scriptable object is responsible for storing and sharing the data of items that have been detected/interacted with.
/// This way the data that is store is persistant and can write data to any file types like .txt, .csv, etc
/// </summary>

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    //Item Image
    public Texture2D texture2D;

    //Item Image
    public Sprite icon;


    //Represents the item Identification Number 
    public int ID;

    //Represents the item category 
    public String Name;

    //Represents the item category 
    public ItemCategory Category;

    //Short length item detials
    [TextArea]
    public string description;

    //Represents the item category 
    public ItemRarity Rarity;

    //How many items
    public int Quantity;

    public ItemData(int id, string name, ItemCategory category, ItemRarity rarity, int quantity)
    {
        ID = id;
        Name = name;
        Category = category;
        Rarity = rarity;
        Quantity = quantity;
    }
}
