using UnityEngine;
using UnityEngine.InputSystem;
using MidnightMorgue.Environment;
using MidnightMorgue.Interaction;
using MidnightMorgue.Core;          // InputLock

namespace MidnightMorgue.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Raycast")]
        [SerializeField] private Camera _camera;
        [SerializeField] private float _interactRange = 2.5f;
        [SerializeField] private LayerMask _interactLayers;

        [Header("Empuje de camilla")]
        [SerializeField] private Transform _stretcherTargetPoint;
        [SerializeField] private float _pushSpeed = 8f;

        [Header("UI")]
        [SerializeField] private TMPro.TMP_Text _promptText;

        public StretcherController PushedStretcher { get; private set; }

        private IInteractable _currentTarget;
        private Collider _playerCollider;
        private InPlaceInteractable _currentHoldTarget;

        private void Awake()
        {
            if (_camera == null) _camera = Camera.main;
            _playerCollider = GetComponent<Collider>();
        }

        private void Update()
        {
            // Si el input está bloqueado (inventario, cinemática...) solo limpiamos el prompt
            if (InputLock.IsLocked)
            {
                ClearTarget();
                return;
            }

            if (PushedStretcher == null)
                ScanForInteractable();
            else
                UpdateStretcherPrompt();
        }

        private void FixedUpdate()
        {
            if (InputLock.IsLocked) return;

            if (PushedStretcher != null)
                PushedStretcher.FollowPlayerPhysics(
                    _stretcherTargetPoint.position,
                    transform.rotation,
                    _pushSpeed);
        }

        // ── Input callback ────────────────────────────────────────────
        public void OnInteract(InputAction.CallbackContext context)
        {
            // Bloquea E durante inventario o cualquier otra pantalla
            if (InputLock.IsLocked) return;

            if (PushedStretcher != null)
            {
                if (context.performed) StopPushingStretcher();
                return;
            }

            if (_currentTarget is InPlaceInteractable holdable && holdable.RequireHold)
            {
                if (context.started) { _currentHoldTarget = holdable; holdable.StartHold(gameObject); }
                if (context.canceled) { _currentHoldTarget?.CancelHold(); _currentHoldTarget = null; }
                return;
            }

            if (context.performed) _currentTarget?.Interact(gameObject);
        }

        // ── Camilla ───────────────────────────────────────────────────
        public void StartPushingStretcher(StretcherController stretcher)
        {
            PushedStretcher = stretcher;
            Physics.IgnoreCollision(_playerCollider, stretcher.GetComponent<Collider>(), true);
            ClearTarget();
        }

        private void StopPushingStretcher()
        {
            Physics.IgnoreCollision(_playerCollider, PushedStretcher.GetComponent<Collider>(), false);
            PushedStretcher.DropStretcher();
            PushedStretcher = null;
            if (_promptText != null) _promptText.enabled = false;
        }

        // ── Scan ──────────────────────────────────────────────────────
        private void ScanForInteractable()
        {
            Ray ray = new(_camera.transform.position, _camera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, _interactRange, _interactLayers))
            {
                if (hit.collider.TryGetComponent(out IInteractable interactable) &&
                    interactable.CanInteract)
                {
                    SetTarget(interactable);
                    return;
                }
            }
            ClearTarget();
        }

        private void SetTarget(IInteractable target)
        {
            _currentTarget = target;
            if (_promptText != null)
            {
                _promptText.text = target.GetPrompt();
                _promptText.enabled = true;
            }
        }

        private void ClearTarget()
        {
            _currentHoldTarget?.CancelHold();
            _currentHoldTarget = null;
            _currentTarget = null;
            if (_promptText != null) _promptText.enabled = false;
        }

        private void UpdateStretcherPrompt()
        {
            if (_promptText == null) return;
            _promptText.text = "[E] Soltar camilla";
            _promptText.enabled = true;
        }
    }
}