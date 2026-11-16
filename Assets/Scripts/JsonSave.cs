using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

public class JsonSave : MonoBehaviour
{
    [SerializeField] private JSONData _jsonData;

    private string path;

    private void Awake()
    {
        path = Application.persistentDataPath + "JSONEXAMPLE.json";
    }

    void Update()
    {
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SaveData();
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadData();
        }
    }

    private void SaveData()
    {
        //string json = JsonUtility.ToJson( _jsonData);
        //StreamWriter sw = new StreamWriter(path);
        //sw.Write(json);
        //sw.Close();

        File.WriteAllText(path, JsonUtility.ToJson(_jsonData, true));
    }

    private void LoadData()
    {
        //string json = string.Empty;
        //StreamReader sr = new StreamReader(path);
        //json = sr.ReadToEnd();
        //_jsonData = JsonUtility.FromJson<JSONData>(json);
        //sr.Close();

        _jsonData = JsonUtility.FromJson<JSONData>(File.ReadAllText(path));
        
    }
}

[System.Serializable]
public class JSONData
{
    public string name;
    public string GUID;
    public VectorToken position;
    public VectorToken rotation;
}
