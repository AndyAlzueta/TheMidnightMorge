using UnityEngine;

namespace MidnightMorgue.Inventory
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "MidnightMorgue/ItemData")]
    public class ItemData : ScriptableObject
    {
        [Header("Identificación")]
        public string ItemName;
        [TextArea(2, 4)] public string Description;

        [Header("Icono 2D (Fallback)")]
        public Sprite Icon;

        [Header("Uso")]
        public bool IsUsable; // ← Esta es la línea que faltaba y daba error

        [Header("Preview 3D — Carrusel")]
        public GameObject PreviewPrefab;

        [Range(0.01f, 10f)]
        public float PreviewScale = 1f;

        [Tooltip("Rotación inicial (X, Y, Z). Prueba X: 45 para que las tabletas no se vean de canto.")]
        public Vector3 PreviewRotationOffset;
    }
}