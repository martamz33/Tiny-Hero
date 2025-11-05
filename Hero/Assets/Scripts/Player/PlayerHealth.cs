using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 150f;
    public Color FullHealthColor;
    public Color ZeroHealthColor;
    public Slider healthSlider;
    public Image fillImage;

    private float currentHealth;
    private bool isAlive;
    
    private bool isInvencible;
    private float invencibleTime = 1.5f;

    void Start()
    {
        currentHealth = maxHealth;
        isInvencible = false;
        isAlive = true;

        if(healthSlider !=null)
            healthSlider.maxValue = maxHealth;
    }

    void Update()
    {
        UpdateHealthUI();
        Die();
        Debug.Log(currentHealth);
    }

    void UpdateHealthUI()
    {
        if(healthSlider!=null)
        {
            healthSlider.value = currentHealth;
            fillImage.color = Color.Lerp(ZeroHealthColor, FullHealthColor, currentHealth / maxHealth);
        }
            
    }

    public void TakeDamage(float amount)
    {
        if(!isAlive || isInvencible)
            return;

        if(PlayerAttack.isDefending)
            return;
        
        currentHealth -= amount;
        StartCoroutine(InvencibilityTimer());

        if(currentHealth <= 0)
            isAlive = false;
    }

    IEnumerator InvencibilityTimer()
    {
        isInvencible = true;
        yield return new WaitForSeconds(invencibleTime);
        isInvencible = false;
    }

    public void RestoreToFull()
    {
        currentHealth = maxHealth;
    }

    void Die()
    {
        if(isAlive == false){
            GameManager.Instance.OnPlayerDeath();
            isAlive = true;
        }
    }
}
