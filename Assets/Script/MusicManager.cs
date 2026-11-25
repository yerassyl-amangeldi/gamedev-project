using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public AudioMixer mixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerSnapshot normalSnapshot;
    public AudioMixerSnapshot pausedSnapshot;
    public AudioClip menuMusic;
    public AudioClip levelMusic;
    public float fadeTime = 1f;

    private AudioSource current;
    private AudioSource other;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        mixer.updateMode = AudioMixerUpdateMode.UnscaledTime;
        current = AddSource();
        other = AddSource();
    }

    private void Start()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyVolume();
        PlayForScene(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private AudioSource AddSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.volume = 0f;
        source.outputAudioMixerGroup = musicGroup;
        return source;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetPaused(false);
        PlayForScene(scene);
    }

    private void PlayForScene(Scene scene)
    {
        AudioClip clip = scene.name.StartsWith("Level") ? levelMusic : menuMusic;
        if (current.clip == clip) return;

        AudioSource old = current;
        current = other;
        other = old;

        if (current.clip != clip)
        {
            current.clip = clip;
            current.Play();
        }

        StopAllCoroutines();
        StartCoroutine(Crossfade());
    }

    private IEnumerator Crossfade()
    {
        float startCurrent = current.volume;
        float startOther = other.volume;

        for (float t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime)
        {
            current.volume = Mathf.Lerp(startCurrent, 1f, t);
            other.volume = Mathf.Lerp(startOther, 0f, t);
            yield return null;
        }

        current.volume = 1f;
        other.Stop();
        other.volume = 0f;
        other.clip = null;
    }

    public static void SetPaused(bool paused)
    {
        if (Instance == null) return;
        if (paused) Instance.pausedSnapshot.TransitionTo(0.3f);
        else Instance.normalSnapshot.TransitionTo(0.3f);
    }

    public static void ApplyVolume()
    {
        if (Instance == null) return;
        float music = SaveSystem.Data.music ? SaveSystem.Data.volume : 0f;
        Instance.mixer.SetFloat("MusicVolume", ToDecibels(music));
        Instance.mixer.SetFloat("SFXVolume", ToDecibels(SaveSystem.Data.sfxVolume));
    }

    private static float ToDecibels(float value)
    {
        return Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
    }
}
