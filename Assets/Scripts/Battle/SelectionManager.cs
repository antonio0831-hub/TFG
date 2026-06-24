using System.Collections.Generic;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    // Patrón Singleton simple: así cualquier script puede acceder con SelectionManager.Instance
    public static SelectionManager Instance;

    [Header("Unidad seleccionada actualmente (solo lectura, informativo)")]
    public UnitController selectedUnit;

    // Casillas a las que la unidad seleccionada puede moverse este turno.
    // Se recalcula cada vez que seleccionamos una unidad nueva.
    private HashSet<Vector2Int> reachableTiles = new HashSet<Vector2Int>();

    private GridSystem grid;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        grid = FindFirstObjectByType<GridSystem>();
    }

    // Llamado desde UnitController cuando el jugador hace clic en una unidad
    public void SelectUnit(UnitController unit)
    {
        selectedUnit = unit;

        int movRange = unit.cardData.mov;
        reachableTiles = Pathfinding.GetReachableTiles(grid, unit.gridPosition, movRange);

        Debug.Log($"Unidad seleccionada: {unit.cardData.unitName} en {unit.gridPosition} — puede llegar a {reachableTiles.Count} casillas (MOV {movRange})");
    }

    void Update()
    {
        // Si hay una unidad seleccionada y el jugador hace clic con el botón izquierdo...
        if (selectedUnit != null && Input.GetMouseButtonDown(0))
        {
            // Evita que el clic que seleccionó la unidad también intente moverla en el mismo frame
            if (IsPointerOverUnit()) return;

            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;

            Vector2Int targetCell = grid.WorldToGrid(mouseWorld);

            // Comprobación clave: ¿esa casilla está dentro del rango alcanzable?
            if (!reachableTiles.Contains(targetCell))
            {
                Debug.Log($"Movimiento no válido: {targetCell} está fuera del rango de movimiento ({selectedUnit.cardData.mov} casillas)");
                return;
            }

            bool moved = selectedUnit.TryMoveTo(targetCell.x, targetCell.y);

            if (moved)
            {
                Debug.Log($"{selectedUnit.cardData.unitName} se movió a {targetCell}");
                // Una vez movida, ya no puede volver a moverse este turno (de momento la deseleccionamos)
                reachableTiles.Clear();
            }
        }
    }

    // Comprueba si el clic actual ha caído sobre un Collider2D (es decir, sobre una unidad)
    private bool IsPointerOverUnit()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(mouseWorld);
        return hit != null && hit.GetComponent<UnitController>() != null;
    }

    // Lo usaremos en el Sprint 2 para dibujar el resaltado azul de las casillas alcanzables
    public HashSet<Vector2Int> GetCurrentReachableTiles()
    {
        return reachableTiles;
    }

    // Dibuja en el editor las casillas alcanzables, para verlo ya sin esperar al arte
    void OnDrawGizmos()
    {
        if (reachableTiles == null || grid == null) return;

        Gizmos.color = new Color(0.2f, 0.5f, 1f, 0.45f); // azul = alcanzable
        foreach (Vector2Int cell in reachableTiles)
        {
            Vector3 pos = grid.GridToWorld(cell.x, cell.y);
            Gizmos.DrawCube(pos, new Vector3(grid.cellSize * 0.85f, grid.cellSize * 0.85f, 0.1f));
        }
    }
}