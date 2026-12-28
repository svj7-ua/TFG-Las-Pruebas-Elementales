using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Screen settings in the settings menu: fullscreen toggle, display and resolution dropdowns.
// The UI events in Settings.prefab call ToggleFullScreen, SetDisplay and SetResolution.
public class FullScreenToggle : MonoBehaviour
{
    [SerializeField]
    private Toggle toggle;

    [SerializeField]
    private TMP_Dropdown resolutionDropdown;

    [SerializeField]
    private TMP_Dropdown displayDropdown;

    private List<Vector2Int> resolutions = new List<Vector2Int>();   // same order as resolutionDropdown

    // Refresh every time the menu opens: monitors can be plugged in or out while the game runs.
    void OnEnable()
    {
        toggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
        RefreshDisplays();
        RefreshResolutions();
        GameSettings.DisplayChanged += RefreshResolutions;
    }

    void OnDisable()
    {
        GameSettings.DisplayChanged -= RefreshResolutions;
    }

    public void ToggleFullScreen(bool isOn)
    {
        GameSettings.Fullscreen = isOn;
    }

    public void SetDisplay(int displayIndex)
    {
        // The resolution list is refreshed by DisplayChanged once the window has moved
        GameSettings.Display = displayIndex;
    }

    public void SetResolution(int index)
    {
        if (index < 0 || index >= resolutions.Count)
            return;

        GameSettings.Resolution = resolutions[index];
    }

    private void RefreshDisplays()
    {
        List<DisplayInfo> displays = GameSettings.Displays();
        List<string> options = new List<string>();
        for (int i = 0; i < displays.Count; i++)
        {
            string name = string.IsNullOrEmpty(displays[i].name) ? "Display" : displays[i].name;
            options.Add((i + 1) + ": " + name);
        }

        if (options.Count == 0)
            options.Add("1: Display");   // Editor can report none

        displayDropdown.ClearOptions();
        displayDropdown.AddOptions(options);
        displayDropdown.SetValueWithoutNotify(Mathf.Clamp(GameSettings.Display, 0, options.Count - 1));
        displayDropdown.RefreshShownValue();
        displayDropdown.interactable = options.Count > 1;
    }

    private void RefreshResolutions()
    {
        resolutions = GameSettings.AvailableResolutions();
        Vector2Int current = GameSettings.Resolution;

        List<string> options = new List<string>();
        int selected = resolutions.Count - 1;   // largest, if the saved one isn't listed
        for (int i = 0; i < resolutions.Count; i++)
        {
            options.Add(resolutions[i].x + " x " + resolutions[i].y);
            if (resolutions[i] == current)
                selected = i;
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(selected);
        resolutionDropdown.RefreshShownValue();
    }
}
