using UnityEngine;

public class ExitGoal : MonoBehaviour
{
    [SerializeField] private int requiredCoins = 10;
    [SerializeField] private AudioClip winSound;

    private AudioSource sfxSource;

    void Start()
    {
        sfxSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null && !GameManager.Instance.IsGameOver)
        {
            if (GameManager.Instance.Coins >= requiredCoins)
            {
                GameManager.Instance.TryWin();

                if (sfxSource != null && winSound != null)
                {
                    sfxSource.PlayOneShot(winSound);
                }
            }
            else
            {
                Debug.Log("Need " + requiredCoins + " coins!");
            }
        }
    }
}
