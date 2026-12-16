using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private GameObject doorToOpen;
    private int objectsOnPlate = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        objectsOnPlate++;
        if (doorToOpen != null) doorToOpen.SetActive(false);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        objectsOnPlate--;
        if (objectsOnPlate <= 0 && doorToOpen != null)
        {
            objectsOnPlate = 0;
            doorToOpen.SetActive(true);
        }
    }
}
