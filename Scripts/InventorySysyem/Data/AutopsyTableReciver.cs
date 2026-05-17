using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace MidnightMorgue.Environment
{
    /// <summary>
    /// Zona de recepción de la mesa de autopsias.
    /// Cuando la camilla (con cadáver) entra al trigger, transfiere
    /// el cadáver a la mesa y habilita el InPlaceInteractable de la autopsia.
    ///
    /// ═══════════════════════════════════════
    ///  SETUP EN UNITY
    /// ═══════════════════════════════════════
    ///  1. Agregar este script a un GO con Collider (Is Trigger = true)
    ///     alrededor de la mesa de autopsias.
    ///  2. _autopsyMount       → Transform hijo de la mesa donde queda el cadáver.
    ///  3. _autopsyInteractable → el InPlaceInteractable de la autopsia
    ///                            (tiene _startDisabled = true en el Inspector).
    ///  4. _transferDuration   → segundos del lerp suave de traslado (0 = instantáneo).
    ///
    ///  CÓMO FUNCIONA:
    ///  - El trigger detecta el Rigidbody de la camilla (no al jugador).
    ///  - Verifica que StretcherController.HasCorpse == true.
    ///  - Transfiere el cadáver con un lerp suave al _autopsyMount.
    ///  - Llama InPlaceInteractable.Enable() para habilitar la autopsia.
    ///  - Se ejecuta una sola vez.
    /// ═══════════════════════════════════════
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class AutopsyTableReceiver : MonoBehaviour
    {
        [Header("Mesa de autopsias")]
        [Tooltip("Punto donde queda el cadáver sobre la mesa.")]
        [SerializeField] private Transform _autopsyMount;

        [Tooltip("El InPlaceInteractable de la autopsia (startDisabled = true).")]
        [SerializeField] private MidnightMorgue.Interaction.InPlaceInteractable _autopsyInteractable;

        [Header("Traslado del cadáver")]
        [Tooltip("Duración del lerp suave. 0 = instantáneo.")]
        [SerializeField] private float _transferDuration = 0.8f;

        [Header("Evento opcional al recibir el cadáver")]
        public UnityEvent OnCorpseReceived;

        // ── Estado ─────────────────────────────────────────────────────
        private bool _received;

        // ── Lifecycle ──────────────────────────────────────────────────
        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        // ── Trigger ────────────────────────────────────────────────────
        // Detectamos el Rigidbody de la camilla, no el tag del jugador.
        // La camilla tiene Rigidbody y StretcherController.
        private void OnTriggerEnter(Collider other)
        {
            if (_received) return;

            // ¿Es la camilla?
            if (!other.TryGetComponent(out StretcherController stretcher)) return;

            // ¿Tiene cadáver?
            if (!stretcher.HasCorpse) return;

            _received = true;
            StartCoroutine(TransferCorpse(stretcher));
        }

        // ── Interno ────────────────────────────────────────────────────
        private IEnumerator TransferCorpse(StretcherController stretcher)
        {
            // El cadáver es el primer hijo del bodyMount
            Transform corpse = stretcher.bodyMount.GetChild(0);
            if (corpse == null) yield break;

            // Desparentar de la camilla para poder moverlo libremente
            corpse.SetParent(null);

            if (_transferDuration <= 0f)
            {
                // Instantáneo
                PlaceCorpse(corpse);
            }
            else
            {
                // Lerp suave hacia la mesa
                Vector3 startPos = corpse.position;
                Quaternion startRot = corpse.rotation;
                float elapsed = 0f;

                while (elapsed < _transferDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, elapsed / _transferDuration);
                    corpse.position = Vector3.Lerp(startPos, _autopsyMount.position, t);
                    corpse.rotation = Quaternion.Slerp(startRot, _autopsyMount.rotation, t);
                    yield return null;
                }

                PlaceCorpse(corpse);
            }

            // Habilitar la autopsia
            if (_autopsyInteractable != null)
                _autopsyInteractable.Enable();

            OnCorpseReceived?.Invoke();
            Debug.Log("AutopsyTableReceiver: cadáver recibido — autopsia habilitada.");
        }

        private void PlaceCorpse(Transform corpse)
        {
            corpse.SetParent(_autopsyMount);
            corpse.localPosition = Vector3.zero;
            corpse.localRotation = Quaternion.identity;
        }
    }
}