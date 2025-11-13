using UnityEngine;
using System.Collections;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject spikePrefab;
    public GameObject shieldPrefab;
    
    [Header("Spawn Settings")]
    public float spawnInterval = 1.5f;
    public float spawnHeight = 10f;
    public float wallLeft = -2.2f;    // ← DEVORDAN TASQARIDA!
    public float wallRight = 2.2f;    // ← DEVORDAN TASQARIDA!
    
    private float lastSpawnY = 0f;

    void Start()
    {
        StartCoroutine(SpawnObstacles());
    }

    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            
            if (GameManager.Instance?.player == null) continue;
            
            float playerY = GameManager.Instance.player.position.y;
            float spawnY = playerY + Random.Range(spawnHeight, spawnHeight + 15f);
            
            // DEVOR YONINI TANLASH
            bool spawnLeft = Random.value > 0.5f;
            float xPos = spawnLeft ? wallLeft : wallRight;
            
            // 1-2 ta spike (kamroq!)
            int spikeCount = Random.Range(1, 3);
            for (int i = 0; i < spikeCount; i++)
            {
                float yOffset = Random.Range(0f, 4f);  // Bir-biriga yaqin
                Vector2 spawnPos = new Vector2(xPos, spawnY + yOffset);
                GameObject spike = Instantiate(spikePrefab, spawnPos, Quaternion.identity);
                
                // Spike rotation (realistik!)
                spike.transform.rotation = spawnLeft ? Quaternion.Euler(0, 0, 180) : Quaternion.identity;
            }
            
            // 20% Shield
            if (Random.value < 0.2f)
            {
                Vector2 shieldPos = new Vector2(0, spawnY + Random.Range(4f, 8f));
                Instantiate(shieldPrefab, shieldPos, Quaternion.identity);
            }
        }
    }
}