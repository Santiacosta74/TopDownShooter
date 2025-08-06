using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Shooting : MonoBehaviour
{
    public GameObject bulletPrefab; // Prefab de la bala a disparar
    public Transform bulletSpawn; // Punto de spawn de la bala
    public float bulletSpeed = 10f; // Velocidad de la bala

    void Update()
    {
        // Disparar bala cuando se hace clic con el mouse
        if (Input.GetMouseButtonDown(0))
        {
            ShootBullet();
        }
    }

    void ShootBullet()
    {
        // Obtener la dirección hacia donde apunta el jugador
        Vector3 shootDirection = transform.forward;

        // Instanciar la bala y establecer su dirección y velocidad
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
        Rigidbody bulletRigidbody = bullet.GetComponent<Rigidbody>();
        if (bulletRigidbody != null)
        {
            bulletRigidbody.velocity = shootDirection * bulletSpeed;
        }
    }
}