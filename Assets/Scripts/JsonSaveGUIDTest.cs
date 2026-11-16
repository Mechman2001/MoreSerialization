using UnityEngine;
using UnityEngine.InputSystem;

public class JsonSaveGUIDTest : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SaveLoad.Save("Example", new GameData());
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            GameData data = SaveLoad.Load("Example");
            data?.LoadData();
        }
    }
}
