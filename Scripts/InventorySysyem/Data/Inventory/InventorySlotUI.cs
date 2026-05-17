using MidnightMorgue.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace MidnightMorgue.UI
{
    public class InventorySlotUI : MonoBehaviour
    {
        [SerializeField] private RawImage _previewImage;
        [SerializeField] private GameObject _emptySlotVisual;
        [SerializeField] private GameObject _selectedHighlight;

        public void SetItem(ItemData item, RenderTexture rt)
        {
            bool hasItem = (item != null && rt != null);

            if (_previewImage != null)
            {
                _previewImage.texture = hasItem ? rt : null;
                _previewImage.gameObject.SetActive(hasItem);
            }

            if (_emptySlotVisual != null)
                _emptySlotVisual.SetActive(!hasItem);
        }

        public void SetSelected(bool selected)
        {
            if (_selectedHighlight != null)
                _selectedHighlight.SetActive(selected);
        }
    }
}