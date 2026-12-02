using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Bullet>() != null)
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        Debug.Log(name + " HP: " + hp);

        if (hp <= 0)
        {
            SoundManager.Play(Sound.Death);
            EffectManager.Play(Effect.Death, transform.position);
            EffectManager.Shake(0.15f, 0.2f);
            EffectManager.HitStop(0.05f);
            Destroy(gameObject);
        }
        else
        {
            SoundManager.Play(Sound.EnemyHit);
            EffectManager.Flash(GetComponent<Renderer>());
        }
    }
}
