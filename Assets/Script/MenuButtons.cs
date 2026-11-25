using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject levelSelectPanel;


    public void Play()
    {
        levelSelectPanel.SetActive(true);
    }

     public void Quit()
    {
        Application.Quit();
        Debug.Log("Quitting the game");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void Settings()
    {
        settingsPanel.SetActive(true);
    }

    public void Back()
    {
        settingsPanel.SetActive(false);
    }

    public void SetVolume(float value)
    {
        SaveSystem.Data.volume = value;
        MusicManager.ApplyVolume();
        SaveSystem.Save();
    }

    public void SetSfxVolume(float value)
    {
        SaveSystem.Data.sfxVolume = value;
        MusicManager.ApplyVolume();
        SaveSystem.Save();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) SaveSystem.Save();
    }

    public void OpenPanel(GameObject panel)
    {
        panel.SetActive(true);
    }
    public void ClosePanel(GameObject panel)
    {
        panel.SetActive(false);
    }

}