using System.Runtime.CompilerServices;
using UnityEngine;

/// <summary>Gestiona el spawneo de obstáculos con velocidad progresiva.</summary>
public class Spawner : MonoBehaviour {

    /// <summary>Array de prefabs de obstáculos disponibles</summary>
    [SerializeField] private GameObject[] obstaclePrefabs;
    /// <summary>Intervalo de tiempo entre spawns de obstáculos</summary>
    public float obstacleSpawnTime = 2f;
    /// <summary>Velocidad actual de los obstáculos</summary>
    public float obstacleSpeed = 1f;
    /// <summary>Velocidad base de los obstáculos</summary>
    public float baseSpeed = 1f;
    /// <summary>Aumento de velocidad por segundo de juego</summary>
    public float speedIncreaseRate = 0.1f;

    /// <summary>Temporizador para el próximo spawn de obstáculo</summary>
    public float timeUntilObstacleSpawn;

    /// <summary>Inicializa el spawner y se suscribe al evento de inicio del juego</summary>
    private void Start() {
        baseSpeed = obstacleSpeed;
        GameManager.Instance.onPlay.AddListener(ResetSpawner);
    }

    /// <summary>Actualiza la velocidad de los obstáculos y controla el spawneo</summary>
    private void Update() {
        if (GameManager.Instance.isPlaying) {
            // Aumentar velocidad progresivamente
            obstacleSpeed = baseSpeed + (GameManager.Instance.currentScore * speedIncreaseRate);
            SpawnLoop();
        }
    }

    /// <summary>Controla la lógica de temporizador para el spawneo de obstáculos</summary>
    private void SpawnLoop() {
        timeUntilObstacleSpawn += Time.deltaTime;

        if (timeUntilObstacleSpawn >= obstacleSpawnTime) {
            Spawn();
            timeUntilObstacleSpawn = 0;
        }
    }

    /// <summary>Instancia un obstáculo aleatorio con velocidad apropiada</summary>
    private void Spawn() {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) {
            Debug.LogError("No hay prefabs de obstáculos asignados!");
            return;
        }

        GameObject obstacleToSpawn = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        GameObject spawnedObstacle = Instantiate(obstacleToSpawn, transform.position, Quaternion.identity);

        Rigidbody2D rb = spawnedObstacle.GetComponent<Rigidbody2D>();
        if (rb != null) {
            rb.linearVelocity = Vector2.left * obstacleSpeed;
        }
        
        Debug.Log("Obstáculo spawneado: " + spawnedObstacle.name);
    }

    /// <summary>Reinicia el spawner y destruye todos los obstáculos existentes</summary>
    public void ResetSpawner() {
        timeUntilObstacleSpawn = 0;
        obstacleSpeed = baseSpeed;
        Debug.Log("Reseteando spawner...");
        
        // Destruir todos los obstáculos existentes buscando por tag
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in obstacles) {
            Destroy(obstacle);
        }
        Debug.Log("Se destruyeron " + obstacles.Length + " obstáculos");
    }
}