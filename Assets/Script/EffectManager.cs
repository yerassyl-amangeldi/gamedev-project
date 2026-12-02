using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public enum Effect { Hit, Pickup, Death, Land, Win }

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance;

    public ParticleSystem hit;
    public ParticleSystem pickup;
    public ParticleSystem death;
    public ParticleSystem land;
    public ParticleSystem win;
    public Volume volume;

    private bool shaking;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (Instance == this) ApplySettings();
    }

    private void OnDisable()
    {
        if (Time.timeScale == 0.01f) Time.timeScale = 1f;
    }

    public static bool On()
    {
        return Instance != null && SaveSystem.Data.effects;
    }

    public static void ApplySettings()
    {
        if (Instance != null) Instance.volume.enabled = SaveSystem.Data.effects;
    }

    public static void Play(Effect effect, Vector3 position)
    {
        if (!On()) return;

        ParticleSystem prefab = Instance.hit;
        if (effect == Effect.Pickup) prefab = Instance.pickup;
        if (effect == Effect.Death) prefab = Instance.death;
        if (effect == Effect.Land) prefab = Instance.land;
        if (effect == Effect.Win) prefab = Instance.win;

        Instantiate(prefab, position, prefab.transform.rotation);
    }

    public static void Shake(float strength, float time)
    {
        if (!On() || Instance.shaking) return;
        Instance.StartCoroutine(Instance.ShakeRoutine(strength, time));
    }

    private IEnumerator ShakeRoutine(float strength, float time)
    {
        Camera cam = FindAnyObjectByType<Camera>();
        if (cam == null) yield break;

        shaking = true;
        Vector3 start = cam.transform.localPosition;

        for (float t = 0f; t < time && cam != null; t += Time.unscaledDeltaTime)
        {
            cam.transform.localPosition = start + Random.insideUnitSphere * strength;
            yield return null;
        }

        if (cam != null) cam.transform.localPosition = start;
        shaking = false;
    }

    public static void HitStop(float time)
    {
        if (!On() || Time.timeScale != 1f) return;
        Instance.StartCoroutine(Instance.HitStopRoutine(time));
    }

    private IEnumerator HitStopRoutine(float time)
    {
        Time.timeScale = 0.01f;
        yield return new WaitForSecondsRealtime(time);
        if (Time.timeScale == 0.01f) Time.timeScale = 1f;
    }

    public static void Flash(Renderer rend)
    {
        if (!On() || rend == null) return;
        Instance.StartCoroutine(Instance.FlashRoutine(rend));
    }

    private IEnumerator FlashRoutine(Renderer rend)
    {
        Material material = rend.material;

        for (float t = 1f; t > 0f; t -= Time.unscaledDeltaTime / 0.15f)
        {
            if (rend == null) yield break;
            material.SetFloat("_FlashAmount", t);
            yield return null;
        }

        if (rend != null) material.SetFloat("_FlashAmount", 0f);
    }
}
