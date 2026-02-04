using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

/// <summary>Gestor central del juego. Controla el flujo del juego, puntuación y eventos globales. Implementa el patrón Singleton.</summary>
public class GameManager : MonoBehaviour{

    #region Singleton

    /// <summary>Instancia única del GameManager</summary>
    public static GameManager Instance;

    /// <summary>Asegura que solo existe una instancia del GameManager</summary>
    public void Awake() {
        if (Instance == null) Instance = this;
    }

    #endregion

    /// <summary>Puntuación actual durante el juego</summary>
    public float currentScore = 0f;
    /// <summary>Puntuación final del último juego completado</summary>
    public int lastFinalScore = 0;

    /// <summary>Indica si el juego está en progreso</summary>
    public bool isPlaying = false;

    /// <summary>Evento invocado cuando el juego inicia</summary>
    public UnityEvent onPlay = new UnityEvent();
    /// <summary>Evento invocado cuando el juego termina</summary>
    public UnityEvent onGameOver = new UnityEvent();
    
    /// <summary>Actualiza la puntuación actual mientras el juego está en progreso</summary>
    public void Update()
    {
        if (isPlaying) {
            currentScore += Time.deltaTime;
        }
    }

    /// <summary>Inicia un nuevo juego</summary>
    public void StartGame() {
        currentScore = 0f;
        lastFinalScore = 0;
        isPlaying = true;
        onPlay.Invoke();
    }

    /// <summary>Reinicia el juego después de Game Over</summary>
    public void Restart() {
        currentScore = 0f;
        lastFinalScore = 0;
        isPlaying = true;
        onPlay.Invoke();
    }

    /// <summary>Maneja el final del juego, guarda puntuación y dispara evento</summary>
    public void GameOver()
    {
        isPlaying = false;
        int finalScore = PrettyScore();
        lastFinalScore = finalScore;
        Data.SaveHighScore(lastFinalScore);
        Debug.Log("GAMEOVER DEBUG - currentScore: " + currentScore + " | PrettyScore: " + finalScore + " | lastFinalScore: " + lastFinalScore);
        onGameOver.Invoke();
        currentScore = 0f;
        Debug.Log("Game Over! Puntuación final: " + lastFinalScore);
    }

    /// <summary>Convierte la puntuación actual a un número entero redondeado</summary>
    /// <returns>La puntuación redondeada</returns>
    public int PrettyScore()
    {
        return Mathf.RoundToInt(currentScore);
    }
}