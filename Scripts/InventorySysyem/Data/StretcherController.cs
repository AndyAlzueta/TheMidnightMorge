using UnityEngine;
using MidnightMorgue.Interaction;
using MidnightMorgue.Player;

namespace MidnightMorgue.Environment
{
    [RequireComponent(typeof(Rigidbody))]
    public class StretcherController : MonoBehaviour, IInteractable
    {
        [Header("Mount Settings")]
        [Tooltip("Punto central superior donde se anclará el cadáver.")]
        public Transform bodyMount;

        [Header("Push Handling")]
        [Tooltip("Transform hijo desde donde el jugador agarra la camilla.")]
        public Transform pushHandleIndicator;

        [Header("Audio Settings")]
        [Tooltip("AudioSource para las ruedas. Loop activado, Play On Awake en falso.")]
        public AudioSource wheelAudioSource;

        private Rigidbody _rb;
        private PlayerInteraction _currentPlayer;
        private bool _isBeingPushed;

        public bool HasCorpse => bodyMount != null && bodyMount.childCount > 0;

        // ── IInteractable ──────────────────────────────────────────────
        public bool CanInteract => !_isBeingPushed;

        public string GetPrompt() => "[E] Agarrar camilla y empujar";

        public void Interact(GameObject interactor)
        {
            if (_isBeingPushed) return;

            if (!interactor.TryGetComponent(out PlayerInteraction playerInteraction)) return;
            if (playerInteraction.PushedStretcher != null) return;

            _isBeingPushed = true;
            _currentPlayer = playerInteraction;
            playerInteraction.StartPushingStretcher(this);

            _rb.mass = 5f;
            _rb.linearDamping = 5f;
            _rb.angularDamping = 10f;
        }
        // ──────────────────────────────────────────────────────────────

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        public void DropStretcher()
        {
            _isBeingPushed = false;
            _currentPlayer = null;

            _rb.mass = 30f;
            _rb.linearDamping = 1f;
            _rb.angularDamping = 0.05f;

            if (wheelAudioSource != null && wheelAudioSource.isPlaying)
                wheelAudioSource.Pause();
        }

        public void ReceiveCorpse(Transform corpseTransform)
        {
            corpseTransform.SetParent(bodyMount);
            corpseTransform.localPosition = Vector3.zero;
            corpseTransform.localRotation = Quaternion.identity;

            // FIX: Si el cadáver tiene Rigidbody, lo hacemos kinematic para que no se caiga
            if (corpseTransform.TryGetComponent(out Rigidbody corpseRb))
            {
                corpseRb.isKinematic = true;
                corpseRb.useGravity = false;
            }

            // Opcional: Desactivamos sus colliders para que no generen fricción con la camilla
            foreach (var col in corpseTransform.GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }
        }

        public void FollowPlayerPhysics(Vector3 targetPosition, Quaternion playerRotation, float pushSpeed)
        {
            if (!_isBeingPushed || _currentPlayer == null) return;

            // FIX: Usamos la posición del MANILLAR como referencia, no el centro de la camilla
            Vector3 referencePoint = pushHandleIndicator != null ? pushHandleIndicator.position : transform.position;

            Vector3 direction = (targetPosition - referencePoint);
            direction.y = 0f; // Evitamos que la camilla quiera "volar" hacia la mano del player

            float distance = direction.magnitude;

            // Aplicamos la velocidad al Rigidbody principal (la camilla)
            // Pero la fuerza se calcula basada en la distancia del manillar al target
            if (distance > 0.01f)
            {
                Vector3 desiredVelocity = direction.normalized * (distance * pushSpeed);
                _rb.linearVelocity = new Vector3(desiredVelocity.x, _rb.linearVelocity.y, desiredVelocity.z);
            }
            else
            {
                _rb.linearVelocity = new Vector3(0, _rb.linearVelocity.y, 0);
            }

            if (wheelAudioSource != null)
            {
                float speed = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.z).magnitude;
                if (speed > 0.2f) { if (!wheelAudioSource.isPlaying) wheelAudioSource.Play(); }
                else { if (wheelAudioSource.isPlaying) wheelAudioSource.Pause(); }
            }

            Quaternion targetRotation = Quaternion.Euler(0f, playerRotation.eulerAngles.y, 0f);
            _rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f));
        }
    }
}