using System;
using System.Collections.Generic;

[System.Serializable]
public class SaveFile
{
    public const int CurrentVersion = 1;

    // 0 means "not a real save" (e.g. "{}" or JSON of another shape); SaveSystem treats it as unreadable.
    public int version = 0;
    public int gems;
    public List<string> unlockedSpellCards = new();
    public List<string> unlockedRunes = new();      // "FireOrb_Rune"
    public string equippedSpellCard = "None";
    public string equippedSpellCardType = "None";
    public string equippedRune = "None";

    public static SaveFile FromGameData()
    {
        SaveFile save = new SaveFile();
        save.version = CurrentVersion;
        save.gems = GameData.gems;

        for (int i = 0; i < GameData.unlockedRunes.Length; i++)
        {
            if (GameData.unlockedRunes[i])
                save.unlockedRunes.Add(((EnumRunes)(i + 1)).ToString());
        }

        for (int i = 0; i < GameData.unlockedSpellCards.Length; i++)
        {
            if (GameData.unlockedSpellCards[i])
                save.unlockedSpellCards.Add(((EnumSpellCards)(i + 1)).ToString());
        }

        save.equippedRune = GameData.equipedRune.ToString();
        save.equippedSpellCard = GameData.equipedSpellCard.ToString();
        save.equippedSpellCardType = GameData.equipedSpellCardType.ToString();

        return save;
    }

    public void ApplyToGameData()
    {
        unlockedRunes ??= new();          // in case the JSON left them null
        unlockedSpellCards ??= new();

        GameData.gems = gems;

        Array.Clear(GameData.unlockedRunes, 0, GameData.unlockedRunes.Length);
        foreach (string name in unlockedRunes)
        {
            EnumRunes rune = Parse(name, EnumRunes.None);
            if (rune != EnumRunes.None)
                GameData.unlockedRunes[(int)rune - 1] = true;
        }

        Array.Clear(GameData.unlockedSpellCards, 0, GameData.unlockedSpellCards.Length);
        foreach (string name in unlockedSpellCards)
        {
            EnumSpellCards spellcard = Parse(name, EnumSpellCards.None);
            if (spellcard != EnumSpellCards.None)
                GameData.unlockedSpellCards[(int)spellcard - 1] = true;
        }

        GameData.equipedRune = Parse(equippedRune, EnumRunes.None);
        GameData.equipedSpellCard = Parse(equippedSpellCard, EnumSpellCards.None);
        GameData.equipedSpellCardType = Parse(equippedSpellCardType, EnumSpellCardTypes.None);
    }

    private static T Parse<T>(string name, T fallback) where T : struct, Enum
    {
        if (Enum.TryParse(name, out T value) && Enum.IsDefined(typeof(T), value))
            return value;

        return fallback;
    }
}