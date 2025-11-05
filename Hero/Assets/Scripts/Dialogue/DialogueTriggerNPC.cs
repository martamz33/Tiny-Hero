using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTriggerNPC : MonoBehaviour
{
    public bool IsPlayerInRange { get; private set; }
    public bool IsInteractable = true;

    private void Awake()
    {
        IsPlayerInRange = false;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.tag == "Player")
        {
            IsPlayerInRange = true;
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if(collider.gameObject.tag == "Player")
        {
            IsPlayerInRange = false;
        }
    }

}
