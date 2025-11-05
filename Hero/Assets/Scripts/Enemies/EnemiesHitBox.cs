using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemiesHitBox : MonoBehaviour
{
    private EnemiesMovement parentEnemy;

    void Start()
    {
        parentEnemy = GetComponentInParent<EnemiesMovement>();
    }

    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collider.GetComponent<PlayerHealth>();

            if(playerHealth != null)
            {
                parentEnemy.TryApllyDamage(playerHealth);
            }
        }
    }
}
