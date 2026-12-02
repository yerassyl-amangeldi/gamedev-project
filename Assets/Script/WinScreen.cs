
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    private void Start()
    {
        Transform cam = FindAnyObjectByType<Camera>().transform;
        EffectManager.Play(Effect.Win, cam.position + cam.forward * 6f);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
