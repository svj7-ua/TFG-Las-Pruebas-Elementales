using System.Collections.Generic;
using UnityEngine;

// Player settings, stored in PlayerPrefs (separate from the progress save in SaveSystem).
// Setting a property applies it immediately and stores it; call Save() to flush PlayerPrefs to disk.
public static class GameSettings
{
    private const string VolumeKey = "settings.volume";
    private const string FullscreenKey = "settings.fullscreen";
    private const string ResolutionWidthKey = "settings.resolutionWidth";
    private const string ResolutionHeightKey = "settings.resolutionHeight";
    private const string DisplayKey = "settings.display";

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 1f);
        set
        {
            float v = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, v);
            AudioListener.volume = v;
        }
    }

    public static bool Fullscreen
    {
        get => PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            ApplyResolution();
        }
    }

    // The chosen resolution, or the current monitor's native resolution if none was chosen yet.
    public static Vector2Int Resolution
    {
        get
        {
            int w = PlayerPrefs.GetInt(ResolutionWidthKey, 0);
            int h = PlayerPrefs.GetInt(ResolutionHeightKey, 0);
            if (w <= 0 || h <= 0)
                return NativeResolution();
            return new Vector2Int(w, h);
        }
        set
        {
            PlayerPrefs.SetInt(ResolutionWidthKey, value.x);
            PlayerPrefs.SetInt(ResolutionHeightKey, value.y);
            ApplyResolution();
        }
    }

    // Index into Displays(). Moving the window only works in a built game, not in the Editor.
    public static int Display
    {
        get
        {
            int index = PlayerPrefs.GetInt(DisplayKey, -1);
            List<DisplayInfo> displays = Displays();
            if (index < 0 || index >= displays.Count)
                return CurrentDisplayIndex(displays);   // unset, or a monitor was unplugged
            return index;
        }
        set
        {
            PlayerPrefs.SetInt(DisplayKey, value);
            MoveToDisplay(value);
        }
    }

    // Applies every setting. Called once at startup by LoadData.
    public static void Apply()
    {
        AudioListener.volume = Volume;

        // Moving the window applies the resolution when it finishes; otherwise apply it now.
        if (!MoveToDisplay(Display))
            ApplyResolution();
    }

    public static void Save() => PlayerPrefs.Save();

    // Raised when the window has finished moving to another monitor (its resolutions are now listed).
    public static event System.Action DisplayChanged;

    // Monitors connected right now, in the order shown in the display dropdown.
    public static List<DisplayInfo> Displays()
    {
        List<DisplayInfo> displays = new List<DisplayInfo>();
        Screen.GetDisplayLayout(displays);
        return displays;
    }

    // Resolutions the current monitor supports, without duplicates (Unity lists one per refresh rate).
    public static List<Vector2Int> AvailableResolutions()
    {
        List<Vector2Int> list = new List<Vector2Int>();
        foreach (Resolution r in Screen.resolutions)
        {
            Vector2Int size = new Vector2Int(r.width, r.height);
            if (!list.Contains(size))
                list.Add(size);
        }

        if (list.Count == 0)
            list.Add(NativeResolution());   // Editor or unusual drivers can report none
        return list;
    }

    private static void ApplyResolution()
    {
        Vector2Int res = Resolution;
        Vector2Int native = NativeResolution();

        // A resolution from another monitor may not fit this one
        if (res.x > native.x || res.y > native.y)
            res = native;

        FullScreenMode mode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(res.x, res.y, mode);
    }

    // Returns true if a move was started (it applies the resolution when done).
    private static bool MoveToDisplay(int index)
    {
        List<DisplayInfo> displays = Displays();
        if (index < 0 || index >= displays.Count || index == CurrentDisplayIndex(displays))
            return false;

        DisplayInfo target = displays[index];

        // Centre the window on the target monitor (the position is ignored in fullscreen)
        Vector2Int size = Resolution;
        Vector2Int position = new Vector2Int(
            Mathf.Max(0, (target.width - size.x) / 2),
            Mathf.Max(0, (target.height - size.y) / 2));

        AsyncOperation move = Screen.MoveMainWindowTo(target, position);
        move.completed += _ =>
        {
            ApplyResolution();
            DisplayChanged?.Invoke();
        };
        return true;
    }

    private static int CurrentDisplayIndex(List<DisplayInfo> displays)
    {
        DisplayInfo current = Screen.mainWindowDisplayInfo;
        for (int i = 0; i < displays.Count; i++)
        {
            if (displays[i].Equals(current))
                return i;
        }
        return 0;
    }

    private static Vector2Int NativeResolution()
    {
        DisplayInfo current = Screen.mainWindowDisplayInfo;
        if (current.width > 0 && current.height > 0)
            return new Vector2Int(current.width, current.height);
        return new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
    }
}
