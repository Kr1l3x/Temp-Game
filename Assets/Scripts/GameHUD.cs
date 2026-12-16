using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private TMP_Text hudText;

    void Update()
    {
        if (GameManager.Instance == null || playerInventory == null || hudText == null) return;

        string keysDisplay = "None";
        if (playerInventory.GetKeys().Count > 0)
        {
            keysDisplay = " ";
            foreach (string key in playerInventory.GetKeys())
            {
                keysDisplay += key + " ";
            }
        }

        hudText.text = "HP: " + GameManager.Instance.Lives +
            " | Coins: " + GameManager.Instance.Coins +
            " | Keys: " + keysDisplay;
    }
}
