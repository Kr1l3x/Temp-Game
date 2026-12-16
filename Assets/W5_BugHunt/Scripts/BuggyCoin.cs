using UnityEngine;

// STATION 2 - Coins can't be collected
// What should happen: walk into a coin -> the player gets +1 coin and the coin disappears.
// What happens: you walk right over it. Nothing. No error.
public class BuggyCoin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            MessyPlayer player = other.GetComponent<MessyPlayer>();
            player.coins = player.coins + 1;
            Debug.Log("Coins: " + player.coins);
            Destroy(gameObject);
        }
    }
}
