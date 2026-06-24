using UnityEngine;

[CreateAssetMenu(fileName = "NewUnitCard", menuName = "Unidades/Unit Card")]
public class UnitCardSO : ScriptableObject
{
    [Header("Identidad")]
    public string unitName = "Nueva Unidad";
    public Sprite icon; // lo rellenaremos más adelante, de momento puede estar vacío

    [Header("Estadísticas Base")]
    public int maxHp = 50;
    public int atk = 20;
    public int def = 10;
    public int mov = 2;   // casillas que puede moverse por turno
    public int range = 1; // casillas de alcance de ataque (1 = cuerpo a cuerpo)

    [Header("Info (solo para ti, no afecta al juego)")]
    [TextArea]
    public string description = "";


}