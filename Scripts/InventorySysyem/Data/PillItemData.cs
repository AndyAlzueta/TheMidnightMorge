using UnityEngine;
using MidnightMorgue.Inventory;

namespace MidnightMorgue.Interaction
{
    public enum PillType { Haloperidol, Diazepam }

    [CreateAssetMenu(fileName = "NewPill", menuName = "MidnightMorgue/Pill Item Data")]
    public class PillItemData : ItemData
    {
        [Header("Pastilla")]
        [field: SerializeField] public PillType Type { get; private set; }
        [field: SerializeField] public float RecoveryAmount { get; private set; } = 30f;
        [field: SerializeField] public float BufferDuration { get; private set; } = 20f;
    }
}