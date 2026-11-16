using UnityEngine;
using System.Collections.Generic;
using System.IO;

public static class SaveLoad
{
    
    public static void Save(string fileName, GameData data)
    {
        if (!Directory.Exists(Directory.GetCurrentDirectory() + "\\GameData\\"))
        {
            Directory.CreateDirectory(Directory.GetCurrentDirectory() + "\\GameData\\");
        }

        string path = Directory.GetCurrentDirectory() + "\\GameData\\" + fileName + ".json";

        File.WriteAllText(path, JsonUtility.ToJson(data, true));

        Debug.Log(path);
    }

    public static GameData Load(string fileName)
    {
        string path = Directory.GetCurrentDirectory() + "\\GameData\\" + fileName + ".json";

        if (File.Exists(path))
        {
            GameData data = JsonUtility.FromJson<GameData>(File.ReadAllText(path));

            return data;
        }

        return null;
    }


}
