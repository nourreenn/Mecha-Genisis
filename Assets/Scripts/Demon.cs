using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Demon : MonoBehaviour
{
    private Animator anim;
    public GameObject Player;   // Drag your player GameObject here in the Inspector
    private float attackCooldown = 5f; // time between attacks
    private float nextAttackTime = 0f;
    private bool usePunch1 = true; // to alternate between Punch1 and Punch2
    public AudioSource demonSound;
    void Start()
    {
        anim = GetComponent<Animator>();

        if (demonSound != null)
            demonSound.Play();
    }

    void Update()
    {
        if (Player == null) return; // make sure Player is set

        if (Time.time >= nextAttackTime)
        {
            float distanceToTarget = Vector3.Distance(transform.position, Player.transform.position);

            if (distanceToTarget < 3f)
            {
                if (usePunch1)
                {
                    anim.SetTrigger("Punch1");
                }
                else
                {
                    anim.SetTrigger("Punch2");
                }

                usePunch1 = !usePunch1;
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }
}
