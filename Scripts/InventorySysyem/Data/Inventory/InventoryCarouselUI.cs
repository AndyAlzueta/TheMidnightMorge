using MidnightMorgue.Core;
using MidnightMorgue.Interaction;
using MidnightMorgue.Inventory;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MidnightMorgue.UI
{
    public class InventoryCarouselUI : MonoBehaviour
    {
        [Header("Panel hijo que se oculta/muestra")]
        [SerializeField] private GameObject _carouselPanel;

        [Header("Los 5 slots visibles (arrastrar en orden 0→4)")]
        [SerializeField] private InventorySlotUI[] _slots;

        [Header("Textos del panel de info")]
        [SerializeField] private TextMeshProUGUI _itemNameText;
        [SerializeField] private TextMeshProUGUI _itemDescriptionText;
        [SerializeField] private TextMeshProUGUI _observedLabel;

        [Header("Studio 3D")]
        [SerializeField] private ItemPreviewStudio _previewStudio;

        // _isOpen es la fuente de verdad — no depender de activeSelf
        private bool _isOpen;
        private int _selectedIndex;

        private const int VisibleSlots = 5;
        private const int CenterOffset = 2;

        private List<ItemData> Items => InventorySystem.Instance.Items;

        private void Awake()
        {
            _carouselPanel.SetActive(false);
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.tabKey.wasPressedThisFrame)
            {
                if (_isOpen) Close(); else Open();
                return;
            }

            if (!_isOpen) return;

            if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
                Navigate(-1);
            else if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
                Navigate(1);

            if (kb.eKey.wasPressedThisFrame)
                UseSelectedItem();

            if (kb.escapeKey.wasPressedThisFrame)
                Close();
        }

        public void Open()
        {
            if (_isOpen) return;
            _isOpen = true;
            _selectedIndex = Mathf.Clamp(_selectedIndex, 0, Mathf.Max(0, Items.Count - 1));
            _carouselPanel.SetActive(true);
            InputLock.Lock();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Refresh();
        }

        public void Close()
        {
            if (!_isOpen) return;
            _isOpen = false;
            _carouselPanel.SetActive(false);
            for (int i = 0; i < VisibleSlots; i++)
                _previewStudio.SetItem(i, null);
            InputLock.Unlock();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Navigate(int dir)
        {
            if (Items.Count == 0) return;
            _selectedIndex = (_selectedIndex + dir + Items.Count) % Items.Count;
            Refresh();
        }

        private void UseSelectedItem()
        {
            if (Items.Count == 0 || _selectedIndex >= Items.Count) return;
            ItemData itemToUse = Items[_selectedIndex];
            bool success = InventorySystem.Instance.UseItem(itemToUse);
            if (success)
            {
                if (Items.Count == 0) _selectedIndex = 0;
                else if (_selectedIndex >= Items.Count) _selectedIndex = Items.Count - 1;
                Refresh();
            }
        }

        private void Refresh()
        {
            if (Items.Count > 0 && _selectedIndex < Items.Count)
            {
                var sel = Items[_selectedIndex];
                _itemNameText.text = sel.ItemName;
                _itemDescriptionText.text = sel.Description;
                if (_observedLabel != null) _observedLabel.text = "EXAMINANDO";
            }
            else
            {
                _itemNameText.text = "VACÍO";
                _itemDescriptionText.text = "No hay objetos.";
                if (_observedLabel != null) _observedLabel.text = "INVENTARIO";
            }

            for (int i = 0; i < VisibleSlots; i++)
            {
                int itemIdx = _selectedIndex - CenterOffset + i;
                ItemData item = (itemIdx >= 0 && itemIdx < Items.Count) ? Items[itemIdx] : null;
                _previewStudio.SetItem(i, item);
                _slots[i].SetItem(item, item != null ? _previewStudio.GetRT(i) : null);
                _slots[i].SetSelected(i == CenterOffset);
            }
        }

        public void OnArrowLeftClicked() => Navigate(-1);
        public void OnArrowRightClicked() => Navigate(1);
    }
}