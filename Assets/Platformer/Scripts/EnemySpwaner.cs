using UnityEngine;

public class EnemySpwaner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    float spawnInterval = 2f;
    float spawnTimer = 0f;
    [SerializeField] Transform[] spawnPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length > 0)
        {
            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            GameObject spawnedObj = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

            if (spawnedObj.TryGetComponent<Enemy>(out Enemy enemy))
            {
                bool shouldFaceRight = spawnPoint.position.x < transform.position.x;
                enemy.SetDirection(shouldFaceRight);
            }
        }
    }
}
