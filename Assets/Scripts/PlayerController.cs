
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
public class PlayerController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MazeGrid mazeGrid;

    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 4f;

    [SerializeField] private bool rotatePlayer = false;

    private Vector2Int currentCell;
    private Vector2Int targetCell;

    private Vector2Int currentDirection;
    private Vector2Int nextDirection;

    private Vector3 targetPosition;
    private Vector3 initialPosition;

    private float playerHeight;
    private bool isMoving;

    public Vector2Int CurrentCell => currentCell;

    private void Start()
    {
        if (mazeGrid == null)
        {
            Debug.LogError("Falta asignar MazeGrid.");
            enabled = false;
            return;
        }

        initialPosition = transform.localPosition;
        playerHeight = initialPosition.y;

        currentCell = mazeGrid.PositionToCell(
            initialPosition
        );

        if (!mazeGrid.IsWalkable(currentCell))
        {
            Debug.LogError(
                "Player comienza dentro de una pared."
            );

            enabled = false;
            return;
        }

        transform.localPosition =
            mazeGrid.CellToPosition(
                currentCell, playerHeight
            );

        initialPosition = transform.localPosition;
        targetPosition = initialPosition;
        targetCell = currentCell;

        currentDirection = Vector2Int.zero;
        nextDirection = Vector2Int.zero;

        isMoving = false;
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        ReadKeyboard();

        if (isMoving)
        {
            MovePlayer();
        }
        else
        {
            ChooseNextCell();
        }
    }
    private void ReadKeyboard()
    {
#if ENABLE_INPUT_SYSTEM

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.upArrowKey.wasPressedThisFrame)
            MoveUp();

        if (keyboard.downArrowKey.wasPressedThisFrame)
            MoveDown();

        if (keyboard.leftArrowKey.wasPressedThisFrame)
            MoveLeft();

        if (keyboard.rightArrowKey.wasPressedThisFrame)
            MoveRight();

#elif ENABLE_LEGACY_INPUT_MANAGER

        if (Input.GetKeyDown(KeyCode.UpArrow))
            MoveUp();

        if (Input.GetKeyDown(KeyCode.DownArrow))
            MoveDown();

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            MoveLeft();

        if (Input.GetKeyDown(KeyCode.RightArrow))
            MoveRight();

#endif
    }

    private void ChooseNextCell()
    {
        if (nextDirection != Vector2Int.zero &&
            mazeGrid.IsWalkable(
                currentCell + nextDirection))
        {
            currentDirection = nextDirection;
        }

        if (currentDirection == Vector2Int.zero)
            return;

        Vector2Int nextCell =
            currentCell + currentDirection;

        if (!mazeGrid.IsWalkable(nextCell))
        {
            currentDirection = Vector2Int.zero;
            return;
        }

        targetCell = nextCell;

        targetPosition = mazeGrid.CellToPosition(
            targetCell, playerHeight
        );

        if (rotatePlayer)
        {
            Vector3 direction = new Vector3(
                currentDirection.x,
                0f,
                currentDirection.y
            );

            transform.localRotation =
                Quaternion.LookRotation(direction);
        }

        isMoving = true;
    }

    private void MovePlayer()
    {
        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(
            transform.localPosition,
            targetPosition) < 0.001f)
        {
            transform.localPosition = targetPosition;

            currentCell = targetCell;
            isMoving = false;
        }
    }

    public void MoveUp()
    {
        if (Time.timeScale > 0f)
            nextDirection = new Vector2Int(0, 1);
    }

    public void MoveDown()
    {
        if (Time.timeScale > 0f)
            nextDirection = new Vector2Int(0, -1);
    }

    public void MoveLeft()
    {
        if (Time.timeScale > 0f)
            nextDirection = new Vector2Int(-1, 0);
    }

    public void MoveRight()
    {
        if (Time.timeScale > 0f)
            nextDirection = new Vector2Int(1, 0);
    }

    public void ResetPosition()
    {
        transform.localPosition = initialPosition;
        transform.localRotation = Quaternion.identity;

        currentCell = mazeGrid.PositionToCell(
            initialPosition
        );

        targetCell = currentCell;
        targetPosition = initialPosition;

        currentDirection = Vector2Int.zero;
        nextDirection = Vector2Int.zero;

        isMoving = false;
    }
}
