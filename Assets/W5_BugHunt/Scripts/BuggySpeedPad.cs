using UnityEngine;

// STATION 6 - The speed pad does nothing
// What should happen: step on the pad -> the player moves 2x faster from now on.
// What happens: nothing. No error.
public class BuggySpeedPad : MonoBehaviour
{
    public float boost = 2f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (CompareTag("Player"))
        {
            other.GetComponent<MessyPlayer>().boost = boost;
            Debug.Log("Speed boost!");
        }
    }
}
