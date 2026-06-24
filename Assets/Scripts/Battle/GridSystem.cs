using System.Collections.Generic;
using UnityEngine;

// Representa una sola casilla del tablero
[System.Serializable]
public class Tile
{
    public int x;
    public int y;
    public bool isObstacle = false;
    public UnitController occupiedBy = null; // qué unidad está aquí (null = vacía)

    public Tile(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public bool IsFree()
    {
        return !isObstacle && occupiedBy == null;
    }
}

// El tablero completo. De momento es un MonoBehaviour simple que vive en la escena.
public class GridSystem : MonoBehaviour
{
    [Header("Tamaño del tablero")]
    public int width = 8;
    public int height = 6;

    [Header("Tamaño visual de cada casilla (en unidades de Unity)")]
    public float cellSize = 1f;

    [Header("Obstáculos (rellena aquí las casillas bloqueadas, ej: 3,2)")]
    public List<Vector2Int> obstaclePositions = new List<Vector2Int>();

    // La matriz de casillas. Se rellena en Awake().
    private Tile[,] tiles;

    void Awake()
    {
        GenerateEmptyGrid();
        ApplyObstacles();
    }

    // Marca como obstáculo cada posición indicada en obstaclePositions
    void ApplyObstacles()
    {
        foreach (Vector2Int pos in obstaclePositions)
        {
            Tile tile = GetTile(pos.x, pos.y);
            if (tile != null)
            {
                tile.isObstacle = true;
            }
        }
    }

    // Crea el tablero vacío: todas las casillas libres, sin obstáculos.
    // Más adelante esto lo sustituiremos por BattlefieldGenerator.cs
    void GenerateEmptyGrid()
    {
        tiles = new Tile[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                tiles[x, y] = new Tile(x, y);
            }
        }
    }

    // Convierte una posición de casilla (x,y) a una posición real en el mundo de Unity
    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3(x * cellSize, y * cellSize, 0f) + transform.position;
    }

    // Convierte una posición del mundo a la casilla más cercana (útil para detectar clics)
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 local = worldPos - transform.position;
        int x = Mathf.RoundToInt(local.x / cellSize);
        int y = Mathf.RoundToInt(local.y / cellSize);
        return new Vector2Int(x, y);
    }

    // Comprueba si una coordenada está dentro de los límites del tablero
    public bool IsInsideGrid(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    // Devuelve la casilla en (x,y), o null si está fuera del tablero
    public Tile GetTile(int x, int y)
    {
        if (!IsInsideGrid(x, y)) return null;
        return tiles[x, y];
    }

    // Dibuja el tablero en el editor de Unity aunque no haya arte todavía.
    // Esto SOLO se ve en la ventana de Scene, no en el juego compilado.
    void OnDrawGizmos()
    {
        // Si todavía no se ha generado (ej. estás en el editor sin haber dado Play),
        // dibujamos un tablero "fantasma" usando width/height directamente.
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = GridToWorld(x, y);

                bool occupied = false;
                bool obstacle = false;

                if (tiles != null)
                {
                    Tile t = tiles[x, y];
                    occupied = t.occupiedBy != null;
                    obstacle = t.isObstacle;
                }

                if (obstacle)
                    Gizmos.color = new Color(0.4f, 0.4f, 0.4f, 0.6f); // gris = obstáculo
                else if (occupied)
                    Gizmos.color = new Color(0.9f, 0.6f, 0.2f, 0.4f); // naranja = ocupada
                else
                    Gizmos.color = new Color(0.3f, 0.8f, 0.4f, 0.25f); // verde = libre

                Gizmos.DrawCube(pos, new Vector3(cellSize * 0.9f, cellSize * 0.9f, 0.1f));

                Gizmos.color = new Color(1f, 1f, 1f, 0.4f);
                Gizmos.DrawWireCube(pos, new Vector3(cellSize, cellSize, 0.1f));
            }
        }
    }
}