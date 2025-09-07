using UnityEngine;

public class Fighter : MonoBehaviour
{
    private Animator anim;
    private bool useHit1 = true;   // toggle between hit1 and hit2
    public SwordDamage sword;      // assign in Inspector
    private bool canAttack = true; // prevents spamming during attack

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Check if attack animation finished
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        if (!canAttack && stateInfo.normalizedTime >= 0.5f && !anim.IsInTransition(0))
        {
            canAttack = true; // ready for the next attack
        }

        // Player input
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            PlayNextAttack();
        }
    }

    void PlayNextAttack()
    {
        if (useHit1)
        {
            anim.SetTrigger("hit1");
        }
        else
        {
            anim.SetTrigger("hit2");
        }

        useHit1 = !useHit1;   // toggle for next time
        canAttack = false;    // lock input until animation ends
    }

    // Called by animation events
    public void EnableDamage()
    {
        if (sword != null) sword.EnableDamage();
    }

    public void DisableDamage()
    {
        if (sword != null) sword.DisableDamage();
    }
}
