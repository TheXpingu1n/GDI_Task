using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ItemCollector : MonoBehaviour
{
    int coinsCounter = 0;
    [SerializeField] TMP_Text coinsText;
    // OnTriggerEnter is called when the Collider other enters the trigger
    // If the other object has the tag "Coin", it will be destroyed, and the coin counter will be incremented
    // The coinsText will be updated to show the new coin count,
    // and the GameUIManager will be notified to add a coin
    // This script should be attached to the player GameObject,
    // and the coinsText should be assigned in the inspector
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            coinsCounter++;

            if (coinsText != null)
                coinsText.text = "Coins: " + coinsCounter;

            if (GameUIManager.instance != null)
                GameUIManager.instance.AddCoin();
        }
    }
}