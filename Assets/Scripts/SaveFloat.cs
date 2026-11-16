using UnityEngine;
using UnityEngine.InputSystem;

public class SaveFloat : MonoBehaviour
{


    public void SaveNumber(string name, int number)
    {
        PlayerPrefs.SetInt(name, number);
        PlayerPrefs.Save();
    }

    public int GetSavedInt(string name)
    {
        return PlayerPrefs.GetInt(name);
    }

    private void Update()
    {
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SaveNumber("myNumber", 3);
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Debug.Log(GetSavedInt("myNumber"));
        }
    }

}
