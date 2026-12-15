using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public float cellSize = 2f;
    public float wallHeight = 0.6f;

    public Material wallMaterial;
    public Material floorMaterial;

    private string[] maze =
    {
        "#############",
        "#S....#.....#",
        "#.###.#.###.#",
        "#...#...#...#",
        "###.#####.#.#",
        "#...#.....#.#",
        "#.###.#####.#",
        "#.....#.....#",
        "#.#####.###.#",
        "#.........#E#",
        "#############"
    };

    void Start()
    {
        GenerateMaze();
    }

    void GenerateMaze()
    {
        int rows = maze.Length;
        int columns = maze[0].Length;

        GameObject floor = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        floor.name = "Floor";
        floor.transform.SetParent(transform);

        floor.transform.position = new Vector3(
            (columns - 1) * cellSize / 2f,
            -0.25f,
            (rows - 1) * cellSize / 2f
        );

        floor.transform.localScale = new Vector3(
            columns * cellSize,
            0.5f,
            rows * cellSize
        );

        floor.GetComponent<Renderer>().sharedMaterial =
            floorMaterial;

        for (int z = 0; z < rows; z++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (maze[z][x] == '#')
                {
                    GameObject wall = GameObject.CreatePrimitive(
                        PrimitiveType.Cube
                    );

                    wall.name = "Wall";
                    wall.transform.SetParent(transform);

                    wall.transform.position = new Vector3(
                        x * cellSize,
                        wallHeight / 2f,
                        z * cellSize
                    );

                    wall.transform.localScale = new Vector3(
                        cellSize,
                        wallHeight,
                        cellSize
                    );

                    wall.GetComponent<Renderer>().sharedMaterial =
                        wallMaterial;
                }
            }
        }
    }
}