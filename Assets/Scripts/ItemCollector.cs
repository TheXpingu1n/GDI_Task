using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ItemCollector : MonoBehaviour
{
    int coinsCounter = 0;
    [SerializeField] TMP_Text coinsText;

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