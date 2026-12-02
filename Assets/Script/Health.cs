using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Health : MonoBehaviour
{
    public int hp;
    public TextMeshProUGUI hpText;
    public Transform heartsRoot;     

    int maxHp;
    bool invincible;
    Renderer rend;

    void Start()
    {
        PlayerStats stats = GetComponent<Movement>().stats;
        hp = stats.startHp;
        maxHp = stats.maxHp;
        rend = GetComponentInChildren<Renderer>();
        UpdateUI();
    }

    public void TakeDamage(int dmg)
    {
        if (invincible) return;          

        hp -= dmg;
        Debug.Log("HP: " + hp);
        UpdateUI();
        SoundManager.Play(Sound.Hit);
        EffectManager.Play(Effect.Hit, transform.position);
        EffectManager.Shake(0.2f, 0.25f);
        EffectManager.HitStop(0.05f);

        if (hp <= 0)
        {
            GameOver();
            return;
        }
        StartCoroutine(Invincibility());
    }

    public void Heal(int amount)
    {
        hp = Mathf.Min(hp + amount, maxHp);
        Debug.Log("HP: " + hp);
        UpdateUI();
        SoundManager.Play(Sound.Heal);
        EffectManager.Play(Effect.Pickup, transform.position);
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        for (int i = 0; i < 10; i++)
        {
            rend.enabled = !rend.enabled;              
            yield return new WaitForSeconds(0.2f);    
        }
        rend.enabled = true;
        invincible = false;
    }

    void GameOver()
    {
        SoundManager.Play(Sound.Lose);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

   void UpdateUI()
    {
    if (hpText != null) hpText.text = "HP: " + hp;
    if (heartsRoot == null) return;
    for (int i = 0; i < heartsRoot.childCount; i++)
    {
        heartsRoot.GetChild(i).gameObject.SetActive(i < hp);
    }
    }
}
