using UnityEngine;
public class PauseManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject pausePanel;

    [Header("Estado")]
    [SerializeField] private bool isPaused = false;

    public bool IsPaused => isPaused;
    private void Start()
    {
        if (gameManager == null || pausePanel == null)
        {
            Debug.LogError("PauseManager: Faltan referencias.");
            enabled = false;
            return;
        }

        isPaused = false;
        pausePanel.SetActive(false);
    }

    // Pausar la partida
    public void PauseGame()
    {
        if (gameManager.IsGameOver || isPaused)
        {
            return;
        }

        isPaused = true;

        Time.timeScale = 0f;

        pausePanel.SetActive(true);

        Debug.Log("Partida pausada.");
    }

    // Continuar la partida
    public void ResumeGame()
    {
        if (!isPaused || gameManager.IsGameOver)
        {
            return;
        }

        isPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("Partida reanudada.");
    }

    // Reiniciar desde el menu de pausa
    public void RestartGame()
    {
        isPaused = false;

        pausePanel.SetActive(false);

        gameManager.RestartGame();
    }

    // Salir del videojuego
    public void ExitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}