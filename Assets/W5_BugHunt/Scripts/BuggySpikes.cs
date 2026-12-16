using UnityEngine;

// STATION 3 - Spikes give a red error
// What should happen: touching the spikes takes 1 hp. At 0 hp the player respawns.
// What happens: a red error in the Console. Double-click it to jump to the line.
public class BuggySpikes : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            MessyPlayer player = other.GetComponent<MessyPlayer>();
            player.health = player.health - 1;
            Debug.Log("Ouch! health = " + player.health);
        }
    }
}
