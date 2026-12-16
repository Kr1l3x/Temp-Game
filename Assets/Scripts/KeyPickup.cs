using UnityEngine;

public class KeyPickup : MonoBehaviour
{

    [SerializeField] private string keyName = "Gold Key";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            other.GetComponent<PlayerInventory>().AddKey(keyName);
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
