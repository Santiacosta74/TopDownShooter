using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Movement : MonoBehaviour
{
    public float speed = 5f; // Velocidad del enemigo
    private Transform player; // Referencia al transform del jugador

    void Start()
    {
        // Buscar al jugador por etiqueta
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player != null)
        {
            // Obtener la dirección hacia el jugador
            Vector3 direction = player.position - transform.position;
            direction.Normalize();

            // Mover el enemigo hacia el jugador
            transform.position += direction * speed * Time.deltaTime;

            // Rotar el enemigo para que mire hacia el jugador
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * speed);
        }
    }
}