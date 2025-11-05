using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemiesHealth : MonoBehaviour
{
    public float maxHealth = 100;
    public bool isAlive;

    private Animator animator;
    private float currentHealth;

    void Start()
    {
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;
        isAlive = true;
    }

    public void TakeDamage(float amount)
    {
        if(!isAlive) return;
        
        currentHealth -= amount;
        animator.SetBool("getHit", true);
        StartCoroutine(ResetGetHit());
        
        if(currentHealth <= 0)
        {
            animator.SetBool("isRunning", false);
            Die();
        }    
    }

    IEnumerator ResetGetHit()
    {
        yield return new WaitForSeconds(0.5f); // espera un poco
        animator.SetBool("getHit", false);
    }

    void Update()
    {
        Debug.Log("vida enemigo" + currentHealth);
    }

    void Die()
    {
        if(!isAlive)
            return;

        isAlive = false;
        animator.SetBool("Die", true);

        GetComponent<Collider>().enabled = false;

        Destroy(gameObject, 2.0f);
    }
}
