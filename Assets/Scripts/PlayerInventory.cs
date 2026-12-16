using System.Collections.Generic; // Required for List<T>
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private int coins = 0;
    private List<string> keys = new List<string>();

    public void AddCoin(int amount)
    {
        coins += amount;
        Debug.Log("Coins: " + coins);
    }

    public int GetCoins()
    {
        return coins;
    }

    // Adds a key's name to the inventory list
    public void AddKey(string keyName)
    {
        keys.Add(keyName);
        Debug.Log("Picked up: " + keyName);
    }

    // Checks if Bit has a specific key (case-sensitive)
    public bool HasKey(string keyName)
    {
        return keys.Contains(keyName);
    }

    // Returns the full list of keys for GameHUD
    public List<string> GetKeys()
    {
        return keys;
    }
}
