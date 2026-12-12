using UnityEngine;
public class MazeGrid : MonoBehaviour
{
    private readonly string[] maze =
    {
        "###########",
        "#.........#",
        "#.##.#.##.#",
        "#.........#",
        "#.#.###.#.#",
        "#.........#",
        "#.#.###.#.#",
        "#.........#",
        "#.##.#.##.#",
        "#.........#",
        "###########"
    };
    public bool IsWalkable(Vector2Int cell)
    {
        int column = cell.x + 5;
        int row = 5 - cell.y;

        if (row < 0 || row >= maze.Length)
            return false;

        if (column < 0 || column >= maze[row].Length)
            return false;

        return maze[row][column] != '#';
    }

    public Vector3 CellToPosition(Vector2Int cell, float height)
    {
        return new Vector3(cell.x, height, cell.y);
    }

    public Vector2Int PositionToCell(Vector3 position)
    {
        return new Vector2Int(
            Mathf.RoundToInt(position.x),
            Mathf.RoundToInt(position.z)
        );
    }
}
