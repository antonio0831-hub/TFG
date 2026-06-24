using System.Collections.Generic;
using UnityEngine;

public static class Pathfinding
{
    // Direcciones de movimiento: arriba, abajo, izquierda, derecha (sin diagonales por ahora)
    private static readonly Vector2Int[] directions = new Vector2Int[]
    {
        new Vector2Int(0, 1),
        new Vector2Int(0, -1),
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0)
    };

    // Devuelve el conjunto de casillas (x,y) a las que una unidad puede llegar
    // desde 'start', con un máximo de 'movRange' pasos, usando BFS.
    // No atraviesa obstáculos ni casillas ocupadas por otras unidades.
    public static HashSet<Vector2Int> GetReachableTiles(GridSystem grid, Vector2Int start, int movRange)
    {
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        HashSet<Vector2Int> reachable = new HashSet<Vector2Int>();

        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        Dictionary<Vector2Int, int> distanceFromStart = new Dictionary<Vector2Int, int>();

        frontier.Enqueue(start);
        visited.Add(start);
        distanceFromStart[start] = 0;

        while (frontier.Count > 0)
        {
            Vector2Int current = frontier.Dequeue();
            int currentDistance = distanceFromStart[current];

            // Si ya hemos gastado todo el movimiento, no exploramos más desde aquí
            if (currentDistance >= movRange) continue;

            foreach (Vector2Int dir in directions)
            {
                Vector2Int next = current + dir;

                if (visited.Contains(next)) continue;
                if (!grid.IsInsideGrid(next.x, next.y)) continue;

                Tile tile = grid.GetTile(next.x, next.y);
                if (tile == null) continue;
                if (tile.isObstacle) continue;
                if (tile.occupiedBy != null) continue; // no se puede pasar por encima de otra unidad

                visited.Add(next);
                distanceFromStart[next] = currentDistance + 1;
                reachable.Add(next);
                frontier.Enqueue(next);
            }
        }

        return reachable;
    }

    // Distancia Manhattan entre dos casillas. La usaremos en el Sprint 2 para calcular rango de ataque.
    public static int ManhattanDistance(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}