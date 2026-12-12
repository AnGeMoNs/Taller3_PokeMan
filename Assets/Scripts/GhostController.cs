
using System.Collections.Generic;
using UnityEngine;
public class GhostController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MazeGrid mazeGrid;
    [SerializeField] private PlayerController player;

    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private bool rotateGhost = false;

    private Vector2Int currentCell;
    private Vector2Int targetCell;

    private Vector3 initialPosition;
    private Vector3 targetPosition;
    private Quaternion initialRotation;

    private float ghostHeight;
    private bool isMoving;

    // Dimensiones del laberinto
    private const int SIZE = 11;
    private const int OFFSET = 5;

    public Vector2Int CurrentCell => currentCell;

    // Direcciones posibles
    private readonly Vector2Int[] directions =
    {
        new Vector2Int(0, 1),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0),
        new Vector2Int(1, 0)
    };

    private void Start()
    {
        if (mazeGrid == null || player == null)
        {
            Debug.LogError(
                gameObject.name + ": Faltan referencias."
            );

            enabled = false;
            return;
        }

        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;

        ghostHeight = initialPosition.y;

        currentCell = mazeGrid.PositionToCell(
            initialPosition
        );

        if (!mazeGrid.IsWalkable(currentCell))
        {
            Debug.LogError(
                gameObject.name +
                " comienza dentro de una pared."
            );

            enabled = false;
            return;
        }

        initialPosition = mazeGrid.CellToPosition(
            currentCell,
            ghostHeight
        );

        transform.localPosition = initialPosition;

        targetPosition = initialPosition;
        targetCell = currentCell;

        isMoving = false;
    }

    private void Update()
    {
        // No moverse si el juego esta pausado
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (isMoving)
        {
            MoveGhost();
        }
        else
        {
            ChooseNextCell();
        }
    }

    private void ChooseNextCell()
    {
        Vector2Int playerCell = player.CurrentCell;

        // Si el enemigo ya alcanzo al jugador
        if (currentCell == playerCell)
        {
            return;
        }

        Vector2Int nextCell = FindNextCellBFS(
            currentCell,
            playerCell
        );

        // Si no existe un camino valido
        if (nextCell == currentCell)
        {
            return;
        }

        targetCell = nextCell;

        targetPosition = mazeGrid.CellToPosition(
            targetCell,
            ghostHeight
        );

        // Rotacion opcional del enemigo
        if (rotateGhost)
        {
            Vector2Int direction = targetCell - currentCell;

            Vector3 lookDirection = new Vector3(
                direction.x,
                0f,
                direction.y
            );

            transform.localRotation =
                Quaternion.LookRotation(lookDirection);
        }

        isMoving = true;
    }

    private void MoveGhost()
    {
        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.localPosition,
            targetPosition
        ) < 0.001f)
        {
            transform.localPosition = targetPosition;

            currentCell = targetCell;

            isMoving = false;
        }
    }

    // Algoritmo BFS sin Dictionary
    private Vector2Int FindNextCellBFS(
        Vector2Int start,
        Vector2Int goal
    )
    {
        if (start == goal)
        {
            return start;
        }

        if (!mazeGrid.IsWalkable(start) ||
            !mazeGrid.IsWalkable(goal))
        {
            return start;
        }

        // Cola de casillas pendientes
        Queue<Vector2Int> pendingCells =
            new Queue<Vector2Int>();

        // Matriz de casillas visitadas
        bool[,] visitados = new bool[SIZE, SIZE];

        // Matriz para reconstruir el camino
        Vector2Int[,] anteriores =
            new Vector2Int[SIZE, SIZE];

        // Convertir coordenadas a indices
        int startRow = OFFSET - start.y;
        int startCol = start.x + OFFSET;

        // Agregar la posicion inicial
        pendingCells.Enqueue(start);

        visitados[startRow, startCol] = true;

        anteriores[startRow, startCol] = start;

        // Mientras existan casillas pendientes
        while (pendingCells.Count > 0)
        {
            Vector2Int cell = pendingCells.Dequeue();

            // Si encontramos al jugador
            if (cell == goal)
            {
                Vector2Int step = goal;

                int row = OFFSET - step.y;
                int col = step.x + OFFSET;

                // Reconstruir el camino hacia atras
                while (anteriores[row, col] != start)
                {
                    step = anteriores[row, col];

                    row = OFFSET - step.y;
                    col = step.x + OFFSET;
                }

                return step;
            }

            // Explorar las cuatro direcciones
            foreach (Vector2Int direction in directions)
            {
                Vector2Int neighbor = cell + direction;

                int row = OFFSET - neighbor.y;
                int col = neighbor.x + OFFSET;

                // Comprobar los limites de la matriz
                if (row < 0 || row >= SIZE ||
                    col < 0 || col >= SIZE)
                {
                    continue;
                }

                // Ignorar paredes
                if (!mazeGrid.IsWalkable(neighbor))
                {
                    continue;
                }

                // Ignorar casillas ya visitadas
                if (visitados[row, col])
                {
                    continue;
                }

                // Marcar como visitada
                visitados[row, col] = true;

                // Guardar la casilla anterior
                anteriores[row, col] = cell;

                // Agregar a la cola
                pendingCells.Enqueue(neighbor);
            }
        }

        // Si no encontramos camino, no nos movemos
        return start;
    }

    public void ResetPosition()
    {
        transform.localPosition = initialPosition;

        transform.localRotation = initialRotation;

        currentCell = mazeGrid.PositionToCell(
            initialPosition
        );

        targetCell = currentCell;

        targetPosition = initialPosition;

        isMoving = false;
    }
}
