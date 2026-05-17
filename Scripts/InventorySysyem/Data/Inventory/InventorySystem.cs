using System;
using System.Collections.Generic;
using UnityEngine;
using MidnightMorgue.Core;
using MidnightMorgue.Inventory;   // ← ItemData, PillItemData viven acá ahora

namespace MidnightMorgue.Interaction
{
    public class InventorySystem : MonoBehaviour
    {
        public static InventorySystem Instance { get; private set; }

        public const int MaxSlots = 10;

        private readonly List<ItemData> _items = new(MaxSlots);

        public List<ItemData> Items => _items;           // carrusel necesita List<T>
        public IReadOnlyList<ItemData> ReadOnlyItems => _items;
        public int Count => _items.Count;

        public event Action<ItemData> OnItemAdded;
        public event Action<ItemData, int> OnItemRemoved;
        public event Action<ItemData> OnItemUsed;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public bool TryAdd(ItemData item)
        {
            if (item == null || _items.Count >= MaxSlots) return false;
            _items.Add(item);
            OnItemAdded?.Invoke(item);
            return true;
        }

        public bool TryRemove(ItemData item)
        {
            int index = _items.IndexOf(item);
            if (index < 0) return false;
            _items.RemoveAt(index);
            OnItemRemoved?.Invoke(item, index);
            return true;
        }

        // Overload por índice — lo usa InventoryCarouselUI
        public bool UseItem(int index)
        {
            if (index < 0 || index >= _items.Count) return false;
            return UseItem(_items[index]);
        }

        public bool UseItem(ItemData item)
        {
            if (item == null || !item.IsUsable) return false;
            if (!_items.Contains(item)) return false;

            if (item is PillItemData pill)
                ApplyPill(pill);

            OnItemUsed?.Invoke(item);
            TryRemove(item);
            return true;
        }

        private void ApplyPill(PillItemData pill)
        {
            if (SanitySystem.Instance == null) return;
            if (pill.Type == PillType.Haloperidol)
                SanitySystem.Instance.UseHaloperidol(pill.RecoveryAmount);
            else
                SanitySystem.Instance.UseDiazepam(pill.BufferDuration);
        }

        public bool Contains(ItemData item) => _items.Contains(item);
    }
}