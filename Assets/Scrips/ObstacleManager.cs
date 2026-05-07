using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    [SerializeField] private GameObject []obstaclePrefab; // Pefab for the obstacles to be spawnedr
    [SerializeField] private GameObject PowerUpPrefab; // Prefab for the power-up to be spawned
    [SerializeField] private GameObject JumpPowerUpPrefab; // Optional prefab for the jump power-up
    [SerializeField, Range(0f, 1f)] private float powerUpSpawnChance = 0.15f; // Chance to spawn a power-up instead of an obstacle
    [SerializeField] private float spawnInterval = 2.0f; // Time interval between spawn ticks
    [SerializeField] private float powerUpDelay = 5.0f; // Delay duration while power-up is active
    [SerializeField] private GameObject powerUpEffectPrefab; // Visual effect played when power-up activates
    [SerializeField] private AudioClip powerUpSound; // Sound played when power-up activates
    [SerializeField] private GameObject[] SpawnPoint; // Point where the obstacles will be spawned
    

    private PlayerController playerController; // Reference to the PlayerController script to check for game over state
    private AudioSource audioSource; // Audio source used to play power-up sounds
    private bool powerUpEffectActive = false; // Flag to pause spawning while the power-up effect is active

    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        InvokeRepeating("SpawnTick", spawnInterval, spawnInterval);
    }

    void Update()
    {
        if (playerController.PowerUpActive && !powerUpEffectActive)
        {
            ActivatePowerUpEffect();
        }
    }

    void SpawnTick()
    {
        if (playerController.GameOver || powerUpEffectActive || SpawnPoint.Length == 0)
        {
            return;
        }

        bool tryPowerUp = Random.value < powerUpSpawnChance;

        if (tryPowerUp)
        {
            if (!SpawnPowerUp())
            {
                SpawnObstacle();
            }
        }
        else
        {
            if (!SpawnObstacle())
            {
                SpawnPowerUp();
            }
        }
    }

    bool SpawnObstacle()
    {
        if (playerController.GameOver || powerUpEffectActive || SpawnPoint.Length == 0)
        {
            return false;
        }

        int spawnIndex = GetFreeSpawnPointIndex();
        if (spawnIndex < 0)
        {
            return false;
        }

        Instantiate(obstaclePrefab[Random.Range(0, obstaclePrefab.Length)], SpawnPoint[spawnIndex].transform.position, Quaternion.identity);
        return true;
    }

    bool SpawnPowerUp()
    {
        if (playerController.GameOver || powerUpEffectActive || SpawnPoint.Length == 0)
        {
            return false;
        }

        int spawnIndex = GetFreeSpawnPointIndex();
        if (spawnIndex < 0)
        {
            return false;
        }

        GameObject prefabToSpawn = PowerUpPrefab;
        if (JumpPowerUpPrefab != null && Random.value < 0.5f)
        {
            prefabToSpawn = JumpPowerUpPrefab;
        }

        if (prefabToSpawn == null)
        {
            return false;
        }

        Instantiate(prefabToSpawn, SpawnPoint[spawnIndex].transform.position, Quaternion.identity);
        return true;
    }

    private int GetFreeSpawnPointIndex()
    {
        int tries = SpawnPoint.Length * 2;
        for (int i = 0; i < tries; i++)
        {
            int spawnIndex = Random.Range(0, SpawnPoint.Length);
            if (IsSpawnPointClear(SpawnPoint[spawnIndex].transform.position))
            {
                return spawnIndex;
            }
        }

        return -1;
    }

    private bool IsSpawnPointClear(Vector3 position)
    {
        float checkRadius = 1.0f;
        Collider[] colliders = Physics.OverlapSphere(position, checkRadius);
        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Obstacle") || collider.CompareTag("PowerUp") || collider.CompareTag("JumpPowerUp"))
            {
                return false;
            }
        }

        return true;
    }

    private void ActivatePowerUpEffect()
    {
        powerUpEffectActive = true;
        if (powerUpEffectPrefab != null)
        {
            Instantiate(powerUpEffectPrefab, playerController.transform.position, Quaternion.identity);
        }
        if (powerUpSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(powerUpSound);
        }

        ClearActiveObstacles();
        CancelInvoke("SpawnTick");
        Invoke("ResumeSpawning", powerUpDelay);
    }

    private void ClearActiveObstacles()
    {
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in obstacles)
        {
            Destroy(obstacle);
        }
    }

    private void ResumeSpawning()
    {
        powerUpEffectActive = false;
        playerController.PowerUpActive = false;
        InvokeRepeating("SpawnTick", spawnInterval, spawnInterval);
    }
}
