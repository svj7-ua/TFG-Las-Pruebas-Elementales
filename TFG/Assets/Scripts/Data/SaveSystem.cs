using UnityEngine;
using System.IO;



public static class SaveSystem
{
    
    private static bool isLoaded = false;
    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    private static string BackupPath => SavePath + ".bak";
    private static string TempPath => SavePath + ".tmp";

    public static void Save()
    {
        if (!isLoaded)
        {
            Debug.LogWarning("Save skipped: start the game from MainMenu");
            return;
        }

        try
        {
            string json = JsonUtility.ToJson(SaveFile.FromGameData(), true);   // true = easy to read

            // Write to a temp file first so a crash mid-write never leaves a half-written save.json.
            // The previous save.json becomes the backup.
            File.WriteAllText(TempPath, json);
            if (File.Exists(SavePath))
                File.Replace(TempPath, SavePath, BackupPath, true);
            else
                File.Move(TempPath, SavePath);
        }
        catch (System.Exception e)
        {
            // Callers (end of run, shop, selector) must keep working even if the disk write fails.
            Debug.LogError("Save failed: " + e);
        }
    }

    // Load order: save.json, then the backup, then the legacy save, then a new game.
    // If save.json is missing but save.json.tmp exists, the last save got stuck mid-swap:
    // the .tmp is newer than the backup, so it is tried first.
    public static void Load()
    {
        try
        {
            SaveFile save = TryRead(SavePath)
                         ?? (File.Exists(SavePath) ? null : TryRead(TempPath))
                         ?? TryRead(BackupPath)
                         ?? LegacySaveImporter.TryImport()
                         ?? new SaveFile();

            save.ApplyToGameData();
            isLoaded = true;
        } catch (System.Exception e)
        {
            Debug.LogError("Load failed, saving is disabled: " + e);
        }
    }

    // Returns the save in this file, or null if it doesn't exist or can't be understood.
    // A file that can't be understood is renamed aside, never deleted.
    private static SaveFile TryRead(string path)
    {
        if (!File.Exists(path))
            return null;

        // Read outside the try: a locked file (antivirus, OneDrive) is not corrupt.
        // The IO error makes Load() fail and disable saving, leaving every file untouched.
        string text = File.ReadAllText(path);

        SaveFile save = null;
        try
        {
            save = JsonUtility.FromJson<SaveFile>(text);   // empty file gives null
        }
        catch (System.ArgumentException e)                 // what JsonUtility throws on invalid JSON
        {
            Debug.LogWarning("Could not parse " + path + ": " + e.Message);
        }

        if (save == null || save.version < 1)              // version < 1: valid JSON but not a save
        {
            MoveAsideCorrupt(path);
            return null;
        }

        return save;
    }

    // Renames the file to save.json.corrupt-<date>. If this fails it throws, so Load() disables
    // saving instead of overwriting the file later.
    private static void MoveAsideCorrupt(string path)
    {
        string target = SavePath + ".corrupt-" + System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
        string unique = target;
        for (int i = 1; File.Exists(unique); i++)
            unique = target + "-" + i;

        File.Move(path, unique);
        Debug.LogWarning("Unreadable save moved to " + unique);
    }
//     LEGACY SAVE SYSTEM
/*     private static void SavePlayerData(PlayerGameData data)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/playerdata.toe";

        using (FileStream stream = new FileStream(path, FileMode.Create))
        {
            formatter.Serialize(stream, data);
        }
    } */

    [RuntimeInitializeOnLoadMethod]
    private static void SaveWhenTheGameCloses()
    {
        Application.quitting -= Save;
        Application.quitting += Save;
    }

}