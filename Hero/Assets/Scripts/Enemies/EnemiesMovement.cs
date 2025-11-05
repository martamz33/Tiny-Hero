using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemiesMovement : MonoBehaviour
{
    public Transform player;
    public float movementSpeed = 2.0f;
    public float detectionRange = 7.0f;
    public float attackRange = 2.0f;
    public float attackCoolDown = 1.0f;
    public float damageAttack1 = 10;
    public float damageAttack2 = 15;

    private Animator animator;
    private NavMeshAgent agent;
    private EnemiesHealth health;
    private bool detectedPlayer;
    private bool hasDoneWarCry;
    private float nextAttackTime;
    private int currentAttack;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemiesHealth>();

        detectedPlayer = false;
        hasDoneWarCry = false;
        nextAttackTime = 0f;
        currentAttack = -1;

        agent.stoppingDistance = attackRange;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if(!detectedPlayer && distance <= detectionRange)
        {
            animator.SetTrigger("sensePlayer");
            detectedPlayer = true;
            return;
        }

        if(detectedPlayer && !hasDoneWarCry)
        {
            animator.SetTrigger("warCry");
            return;
        }

        if(hasDoneWarCry)
        {
            Vector3 lookPos = player.position - transform.position;
            lookPos.y = 0;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookPos), Time.deltaTime * 5f);

            if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance)
            {
                agent.SetDestination(player.position);
            }

            if(agent.remainingDistance > agent.stoppingDistance)
            {
                agent.isStopped = false;
                animator.SetBool("isRunning", true);
            }
            else
            {
                animator.SetBool("isRunning", false);
                agent.isStopped = true;

                if(Time.time >=nextAttackTime && health.isAlive)
                {
                    if(currentAttack == -1)
                        currentAttack = Random.Range(0, 2);

                    if(currentAttack == 0)
                        animator.SetTrigger("Attack1");
                    else 
                        animator.SetTrigger("Attack2");

                    nextAttackTime = Time.time + attackCoolDown;
                }
            }
        }

        if(detectedPlayer && distance > detectionRange)
        {
            animator.SetBool("isRunning", false);
            animator.ResetTrigger("sensePlayer");
            animator.ResetTrigger("warCry");
            animator.ResetTrigger("Attack1");
            animator.ResetTrigger("Attack2");
            animator.ResetTrigger("Idle");
            animator.SetTrigger("Idle");


            agent.isStopped = true;
            detectedPlayer = false;
            hasDoneWarCry = false;
            currentAttack = -1;
            return;
        }
    }

    public void TryApllyDamage(PlayerHealth playerHealth)
    {
        float damage = (currentAttack == 0 ) ? damageAttack1 : damageAttack2;
        playerHealth.TakeDamage(damage);

        currentAttack = -1;
    }

    public void OnWarCryFinished()
    {
        Debug.Log("Evento WarCry ha terminado");
        hasDoneWarCry = true;
    }
}
