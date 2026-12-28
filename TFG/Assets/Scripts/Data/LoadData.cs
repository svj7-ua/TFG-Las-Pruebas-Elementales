using UnityEngine;

public class LoadData : MonoBehaviour
{
    void Awake()
    {
        SaveSystem.Load();

        //GameData.gems = 9000;               // COMENT AFTER TESTING
        GameSettings.Apply();               // volume, display, resolution and fullscreen
    }
}
