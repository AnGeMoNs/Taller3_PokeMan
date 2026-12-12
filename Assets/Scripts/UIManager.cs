using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UIManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PauseManager pauseManager;

    [Header("Textos del HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text ketchupText;
    [SerializeField] private TMP_Text livesText;

    [Header("Interfaz")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject movementControls;
    [SerializeField] private Button pauseButton;

    [Header("Paneles de resultados")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private TMP_Text finalScoreText;

    private void Start()
    {
        if (gameManager == null ||
            pauseManager == null ||
            scoreText == null ||
            ketchupText == null ||
            livesText == null ||
            hud == null ||
            movementControls == null ||
            pauseButton == null ||
            victoryPanel == null ||
            defeatPanel == null ||
            finalScoreText == null)
        {
            Debug.LogError("UIManager: Faltan referencias.");

            enabled = false;
            return;
        }

        hud.SetActive(true);

        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);

        UpdateHUD();
        UpdateGameState();
    }

    private void Update()
    {
        UpdateHUD();
        UpdateGameState();
    }

    // Actualizar informacion de la partida
    private void UpdateHUD()
    {
        scoreText.text =
            "PUNTOS\n" +
            "<color=#FFE600><size=52><b>" +
            gameManager.Score +
            "</b></size></color>";

        ketchupText.text =
            "KÉTCHUP\n" +
            "<size=52><b>" +
            gameManager.CollectedKetchup +
            "/" +
            gameManager.TotalKetchup +
            "</b></size>";

        livesText.text =
            "VIDAS: " + gameManager.Lives;
    }

    // Actualizar paneles y controles
    private void UpdateGameState()
    {
        victoryPanel.SetActive(gameManager.HasWon);

        defeatPanel.SetActive(gameManager.HasLost);

        bool canPlay =
            !gameManager.IsGameOver &&
            !pauseManager.IsPaused;

        movementControls.SetActive(canPlay);

        pauseButton.interactable = canPlay;

        if (gameManager.HasWon)
        {
            finalScoreText.text =
                "Puntaje final: " + gameManager.Score;
        }
    }
}