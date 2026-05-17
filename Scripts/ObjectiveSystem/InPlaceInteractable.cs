using MidnightMorgue.Core;
using MidnightMorgue.Inventory;
using MidnightMorgue.Objectives;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace MidnightMorgue.Interaction
{
    /// <summary>
    /// Interactable que se usa sin moverse del lugar.
    /// Soporta interacción instantánea o con hold (mantener E).
    ///
    /// NOVEDADES respecto a la versión anterior:
    ///  • _requiredItem     → bloquea la interacción si el ítem no está en el inventario.
    ///  • _objectiveID      → notifica al ObjectiveSystem al completarse.
    ///  • _startDisabled    → empieza bloqueado hasta que algo llame Enable()
    ///                        (útil para la mesa de autopsias: se habilita
    ///                         solo cuando el cadáver llega desde la camilla).
    ///  • GetPrompt()       → devuelve mensaje de ítem faltante si corresponde.
    /// </summary>
    public class InPlaceInteractable : MonoBehaviour, IInteractable
    {
        [Header("Prompt")]
        [SerializeField] private string _promptText = "Examinar";
        [SerializeField] private bool _oneShot = true;

        [Header("Hold (dejar en 0 para interacción instantánea)")]
        [SerializeField] private float _holdDuration = 0f;
        [SerializeField] private string _holdPromptText = "Mantener E...";

        [Header("Ítem requerido (opcional)")]
        [Tooltip("Si está asignado, el jugador necesita este ítem para interactuar.")]
        [SerializeField] private ItemData _requiredItem;
        [SerializeField] private string _missingItemPrompt = "Necesito {0} para esto.";

        [Header("Objetivo que completa (opcional)")]
        [Tooltip("ID del ObjectiveData SO. Dejá vacío si no completa ningún objetivo.")]
        [SerializeField] private string _objectiveID;

   

        [Header("Empezar deshabilitado")]
        [Tooltip("Si está marcado, el interactable empieza bloqueado.\n" +
                 "Llamá Enable() desde código o desde un UnityEvent para habilitarlo.")]
        [SerializeField] private bool _startDisabled;

        [Header("Sonido (opcional)")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _interactClip;
        [SerializeField] private AudioClip _holdLoopClip;
        [SerializeField] private AudioClip _cancelClip;

        [Header("Eventos")]
        [SerializeField] private UnityEvent _onInteract;
        [SerializeField] private UnityEvent<float> _onHoldProgress;

        // ── Estado ─────────────────────────────────────────────────────
        private bool _used;
        private bool _disabled;      // controlado por _startDisabled / Enable()
        private bool _isHolding;
        private Coroutine _holdCoroutine;

        // ── IInteractable ──────────────────────────────────────────────
        public bool RequireHold => _holdDuration > 0f;

        public bool CanInteract
        {
            get
            {
                if (_disabled) return false;
                if (_oneShot && _used) return false;
                return true;
            }
        }

        public string GetPrompt()
        {
            // Si falta el ítem requerido, mostrar aviso en lugar del prompt normal
            if (_requiredItem != null && !HasRequiredItem())
                return string.Format(_missingItemPrompt, _requiredItem.ItemName);

            return RequireHold ? _holdPromptText : _promptText;
        }

        // ── Lifecycle ──────────────────────────────────────────────────
        private void Awake()
        {
            _disabled = _startDisabled;
        }

        // ── API pública ────────────────────────────────────────────────

        /// <summary>Habilita el interactable (p.ej. cuando el cadáver llega a la mesa).</summary>
        public void Enable()
        {
            _disabled = false;
            _used = false;
        }

        /// <summary>Deshabilita el interactable por código.</summary>
        public void Disable() => _disabled = true;

        // ── IInteractable impl ─────────────────────────────────────────
        public void Interact(GameObject interactor)
        {
            if (!CanInteract || RequireHold) return;
            if (!CheckRequiredItem()) return;
            Complete();
        }

        public void StartHold(GameObject interactor)
        {
            if (!CanInteract || !RequireHold || _isHolding) return;
            if (!CheckRequiredItem()) return;
            _holdCoroutine = StartCoroutine(HoldCoroutine());
        }

        public void CancelHold()
        {
            if (_holdCoroutine != null) StopCoroutine(_holdCoroutine);
            _isHolding = false;
            _onHoldProgress?.Invoke(0f);
            PlayClip(_cancelClip);
            if (_audioSource != null) _audioSource.Stop();
        }

        // ── Interno ────────────────────────────────────────────────────
        private bool HasRequiredItem()
        {
            if (_requiredItem == null) return true;
            if (InventorySystem.Instance == null) return false;
            return InventorySystem.Instance.Contains(_requiredItem);
        }

        /// <summary>
        /// Verifica el ítem requerido. Si no está, no hace nada
        /// (el prompt ya muestra el aviso — no hay que spammear logs).
        /// </summary>
        private bool CheckRequiredItem()
        {
            return HasRequiredItem();
        }

        private IEnumerator HoldCoroutine()
        {
            _isHolding = true;
            float elapsed = 0f;
            PlayLoopClip(_holdLoopClip);

            while (elapsed < _holdDuration)
            {
                elapsed += Time.deltaTime;
                _onHoldProgress?.Invoke(elapsed / _holdDuration);
                yield return null;
            }

            if (_audioSource != null) _audioSource.Stop();
            _isHolding = false;
            Complete();
        }

        private void Complete()
        {
            _used = true;
            _onHoldProgress?.Invoke(1f);
            PlayClip(_interactClip);
            _onInteract?.Invoke();

            // Ahora la comunicación es lineal: Interactuable -> Objetivo -> Stage
            if (!string.IsNullOrEmpty(_objectiveID) && ObjectiveSystem.Instance != null)
            {
                ObjectiveSystem.Instance.TryCompleteObjective(_objectiveID);
            }
        }

        private void PlayClip(AudioClip clip)
        {
            if (_audioSource == null || clip == null) return;
            _audioSource.PlayOneShot(clip);
        }

        private void PlayLoopClip(AudioClip clip)
        {
            if (_audioSource == null || clip == null) return;
            _audioSource.clip = clip;
            _audioSource.loop = true;
            _audioSource.Play();
        }
    }
}