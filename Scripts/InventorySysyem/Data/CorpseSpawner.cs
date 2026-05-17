using UnityEngine;

namespace MidnightMorgue.Environment
{
    /// <summary>
    /// Zona de spawn del cadáver. Cuando el jugador entra al trigger,
    /// instancia el prefab del cadáver sobre la camilla asignada.
    ///
    /// ═══════════════════════════════════════
    ///  SETUP EN UNITY
    /// ═══════════════════════════════════════
    ///  1. Agregar este script a un GO con Collider (Is Trigger = true).
    ///     Posicionarlo en el pasillo/entrada donde aparece la camilla.
    ///  2. _corpsePrefab     → el prefab del cadáver (modelo 3D).
    ///  3. _targetStretcher  → la StretcherController donde se monta.
    ///  4. Se ejecuta una sola vez (_oneShot = true por defecto).
    ///
    ///  El cadáver se instancia usando StretcherController.ReceiveCorpse(),
    ///  que ya centra y parentea correctamente el modelo al bodyMount.
    /// ═══════════════════════════════════════
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CorpseSpawner : MonoBehaviour
    {
        [Header("Cadáver")]
        [SerializeField] private GameObject _corpsePrefab;
        [SerializeField] private StretcherController _targetStretcher;

        [Header("Comportamiento")]
        [SerializeField] private bool _oneShot = true;

        // ── Estado ─────────────────────────────────────────────────────
        private bool _spawned;

        // ── Lifecycle ──────────────────────────────────────────────────
        private void Awake()
        {
            // Asegurarse de que el collider sea trigger
            var col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        // ── Trigger ────────────────────────────────────────────────────
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            if (_oneShot && _spawned) return;
            if (_corpsePrefab == null) return;
            if (_targetStretcher == null) return;

            SpawnCorpse();
        }

        // ── Interno ────────────────────────────────────────────────────
        private void SpawnCorpse()
        {
            _spawned = true;

            // Instanciar en la posición del bodyMount de la camilla
            Transform mountPoint = _targetStretcher.bodyMount != null
                ? _targetStretcher.bodyMount
                : _targetStretcher.transform;

            var corpse = Instantiate(_corpsePrefab, mountPoint.position, mountPoint.rotation);

            // Parentear correctamente usando el método existente de StretcherController
            _targetStretcher.ReceiveCorpse(corpse.transform);

            Debug.Log($"CorpseSpawner: cadáver '{_corpsePrefab.name}' spawneado en '{_targetStretcher.name}'.");
        }
    }
}