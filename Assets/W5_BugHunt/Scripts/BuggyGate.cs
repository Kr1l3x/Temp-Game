using UnityEngine;

// STATION 5 - The gate stays shut
// What should happen: "3 coins opens the gate".
// What happens: you have all 3 coins and the gate is still shut.
public class BuggyGate : MonoBehaviour
{
    public MessyPlayer player;
    public int coinsNeeded = 3;

    void Update()
    {
        int c = player.coins;
        if (c >= coinsNeeded)
        {
            Debug.Log("Gate open!");
            Destroy(gameObject);
        }
    }
}
