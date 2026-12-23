using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class JSONFileWriter : MonoBehaviour
{

    public void WriteToJSON(Dictionary<int, Item> inventory, int key)
    {
        foreach (var item in inventory)
        {
            String output = JsonUtility.ToJson(item);

            File.WriteAllText(Application.dataPath + "/text.txt", output);

            Debug.Log($"{inventory[key].ID}, {inventory[key].Name}, {inventory[key].category}, {inventory[key].rarity}, {inventory[key].quantity} \n");
        }
    }
}
