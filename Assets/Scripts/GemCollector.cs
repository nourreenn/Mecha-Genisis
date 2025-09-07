using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

using UnityEngine.UI;  // For showing timer on UI
using UnityEngine.SceneManagement; // If you want to reload/quit game
public class GemCollector : MonoBehaviour
{
    public PlayerHealthBar playerHealth;
    public static int coinCount;
    public Text coinText;
    public AudioSource collectSound;

    private void Start()
    {
        UpdateCoinUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gem"))
        {
            coinCount++;
            if (collectSound != null)
                collectSound.Play();

            Destroy(other.gameObject);
            UpdateCoinUI();
        }else if (other.CompareTag("HealthGem"))
        {
            playerHealth.Heal(20);
            if (collectSound != null)
                collectSound.Play();

            Destroy(other.gameObject);
            UpdateCoinUI();
        }
    }
 
    void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = string.Format("{0}", coinCount*5);
    }
}

