using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public string playerName = "Bit";
    public int coins = 0;
    public float moveSpeed = 5.5f;
    public bool hasKey = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     Debug.Log("Hello, I am" + playerName);
     Debug.Log ("Coins:" + coins + "Speed: " + moveSpeed);
     Debug.Log ("Has key? " + hasKey);   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
