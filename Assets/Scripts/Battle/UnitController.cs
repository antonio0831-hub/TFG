using UnityEngine;

public class UnitController : MonoBehaviour
{
    [Header("Datos de la carta (asignar en el Inspector)")]
    public UnitCardSO cardData;

    [Header("Estado actual en partida")]
    public int currentHp;
    public Vector2Int gridPosition; // en qué casilla (x,y) está esta unidad

    [Header("Estado del turno (lo usaremos en el Sprint 2)")]
    public bool hasMoved = false;
    public bool hasAttacked = false;

    // Referencia al tablero. La asignamos automáticamente al iniciar.
    private GridSystem grid;

    void Start()
    {
        // Busca el GridSystem que hay en la escena (solo hay uno, el tablero)
        grid = FindFirstObjectByType<GridSystem>();

        // Inicializa el HP actual al máximo de la carta
        if (cardData != null)
        {
            currentHp = cardData.maxHp;
        }

        // Coloca la unidad visualmente en su casilla inicial
        SnapToGrid();
    }

    // Coloca la unidad en la posición exacta del mundo que corresponde a su gridPosition
    public void SnapToGrid()
    {
        if (grid == null) return;

        transform.position = grid.GridToWorld(gridPosition.x, gridPosition.y);

        // Marca la casilla como ocupada por esta unidad
        Tile tile = grid.GetTile(gridPosition.x, gridPosition.y);
        if (tile != null)
        {
            tile.occupiedBy = this;
        }
    }

    // Mueve la unidad a una nueva casilla, si está libre y dentro del tablero
    public bool TryMoveTo(int newX, int newY)
    {
        if (grid == null) return false;
        if (!grid.IsInsideGrid(newX, newY)) return false;

        Tile destinationTile = grid.GetTile(newX, newY);
        if (destinationTile == null || !destinationTile.IsFree()) return false;

        // Libera la casilla vieja
        Tile oldTile = grid.GetTile(gridPosition.x, gridPosition.y);
        if (oldTile != null) oldTile.occupiedBy = null;

        // Ocupa la casilla nueva
        gridPosition = new Vector2Int(newX, newY);
        destinationTile.occupiedBy = this;

        // Actualiza la posición visual
        transform.position = grid.GridToWorld(newX, newY);

        hasMoved = true;
        return true;
    }

    // Detecta si el jugador ha hecho clic sobre esta unidad (necesita un Collider2D en el GameObject)
    void OnMouseDown()
    {
        Debug.Log("CLIC DETECTADO sobre la unidad: " + (cardData != null ? cardData.unitName : "(sin cardData)"));
        SelectionManager.Instance.SelectUnit(this);
    }

    // Dibuja el nombre y HP encima de la unidad en el editor, solo para depuración visual
    void OnDrawGizmos()
    {
        if (cardData == null) return;

#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 0.6f,
            $"{cardData.unitName}\nHP: {currentHp}/{cardData.maxHp}"
        );
#endif
    }
}