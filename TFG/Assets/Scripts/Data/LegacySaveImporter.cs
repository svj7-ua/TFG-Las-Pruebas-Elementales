using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

// Reads the old binary save (playerdata.toe) and converts it to the new SaveFile format.
// The old file is only ever opened for reading: it is never written to or deleted.
public static class LegacySaveImporter
{
    private static string LegacyPath => Path.Combine(Application.persistentDataPath, "playerdata.toe");

    // Returns the converted save, or null if there is no old save or it can't be read.
    public static SaveFile TryImport()
    {
        if (!File.Exists(LegacyPath))
            return null;

        PlayerGameData data;
        try
        {
            using (FileStream stream = new FileStream(LegacyPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                data = new BinaryFormatter().Deserialize(stream) as PlayerGameData;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Legacy save could not be read, starting fresh: " + e.Message);
            return null;
        }

        if (data == null)
            return null;

        SaveFile save = new SaveFile();
        save.version = SaveFile.CurrentVersion;
        save.gems = data.gems;

        // Old saves stored unlocks by position: index i is enum value i + 1 (0 is None)
        if (data.unlockedRunes != null)
        {
            for (int i = 0; i < data.unlockedRunes.Length; i++)
            {
                if (data.unlockedRunes[i])
                    save.unlockedRunes.Add(((EnumRunes)(i + 1)).ToString());
            }
        }

        if (data.unlockedSpellCards != null)
        {
            for (int i = 0; i < data.unlockedSpellCards.Length; i++)
            {
                if (data.unlockedSpellCards[i])
                    save.unlockedSpellCards.Add(((EnumSpellCards)(i + 1)).ToString());
            }
        }

        save.equippedRune = ((EnumRunes)data.equipedRune).ToString();
        save.equippedSpellCard = ((EnumSpellCards)data.equipedSpellCard).ToString();
        save.equippedSpellCardType = ((EnumSpellCardTypes)data.equipedSpellCardType).ToString();

        Debug.Log("Imported legacy save from " + LegacyPath);
        return save;
    }
}
