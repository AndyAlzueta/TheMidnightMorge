using UnityEngine;
using MidnightMorgue.Inventory;
using MidnightMorgue.Objectives;

namespace MidnightMorgue.Interaction
{
    /// <summary>
    /// Objeto recolectable. Al pickupearlo notifica al ObjectiveSystem
    /// si tiene un _objectiveID asignado.
    /// </summary>
    public class PickupInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData _itemData;
        [SerializeField] private string _promptText = "Recoger";

        [Header("Objetivo que completa al recoger (opcional)")]
        [Tooltip("ID del ObjectiveData SO. Dejá vacío si recoger este ítem no completa ningún objetivo.")]
        [SerializeField] private string _objectiveID;

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _pickupClip;

        // ── IInteractable ──────────────────────────────────────────────
        public bool CanInteract =>
            _itemData != null &&
            InventorySystem.Instance != null &&
            InventorySystem.Instance.Count < InventorySystem.MaxSlots;

        public string GetPrompt() => $"{_promptText}: {_itemData?.ItemName}";

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            if (!InventorySystem.Instance.TryAdd(_itemData)) return;

            if (_audioSource != null && _pickupClip != null)
                _audioSource.PlayOneShot(_pickupClip);

            // Notificar al ObjectiveSystem si corresponde
            if (!string.IsNullOrEmpty(_objectiveID) && ObjectiveSystem.Instance != null)
                ObjectiveSystem.Instance.TryCompleteObjective(_objectiveID);

            gameObject.SetActive(false);
        }
    }
}