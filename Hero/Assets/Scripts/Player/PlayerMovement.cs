using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MouseButton = UnityEngine.UIElements.MouseButton;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float turnSpeed = 20f;
    public float walkSpeed = 1f;
    public float sprintSpeed = 1.5f;
    public float maxStamina = 3.5f;
    public float staminaRegenerate = 0.5f;
    public float staminaDelay = 1.5f;
    public Transform cameraTransform;
    public Color FullStaminaColor;  
    public Color ZeroStaminaColor;
    public Image FillImage;
    public Slider staminaSlider;
    public CanvasGroup staminaUI;
    public AudioClip footStepSound;
    
    Quaternion m_Rotation = Quaternion.identity;
    Rigidbody m_Rigidbody;
    Vector3 m_Movement;
    Animator m_Animator;

    private float currentStamina;
    private bool isSprinting;
    private AudioSource audioSource;
    private Coroutine regenCoroutine;
    private Coroutine hideCoroutine;

    void Start()
    {
        m_Animator = GetComponent<Animator> ();
        m_Rigidbody = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        currentStamina = maxStamina;

        if(staminaSlider !=null)
            staminaSlider.maxValue = maxStamina;

        if(staminaUI != null)
            staminaUI.alpha = 0;
    }

    void Update()
    {
        UpdateStaminaUI();
    }

    IEnumerator RegenarteStamina()
    {
        yield return new WaitForSeconds(staminaDelay); // Espera antes de empezar la regeneracion

        while (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenerate * Time.deltaTime;
            UpdateStaminaUI();
            yield return null; // Espera un frame antes de continuar
        }

        regenCoroutine = null; // Resetea la referencia cuando termina la regeneracion

    }

    IEnumerator HideStaminaUI()
    {
        yield return new WaitForSeconds(staminaDelay);
        if(staminaUI!=null)
        {
            if(staminaUI.alpha != 0)
            {
                float fadeDuration = 0.5f;
                float elapsedDuration = 0f;
                while(elapsedDuration < fadeDuration)
                {
                    staminaUI.alpha = Mathf.Lerp(1, 0, elapsedDuration/fadeDuration);
                    elapsedDuration += Time.deltaTime;
                    yield return null;
                }
                staminaUI.alpha = 0;
            }
        }
        hideCoroutine = null;
    }

    void ShowStamina()
    {
        if(staminaUI !=null)
            staminaUI.alpha = 1;
        
        if(hideCoroutine!=null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }
    }

    void UpdateStaminaUI()
    {
        if(staminaSlider!=null)
        {
            staminaSlider.value = currentStamina;
            FillImage.color = Color.Lerp(ZeroStaminaColor, FullStaminaColor, currentStamina / maxStamina);
        }
    }

    void FixedUpdate()
    {
        if(DialogueManager.GetInstance().dialogueIsPlaying)
        {
            m_Movement = Vector3.zero;
            m_Animator.SetBool("isWalking", false);
            m_Animator.SetBool("isRunning", false);
            m_Rigidbody.velocity = Vector3.zero;
            return;
        }
        else
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            //vertical-horizontal
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 desiredDirection = forward*vertical + right*horizontal;
        
            //sprint
            if((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && currentStamina > 0)
            {
                isSprinting = true;
                currentStamina -= Time.deltaTime;
                ShowStamina();

                if(regenCoroutine !=null)
                {
                    StopCoroutine(regenCoroutine);
                    regenCoroutine = null;
                }

                if(hideCoroutine !=null)
                {
                    StopCoroutine(hideCoroutine);
                    hideCoroutine = null;
                }
            }
            else
            {
                isSprinting = false;

                if(regenCoroutine ==null)
                {
                    regenCoroutine = StartCoroutine(RegenarteStamina());
                }

                if(hideCoroutine == null)
                {
                    hideCoroutine = StartCoroutine(HideStaminaUI());
                }
            }

            float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;
            m_Movement = desiredDirection.normalized * currentSpeed;
            
            //camimnar
            bool isWalking = desiredDirection.magnitude > 0.1f;
            m_Animator.SetBool("isWalking", isWalking);
            m_Animator.SetBool("isRunning", isSprinting);

            if (isWalking && !audioSource.isPlaying)
            {
                audioSource.clip = footStepSound;
                audioSource.loop = true; // repetir mientras camina
                audioSource.volume = 0.3f;
                audioSource.Play();
            }
            else if (!isWalking && audioSource.isPlaying)
            {
                audioSource.Stop();
            }

            //rotacion
            if(desiredDirection!=Vector3.zero)
            {
                Vector3 desiredForward = Vector3.RotateTowards(transform.forward, m_Movement, turnSpeed * Time.deltaTime, 0f);
                m_Rotation = Quaternion.LookRotation(desiredForward);
            }
        }
        
    }

    void OnAnimatorMove()
    {
        m_Rigidbody.MovePosition(m_Rigidbody.position + m_Movement * m_Animator.deltaPosition.magnitude);
        m_Rigidbody.MoveRotation(m_Rotation);
    }

}
