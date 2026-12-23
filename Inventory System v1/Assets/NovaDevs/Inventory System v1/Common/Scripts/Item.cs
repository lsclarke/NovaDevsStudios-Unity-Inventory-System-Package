using NUnit.Framework.Interfaces;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

/// <summary>
/// The Item script is the parent/base script for all items and interactable objects within the interaction system! 
/// The interaction system is looking for gameObjects that are children of this class meaning scripts inherits from this class and not MonoBehaviour.
///  This script also implements 
/// </summary>
public class Item : MonoBehaviour 
{

    // These Unity Event variables are responsible for initiating and ending interaction actions in the scene
    public UnityEvent actionEvents;
    public UnityEvent cancelEvents;

    //Represents the item Identification Number 
    public int ID;

    //Represents the item category 
    public String Name;

    //Represents the item category 
    public ItemCategory category;

    //Short length item detials
    [TextArea]
    public string description;

    //Represents the item category 
    public ItemRarity rarity;

    //How many items
    public int quantity;

    /// <summary>
    /// Here is the constructor for the Item class, and as you can see it is identical to the Item class. Since the apple is a fruit the item category is set to food.
    /// you can have whatever action or behavior you want to happen for your item through creating child scripts of the item class and making adjustments by updating 
    /// the "virtual" keyword from parent class functions in the child script with the "override" keyword instead.
    /// </summary>
    public Item(int id, String name, ItemCategory category, ItemRarity rarity, int quantity)
    {
        this.ID = id;
        this.Name = name;
        this.category = category;
        this.rarity = rarity;
        this.quantity = quantity;
    }
}