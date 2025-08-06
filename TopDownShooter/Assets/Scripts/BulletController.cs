using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float speed = 10f;
    private Vector3 direction;

    void Update()
    {
        // Move the bullet in the specified direction
        transform.position += direction * speed * Time.deltaTime;
    }

    public void SetDirection(Vector3 dir)
    {
        direction = dir;
    }

    void Start()
    {
        // Destroy the bullet after 5 seconds if it hasn't collided with anything
        Destroy(gameObject, 5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the bullet collided with an enemy
        Enemy_Controller enemy = other.GetComponent<Enemy_Controller>();
        if (enemy != null)
        {
            // Call the enemy's TakeDamage function
            enemy.TakeDamage(10);
        }

        // Destroy the bullet on collision with any object
        Destroy(gameObject);
    }
}
