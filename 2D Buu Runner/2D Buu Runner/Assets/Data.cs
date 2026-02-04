using UnityEngine;

/// <summary>
/// Gestiona la persistencia de datos del juego, especialmente puntuaciones máximas.
/// </summary>
public class Data
{
    private const string HIGH_SCORE_KEY = "HighScore";

    /// <summary>Guarda la puntuación si es mayor que el récord actual.</summary>
    /// <param name="score">La puntuación a guardar</param>
    public static void SaveHighScore(int score) {
        int currentHighScore = GetHighScore();
        if (score > currentHighScore) {
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, score);
            PlayerPrefs.Save();
            Debug.Log("Nueva puntuación máxima guardada: " + score);
        }
    }

    /// <summary>Obtiene la puntuación máxima guardada.</summary>
    /// <returns>La puntuación máxima, o 0 si no hay ninguna registrada</returns>
    public static int GetHighScore() {
        return PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }

    /// <summary>Elimina el registro de la puntuación máxima.</summary>
    public static void DeleteHighScore() {
        PlayerPrefs.DeleteKey(HIGH_SCORE_KEY);
        PlayerPrefs.Save();
        Debug.Log("Puntuación máxima eliminada");
    }
}
