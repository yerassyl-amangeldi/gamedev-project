using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public SoundBank bank;
    public AudioMixerGroup sfxGroup;

    private AudioSource[] sources = new AudioSource[8];
    private int next;

    private void Awake()
    {
        if (Instance != null && Instance != this) return;
        Instance = this;

        for (int i = 0; i < sources.Length; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
            sources[i].outputAudioMixerGroup = sfxGroup;
        }
    }

    private void Start()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded += OnSceneLoaded;
        AddClicks();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AddClicks();
    }

    private void AddClicks()
    {
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include))
        {
            button.onClick.RemoveListener(PlayClick);
            button.onClick.AddListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        Play(Sound.Click);
    }

    public static void Play(Sound sound)
    {
        if (Instance != null) Instance.PlaySound(sound);
    }

    private void PlaySound(Sound sound)
    {
        foreach (SoundItem item in bank.items)
        {
            if (item.sound != sound || item.clips.Length == 0) continue;

            AudioSource source = sources[next];
            next = (next + 1) % sources.Length;

            source.pitch = Random.Range(bank.minPitch, bank.maxPitch);
            source.PlayOneShot(item.clips[Random.Range(0, item.clips.Length)], item.volume);
            return;
        }
    }
}
