using UnityEngine;

public class MusicTension : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float totalTime = 60f;
    private float timeLeft;

    void Start()
    {
        timeLeft = totalTime;
    }

    void Update()
    {
        if (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;

            // Speed up music pitch & tempo slightly in the final 15 seconds
            if (timeLeft <= 15f && musicSource != null)
            {
                musicSource.pitch = 1.15f;
            }
        }
    }
}
