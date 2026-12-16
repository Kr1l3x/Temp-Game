using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private AudioClip loseSound;

    private float invulnTimer = 0f;
    private AudioSource sfxSource;

    void Start()
    {
        sfxSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(int amount)
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver || invulnTimer > 0f) return;
        if (GetComponent<PlayerRespawn>()?.IsShielded == true) return;
        invulnTimer = 1f;

        GameManager.Instance.DamagePlayer(amount);
        Debug.Log("Ouch! Health is now " + GameManager.Instance.Lives);

        if (GameManager.Instance.IsGameOver && sfxSource != null && loseSound != null)
        {
            sfxSource.PlayOneShot(loseSound);
        }
    }

    public bool IsDead()
    {
        return GameManager.Instance != null && GameManager.Instance.Lives <= 0;
    }

    public int GetHealth()
    {
        return GameManager.Instance != null ? GameManager.Instance.Lives : 0;
    }

    public void Heal(int amount)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            GameManager.Instance.HealPlayer(amount);
        }
    }

    void Update()
    {
        if (invulnTimer > 0f) invulnTimer -= Time.deltaTime;
    }
}
