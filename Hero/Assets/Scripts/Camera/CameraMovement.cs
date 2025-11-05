using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform player;  // Referencia al personaje
    public float rotationSpeed = 100f; // Velocidad de rotacion
    public float smoothTime = 0.1f; // Tiempo de suavizado

    private float targetRotation = 0f; // Angulo deseado
    private float currentRotation = 0f; // Angulo actual
    private float rotationVelocity = 0f; // Velocidad de interpolacion

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel"); // Detectar la rueda del raton

        if (scroll != 0)
        {
            targetRotation += scroll * rotationSpeed; // Ajustar el angulo segun el input
        }

        // Suavizar el cambio de rotacion con Mathf.SmoothDamp
        currentRotation = Mathf.SmoothDamp(currentRotation, targetRotation, ref rotationVelocity, smoothTime);

        // Rotar la camara alrededor del personaje con el angulo interpolado
        transform.position = player.position + Quaternion.Euler(0, currentRotation, 0) * new Vector3(0, 2, -5);
        transform.LookAt(player.position + Vector3.up * 1.5f); // Hacer que la camara mire al personaje
    }

    void LateUpdate()
    {
        Vector3 rotation = transform.eulerAngles;
        rotation.x = 25; // Mantiene la inclinación en 25 grados
        //rotation.y = 30;
        transform.eulerAngles = rotation;
    }
}
