using UnityEngine;
using TMPro;

/// <summary>Gestiona la interfaz de usuario del juego: menú, puntuación, pantalla de Game Over.</summary>
public class UIMaganer : MonoBehaviour
{
    /// <summary>Referencia al texto de puntuación actual</summary>
    [SerializeField] private TextMeshProUGUI scoreUI;
    /// <summary>Referencia al texto de puntuación máxima</summary>
    [SerializeField] private TextMeshProUGUI highScoreUI;
    /// <summary>Referencia al texto de puntuación final</summary>
    [SerializeField] private TextMeshProUGUI finalScoreUI;
    /// <summary>Referencia al menú de inicio</summary>
    [SerializeField] private GameObject startMenuUI;
    /// <summary>Referencia a la pantalla de Game Over</summary>
    [SerializeField] private GameObject gameOverUI;
    /// <summary>Referencia al GameManager</summary>
    private GameManager gm;

    /// <summary>Inicializa referencias de UI y se suscribe a eventos del juego</summary>
    private void Start()
    {
        gm = GameManager.Instance;
        gm.onGameOver.AddListener(AcrivateGameOverUI);
        UpdateHighScoreDisplay();
    }

    /// <summary>Manejador del botón de inicio del juego</summary>
    public void PlayButtonHandler () {
        gm.StartGame();
        startMenuUI.SetActive(false);
    }

    /// <summary>Manejador del botón de reinicio después de Game Over</summary>
    public void ReplayButtonHandler() {
        gameOverUI.SetActive(false);
        gm.Restart();
    }

    /// <summary>Activa la pantalla de Game Over y actualiza información</summary>
    public void AcrivateGameOverUI() {
        gameOverUI.SetActive(true);
        UpdateHighScoreDisplay();
        UpdateFinalScoreDisplay();
    }

    /// <summary>Actualiza el texto de puntuación máxima en pantalla</summary>
    private void UpdateHighScoreDisplay() {
        if (highScoreUI != null) {
            highScoreUI.text = "Max: " + Data.GetHighScore().ToString();
        }
    }

    /// <summary>Actualiza el texto de puntuación final en pantalla</summary>
    private void UpdateFinalScoreDisplay() {
        if (finalScoreUI != null && gm != null) {
            finalScoreUI.text = "Score: " + gm.lastFinalScore.ToString();
        }
    }

    /// <summary>Actualiza el texto de puntuación actual mientras el juego está en progreso</summary>
    private void Update()
    {
        if (scoreUI != null && gm != null && gm.isPlaying) {
            scoreUI.text = gm.PrettyScore().ToString();
        }
    }
}