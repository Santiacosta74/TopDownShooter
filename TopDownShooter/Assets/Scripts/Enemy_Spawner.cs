using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spawner : MonoBehaviour
{
    public List<GameObject> enemyPrefabs; // Lista de prefabs de enemigos
    public List<Vector3> spawnPositions; // Lista de coordenadas de puntos de aparición
    public float spawnInterval = 1f; // Intervalo de tiempo entre apariciones

    private int currentEnemyIndex = 0; // Índice del enemigo actual

    void Start()
    {
        // Iniciar la corutina para instanciar enemigos
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // Escoger una posición de aparición aleatoria de la lista
            Vector3 randomSpawnPosition = spawnPositions[Random.Range(0, spawnPositions.Count)];

            // Instanciar el enemigo actual en el punto de aparición seleccionado
            Instantiate(enemyPrefabs[currentEnemyIndex], randomSpawnPosition, Quaternion.identity);

            // Avanzar al siguiente enemigo en la lista
            currentEnemyIndex = (currentEnemyIndex + 1) % enemyPrefabs.Count;
        }
    }
}
