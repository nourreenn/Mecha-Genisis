using UnityEngine;

public class DemonFight : MonoBehaviour
{
    public Demon demon; // reference to Demon script
    public PlayerHealthBar playerHealth;

    public float damage = 10f; // damage per hit
    public float damageCooldown = 1f; // seconds between hits
    private float nextDamageTime = 0f; // when we can damage again

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TryDealDamage();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TryDealDamage();
        }
    }

    private void TryDealDamage()
    {
        if (Time.time >= nextDamageTime)
        {
            if (playerHealth != null)
            {
                playerHealth.TakeDamage((int)damage);
                Debug.Log("Demon dealt damage: -" + damage);
                nextDamageTime = Time.time + damageCooldown; // set cooldown
            }
        }
    }
}
