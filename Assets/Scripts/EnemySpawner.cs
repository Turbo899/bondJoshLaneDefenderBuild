using System.Collections;
using UnityEngine;
using static UnityEngine.UI.Image;

public class EnemySpawner : MonoBehaviour
{
        public GameObject enemyPrefab;
        public GameObject enemyClone;

        private float minSpawnInterval = 1f;
        private float maxSpawnInterval = 10000f;

        public Vector2 spawnPosition;

        public void Start()
        {
            spawnPosition = transform.position;
        }
        private IEnumerator SpawnEnemies()
        {
        float interval = Random.Range(minSpawnInterval, maxSpawnInterval);
            
        yield return new WaitForSeconds(interval);

            {
                Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            }
        }

    public void Update()
    {
        StartCoroutine(SpawnEnemies());
    }
}