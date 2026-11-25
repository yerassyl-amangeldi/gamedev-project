using System;
using UnityEngine;

public enum Sound { Jump, Shoot, Hit, EnemyHit, Heal, Pickup, WindUp, BossWindUp, EnemyShot, Death, Explosion, Click, Win, Lose }

[Serializable]
public class SoundItem
{
    public Sound sound;
    public AudioClip[] clips;
    public float volume = 1f;
}

[CreateAssetMenu(menuName = "Game/Sound Bank")]
public class SoundBank : ScriptableObject
{
    public float minPitch;
    public float maxPitch;
    public SoundItem[] items;
}
