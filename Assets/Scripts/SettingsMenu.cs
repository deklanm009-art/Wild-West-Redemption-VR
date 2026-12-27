using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    public float volume = 1f;
    public float mouseSensitivity = 1f;

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        AudioListener.volume = volume;
    }

    public void SetSensitivity(float newSensitivity)
    {
        mouseSensitivity = Mathf.Clamp(newSensitivity, 0.1f, 5f);
    }
}
