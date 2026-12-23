using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class JSONFileWriter : MonoBehaviour
{

    public void WriteToJSON(Item var)
    {
        String output = JsonUtility.ToJson(var);

        File.WriteAllText(Application.dataPath + "/text.txt", output);
    }
}
