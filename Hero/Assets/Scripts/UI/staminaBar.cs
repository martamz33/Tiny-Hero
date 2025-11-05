using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class staminaBar : MonoBehaviour
{
    public Transform anchor;
    public Vector3 offset = new Vector3(0.5f, 0f, 0f);

    void LateUpdate()
    {
        if(anchor == null || Camera.main == null)
            return;

        transform.position = anchor.position + Camera.main.transform.right * offset.x;

        //para que mire bien a la camara
        transform.LookAt(Camera.main.transform);
        transform.Rotate(0, 180, 0);
    }
}
