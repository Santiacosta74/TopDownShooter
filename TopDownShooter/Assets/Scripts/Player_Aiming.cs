using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Aiming : MonoBehaviour
{
    public float rotationSpeed = 20f; // Velocidad de rotación del jugador
    public Transform playerModel; // Modelo del jugador que se debe rotar

    void Start()
    {
        // Si no se asigna explícitamente, se usa el transform del propio jugador
        if (playerModel == null)
        {
            playerModel = transform;
        }
    }

    void Update()
    {
        // Obtener la posición del mouse en el espacio del mundo
        Vector3 mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, Camera.main.transform.position.y - transform.position.y));

        // Calcular la dirección hacia donde apunta el mouse
        Vector3 lookAtDirection = mousePosition - transform.position;
        lookAtDirection.y = 0; // Mantener al jugador en posición vertical

        // Rotar el modelo del jugador hacia la dirección del mouse
        if (lookAtDirection != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(lookAtDirection);
            playerModel.rotation = Quaternion.Lerp(playerModel.rotation, rotation, rotationSpeed * Time.deltaTime);
        }
    }
}