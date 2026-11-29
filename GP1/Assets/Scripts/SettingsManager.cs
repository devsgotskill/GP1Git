using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider masterVolumeSlider;

    private void Start()
    {
        float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 100f);
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);

        sensitivitySlider.SetValueWithoutNotify(sensitivity);
        masterVolumeSlider.SetValueWithoutNotify(masterVolume);

        SetMasterVolume(masterVolume);

        int fullscreen = PlayerPrefs.GetInt("Fullscreen", 1);

        Screen.fullScreenMode = fullscreen == 1
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;
    }

    public void SetMouseSensitivity(float value)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", value);
        PlayerPrefs.Save();
    }

    public void SetMasterVolume(float value)
    {
        float decibels = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;

        audioMixer.SetFloat("MasterVolume", decibels);

        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();
    }

    public void SetWindowed()
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;

        PlayerPrefs.SetInt("Fullscreen", 0);
        PlayerPrefs.Save();
    }

    public void SetFullscreen()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;

        PlayerPrefs.SetInt("Fullscreen", 1);
        PlayerPrefs.Save();
    }
}