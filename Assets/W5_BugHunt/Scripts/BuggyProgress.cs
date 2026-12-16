using UnityEngine;

// STATION 4 - Progress is broken
// What should happen: the Console shows 0%, 33%, 66%, 100% as you collect the 3 coins.
// What happens: 0%, 0%, 0% ... then suddenly 100%. The maths is broken.
// (Fix station 2 first - you need to be able to collect coins!)
public class BuggyProgress : MonoBehaviour
{
    public MessyPlayer player;
    public int total = 3;
    private int lastCoins = -1;

    void Update()
    {
        int c = player.coins;
        if (c != lastCoins)
        {
            lastCoins = c;
            int percent = c * 100 / total;
            Debug.Log("Progress: " + percent + "%");
        }
    }
}
