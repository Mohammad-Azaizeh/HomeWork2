using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnRangeX = 8f;
    [SerializeField] private float spawnY = 6f;
    [SerializeField] private float asteroidSpeed = 1.5f;

    [Header("Difficulty Settings")]
    [SerializeField] private float timeToIncreaseSpawnrate = 10f;
    [SerializeField] private float spawnMulti = 0.5f; 

    private float gameTimer = 0f;
    private bool difficultyIncreased = false;

    private void Start()
    {
        StartCoroutine(SpawnAsteroids());
    }

    private void Update()
    {
        if (!difficultyIncreased)
        {
            gameTimer += Time.deltaTime;
            if (gameTimer >= timeToIncreaseSpawnrate)
            {  
                spawnInterval *= spawnMulti;
                difficultyIncreased = true;
                Debug.Log("Increase spawn rate");
            }
        }
    }

    private IEnumerator SpawnAsteroids()
    {  
        while (true)
        { 
            yield return new WaitForSeconds(spawnInterval);
            Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnY, 0f);
            GameObject asteroid = Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);
            Rigidbody2D rb = asteroid.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.down * asteroidSpeed; 
            }
        }
    }
}

