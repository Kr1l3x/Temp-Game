using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [SerializeField] private string requiredKey = "Gold Key";

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerInventory inventory = collision.gameObject.GetComponent<PlayerInventory>();

            if (inventory.HasKey(requiredKey))
            {
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Locked. You need the " + requiredKey);
            }
        }
    }
}
