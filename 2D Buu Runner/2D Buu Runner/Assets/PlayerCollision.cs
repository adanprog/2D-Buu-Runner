using UnityEngine;

/// <summary>Gestiona las colisiones del jugador con obstáculos y el Game Over.</summary>
public class PlayerCollision : MonoBehaviour {
    /// <summary>Indica si el jugador ha sido destruido</summary>
    private bool isDestroyed = false;
    /// <summary>Tiempo en el que se activó el jugador (para invulnerabilidad)</summary>
    private float activationTime = 0f;
    /// <summary>Duración de la invulnerabilidad al inicio del juego</summary>
    private const float INVULNERABLE_TIME = 0.5f;

    /// <summary>Inicializa el jugador y se suscribe al evento de inicio del juego</summary>
    private void Start() {
        Debug.Log("PlayerCollision inicializado en: " + gameObject.name);
        gameObject.SetActive(false);
        GameManager.Instance.onPlay.AddListener(ActivatePlayer);
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null) {
            Debug.LogError("¡El Player no tiene Rigidbody2D!");
        }
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) {
            Debug.LogError("¡El Player no tiene Collider2D!");
        }
    }

    /// <summary>Activa el jugador al inicio del juego</summary>
    private void ActivatePlayer() {
        isDestroyed = false;
        activationTime = Time.time;
        gameObject.SetActive(true);
    }

    /// <summary>Verifica si el jugador está en período de invulnerabilidad</summary>
    /// <returns>True si aún está protegido del daño</returns>
    private bool IsInvulnerable() {
        return (Time.time - activationTime) < INVULNERABLE_TIME;
    }

    /// <summary>Maneja colisiones 2D con obstáculos</summary>
    /// <param name="collision">La colisión detectada</param>
    private void OnCollisionEnter2D(Collision2D collision) {
        Debug.Log("OnCollisionEnter2D: " + collision.gameObject.name);
        if (!IsInvulnerable() && IsObstacle(collision.gameObject)) {
            DestruirSiObstaculo(collision.gameObject);
            if (GameManager.Instance != null) {
                // Reproducir sonido de colisión
                if (AudioManager.Instance != null) {
                    AudioManager.Instance.PlayCollisionSFX();
                }
                GameManager.Instance.GameOver();
            }
        }
    }

    /// <summary>Maneja triggers 2D con obstáculos</summary>
    /// <param name="collision">El trigger detectado</param>
    private void OnTriggerEnter2D(Collider2D collision) {
        Debug.Log("OnTriggerEnter2D: " + collision.gameObject.name);
        if (!IsInvulnerable() && IsObstacle(collision.gameObject)) {
            DestruirSiObstaculo(collision.gameObject);
            if (GameManager.Instance != null) {
                GameManager.Instance.GameOver();
            }
        }
    }

    /// <summary>Verifica si un GameObject es un obstáculo</summary>
    /// <param name="obj">El GameObject a verificar</param>
    /// <returns>True si es un obstáculo</returns>
    private bool IsObstacle(GameObject obj) {
        return obj.CompareTag("Obstacle") || obj.name.Contains("Obstacle");
    }

    /// <summary>Destruye el jugador si colisiona con un obstáculo</summary>
    /// <param name="obj">El GameObject a verificar</param>
    private void DestruirSiObstaculo(GameObject obj) {
        if (isDestroyed) return;
        
        Debug.Log("Verificando colisión: " + obj.name + " | Tag: " + obj.tag);
        
        if (IsObstacle(obj)) {
            Debug.Log("¡DESACTIVANDO JUGADOR!");
            isDestroyed = true;
            gameObject.SetActive(false);
        }
    }
}