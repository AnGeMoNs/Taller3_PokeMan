
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerController player;
    [SerializeField] private Transform collectibles;
    [SerializeField] private Transform enemies;
    [SerializeField] private AudioManager audioManager;

    [Header("Configuracion")]
    [SerializeField] private int pointsPerKetchup = 10;
    [SerializeField] private float collectDistance = 0.35f;
    [SerializeField] private float damageDistance = 0.45f;
    [SerializeField] private int initialLives = 3;
    [SerializeField] private float protectionTime = 1.5f;

    [Header("Estado de la partida")]
    [SerializeField] private int score = 0;
    [SerializeField] private int collectedKetchup = 0;
    [SerializeField] private int totalKetchup = 0;
    [SerializeField] private int lives = 3;

    [SerializeField] private bool hasWon = false;
    [SerializeField] private bool hasLost = false;

    private Ketchup[] ketchupBottles;
    private GhostController[] ghosts;

    private float protectionUntil;

    // Propiedades que utilizara el HUD
    public int Score => score;
    public int CollectedKetchup => collectedKetchup;
    public int TotalKetchup => totalKetchup;
    public int Lives => lives;

    public bool HasWon => hasWon;
    public bool HasLost => hasLost;

    public bool IsGameOver => hasWon || hasLost;

    public bool IsProtected =>
        Time.time < protectionUntil;

    private void Start()
    {
        if (player == null ||
            collectibles == null ||
            enemies == null)
        {
            Debug.LogError(
                "GameManager: Faltan referencias."
            );

            enabled = false;
            return;
        }

        // Buscar todas las botellas
        ketchupBottles =
            collectibles.GetComponentsInChildren<Ketchup>(
                true
            );

        // Buscar todos los enemigos
        ghosts =
            enemies.GetComponentsInChildren<GhostController>(
                true
            );

        totalKetchup = ketchupBottles.Length;

        score = 0;
        collectedKetchup = 0;
        lives = initialLives;

        hasWon = false;
        hasLost = false;

        protectionUntil = 0f;

        Debug.Log(
            "Botellas encontradas: " + totalKetchup
        );

        Debug.Log(
            "Gengar encontrados: " + ghosts.Length
        );

        Debug.Log(
            "Vidas iniciales: " + lives
        );

        if (totalKetchup != 20)
        {
            Debug.LogWarning(
                "Se esperaban 20 botellas."
            );
        }

        if (ghosts.Length != 3)
        {
            Debug.LogWarning(
                "Se esperaban 3 Gengar."
            );
        }
        audioManager?.BeginRound();
    }

    private void LateUpdate()
    {
        // No continuar si la partida termino
        // o se encuentra pausada
        if (Time.timeScale == 0f || IsGameOver)
        {
            return;
        }

        if (!player.isActiveAndEnabled)
        {
            return;
        }

        CheckCollectibles();

        if (!IsGameOver)
        {
            CheckGhosts();
        }
    }

    // Comprobar la recoleccion de botellas
    private void CheckCollectibles()
    {
        foreach (Ketchup ketchup in ketchupBottles)
        {
            if (ketchup == null)
            {
                continue;
            }

            if (ketchup.TryCollect(
                player,
                collectDistance
            ))
            {
                AddKetchup();

                if (hasWon)
                {
                    return;
                }
            }
        }
    }

    private void AddKetchup()
    {
        collectedKetchup++;

        score += pointsPerKetchup;

        audioManager?.PlayCollect();

        Debug.Log(
            "Ketchup: " +
            collectedKetchup + "/" + totalKetchup +
            " | Puntos: " + score
        );

        CheckVictory();
    }

    // Comprobar si un Gengar alcanza a Pikachu
    private void CheckGhosts()
    {
        // Evitar recibir dano repetidamente
        if (IsProtected)
        {
            return;
        }

        Vector3 playerPosition =
            player.transform.localPosition;

        foreach (GhostController ghost in ghosts)
        {
            if (ghost == null ||
                !ghost.isActiveAndEnabled)
            {
                continue;
            }

            // Convertir a coordenadas de GameWorld
            Vector3 ghostPosition =
                player.transform.parent.InverseTransformPoint(
                    ghost.transform.position
                );

            float distanceX =
                ghostPosition.x - playerPosition.x;

            float distanceZ =
                ghostPosition.z - playerPosition.z;

            // Distancia horizontal
            float distance = Mathf.Sqrt(
                distanceX * distanceX +
                distanceZ * distanceZ
            );

            if (distance <= damageDistance)
            {
                LoseLife();

                // Solo perder una vida por comprobacion
                return;
            }
        }
    }

    private void LoseLife()
    {
        if (IsGameOver || IsProtected)
        {
            return;
        }

        lives--;

        Debug.Log(
            "Pikachu recibio dano. Vidas: " + lives
        );

        if (lives <= 0)
        {
            lives = 0;

            Defeat();

            return;
        }

        audioManager?.PlayDamage();

        ResetCharacters();

        protectionUntil =
            Time.time + protectionTime;
    }

    // Reiniciar solamente a los personajes
    private void ResetCharacters()
    {
        player.ResetPosition();

        foreach (GhostController ghost in ghosts)
        {
            if (ghost != null &&
                ghost.isActiveAndEnabled)
            {
                ghost.ResetPosition();
            }
        }
    }

    private void CheckVictory()
    {
        if (!IsGameOver &&
            totalKetchup > 0 &&
            collectedKetchup >= totalKetchup)
        {
            Victory();
        }
    }

    private void Victory()
    {
        hasWon = true;

        Debug.Log(
            "VICTORIA! Puntuacion final: " + score
        );

        audioManager?.PlayVictory();

        Time.timeScale = 0f;
    }

    private void Defeat()
    {
        hasLost = true;

        Debug.Log(
            "GAME OVER! Puntuacion final: " + score
        );

        audioManager?.PlayDefeat();

        Time.timeScale = 0f;
    }

    // Reiniciar toda la partida
    [ContextMenu("Reiniciar partida")]
    public void RestartGame()
    {
        // Evitar ejecutarlo fuera del modo Play
        if (!Application.isPlaying ||
            ketchupBottles == null ||
            ghosts == null)
        {
            return;
        }

        score = 0;
        collectedKetchup = 0;
        lives = initialLives;

        hasWon = false;
        hasLost = false;

        // Recuperar las botellas
        foreach (Ketchup ketchup in ketchupBottles)
        {
            if (ketchup != null)
            {
                ketchup.ResetKetchup();
            }
        }

        // Reiniciar personajes
        ResetCharacters();

        protectionUntil =
            Time.time + protectionTime;

        // Reanudar el juego
        Time.timeScale = 1f;

        audioManager?.BeginRound();

        Debug.Log("Partida reiniciada.");
    }
}
