using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    public int damage = 100;
    private bool canDealDamage = false;

    public void EnableDamage()  // called from animation event
    {
        Debug.Log("Enabling damage Sword");
        canDealDamage = true;
    }

    public void DisableDamage() // called from animation event
    {
        canDealDamage = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDealDamage) return;

        if (other.CompareTag("Demon"))
        {
            DemonHealth demon = other.GetComponent<DemonHealth>();
            if (demon != null)
            {
                demon.TakeDamage(damage);
                Debug.Log("Sword hit demon!");
            }
        }
    }
}
