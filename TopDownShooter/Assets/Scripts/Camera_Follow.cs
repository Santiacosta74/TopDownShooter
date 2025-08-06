using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Follow : MonoBehaviour
{
    public Transform player; // Referencia al transform del jugador
    public float smoothSpeed = 0.125f; // Velocidad de suavizado del seguimiento

    private Vector3 offset; // Offset inicial entre la cámara y el jugador

    void Start()
    {
        // Calcular el offset inicial entre la cámara y el jugador
        offset = transform.position - player.position;
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        // Calcular la posición deseada de la cámara por encima del jugador
        Vector3 desiredPosition = player.position + offset;

        // Mantener la misma altura (eje Y) que la posición inicial de la cámara
        desiredPosition.y = transform.position.y;

        // Suavizar el movimiento de la cámara hacia la posición deseada
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}
