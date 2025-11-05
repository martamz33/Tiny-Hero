using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    public float damageAttack1 = 10f;
    public float damageAttack2 = 15f;

    private bool isAtacking;
    private int currentAttack; 

    void Start()
    {
        currentAttack = -1;
        isAtacking = false;
    }

    void OnTriggerEnter(Collider Collider)
    {
        if(!isAtacking) return;

        if(Collider.CompareTag("Enemies"))
        {
            EnemiesHealth enemiesHealth = Collider.GetComponent<EnemiesHealth>();
            if(enemiesHealth!= null)
            {
                if(currentAttack == 1)
                    enemiesHealth.TakeDamage(damageAttack1);
                if(currentAttack == 2)
                    enemiesHealth.TakeDamage(damageAttack2);
            }
        }
    }

    public void startAttack(int type)
    {
        isAtacking = true;
        currentAttack = type;
    }

    public void finishAttack()
    {
        isAtacking = false;
        currentAttack = 0;
    }
}
