using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProfileSettings : MonoBehaviour
{
    public TMP_InputField nameField;
    public TMP_Dropdown colorDropdown;
    public Toggle fullscreenToggle;
    public Toggle musicToggle;
    public Slider volumeSlider;
    public Slider sfxSlider;
    public Toggle effectsToggle;

    void Start()
    {
        SaveData data = SaveSystem.Data;
        nameField.text = data.playerName;
        colorDropdown.value = data.playerColor;
        fullscreenToggle.isOn = data.fullscreen;
        musicToggle.isOn = data.music;
        volumeSlider.value = data.volume;
        if (sfxSlider != null) sfxSlider.value = data.sfxVolume;
        if (effectsToggle != null) effectsToggle.isOn = data.effects;
        MusicManager.ApplyVolume();
    }

    public void SaveName(string value)
    {
        SaveSystem.Data.playerName = value;
        SaveSystem.Save();
    }

    public void SaveColor(int index)
    {
        SaveSystem.Data.playerColor = index;
        SaveSystem.Save();
    }

    public void SetFullscreen(bool isOn)
    {
        Screen.fullScreen = isOn;
        SaveSystem.Data.fullscreen = isOn;
        SaveSystem.Save();
    }

    public void SetMusic(bool isOn)
    {
        SaveSystem.Data.music = isOn;
        MusicManager.ApplyVolume();
        SaveSystem.Save();
    }

    public void SetEffects(bool isOn)
    {
        SaveSystem.Data.effects = isOn;
        EffectManager.ApplySettings();
        SaveSystem.Save();
    }

    public void ResetAll()
    {
        SaveSystem.ResetProgress();
        Start();
    }
}
