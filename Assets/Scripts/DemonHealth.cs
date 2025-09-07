using UnityEngine;
using UnityEngine.UI;

public class DemonHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public Slider healthSlider;
    public Text coinText;

    private void Start()
    {
        currentHealth = maxHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth = 0;

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        Die();

    }

    void Die()
    {
        Debug.Log("alooooooooooooooooooo" + GemCollector.coinCount++);
        UpdateCoinUI();
        Destroy(gameObject);
    }
    void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = string.Format("{0}", GemCollector.coinCount * 5);
    }
}
