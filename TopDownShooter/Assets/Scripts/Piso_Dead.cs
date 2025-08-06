using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Piso_Dead : MonoBehaviour
{
    private int damage = 100;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player_Healt playerHealth = other.GetComponent<Player_Healt>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);//
            }
        }
    }
}
