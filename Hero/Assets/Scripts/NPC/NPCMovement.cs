using System.Collections;
using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    public Transform player;
    public bool interactionDone = false;
    public float waitDistance = 5f;
    public AudioClip footstepClip;

    private UnityEngine.AI.NavMeshAgent agent;
    private Transform destination;
    private AudioSource footstepSource;
    private bool playerInRange = false;
    private bool wasInDialogue = false;

    void Start()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();

        footstepSource = gameObject.AddComponent<AudioSource>();
        footstepSource.clip = footstepClip;
        footstepSource.loop = true;
        footstepSource.playOnAwake = false;
        footstepSource.volume = 0.3f; // Puedes ajustar el volumen
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        playerInRange = distanceToPlayer <= waitDistance;

        if (!interactionDone)
        {
            if (playerInRange && DialogueManager.GetInstance().dialogueIsPlaying)
            {
                wasInDialogue = true; // el jugador esta hablando con el NPC
            }

            if (wasInDialogue && !DialogueManager.GetInstance().dialogueIsPlaying)
            {
                // termino el dialogo y el jugador estaba hablando antes
                interactionDone = true;
            }
        }

        if (interactionDone && destination != null)
        {
            agent.SetDestination(destination.position);

            // Verifica si el NPC está moviéndose
            if (agent.velocity.magnitude > 0.1f)
            {
                if (!footstepSource.isPlaying)
                {
                    footstepSource.Play();
                }
            }
            else
            {
                if (footstepSource.isPlaying)
                {
                    footstepSource.Pause();
                }
            }
        }
        else
        {
            if (footstepSource.isPlaying)
            {
                footstepSource.Pause();
            }
        }
    }

    public void SetDestination(Transform dest)
    {
        destination = dest;
    }
}
