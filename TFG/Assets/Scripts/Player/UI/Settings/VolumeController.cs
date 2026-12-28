using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [SerializeField]
    private Slider slider;

    // Refresh every time the menu opens, in case the volume was changed from another menu.
    void OnEnable()
    {
        slider.SetValueWithoutNotify(GameSettings.Volume);
    }

    public void ChangeSlider(float value)
    {
        GameSettings.Volume = value;   // also sets AudioListener.volume
    }
}
