using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public static int currentAttack;
    public PlayerWeapon weapon;
    public static bool isDefending { get; private set; }

    private Animator m_Animator;
    private Rigidbody m_Rigidbody;
    
    void Start()
    {
        m_Animator = GetComponent<Animator>();
        m_Rigidbody = GetComponent<Rigidbody>();   
        currentAttack = -1;
    }

    void Update()
    {
        weakAtack();
        strongAttack();
        Defend();
    }

    void weakAtack()
    {
        //atacar
        bool isAtacking = Input.GetMouseButton(0);
        m_Animator.SetBool("isAttacking", isAtacking);
        
        if(isAtacking)
        {
            weapon.startAttack(1);
        }
            
        else
            weapon.finishAttack();
        
        currentAttack = 1;
    }

    void strongAttack()
    {
        bool isStrongAttacking = Input.GetMouseButton(1);
        m_Animator.SetBool("isAttackingStrong", isStrongAttacking);

        if(isStrongAttacking)
        {
            weapon.startAttack(2);
        }
        else
            weapon.finishAttack();

        currentAttack = 2;
    } 

    void Defend()
    {
        bool isDefend = Input.GetKey(KeyCode.LeftControl);
        m_Animator.SetBool("isDefending", isDefend);

        isDefending = isDefend;
    }

}
