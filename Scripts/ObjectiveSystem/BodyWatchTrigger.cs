using MidnightMorgue.Core;
using MidnightMorgue.Objectives;
using MidnightMorgue.Player;
using UnityEngine;
using UnityEngine.Events;

namespace MidnightMorgue.Environment
{
    /// <summary>
    /// Detecta cuando el jugador ilumina/mira al cuerpo con la linterna.
    /// Se dispara una sola vez (bool _triggered).
    ///
    /// ═══════════════════════════════════════
    ///  SETUP EN UNITY
    /// ═══════════════════════════════════════
    ///  1. Agregar este script al Player (o a la cámara).
    ///  2. _bodyCollider → el Collider del cuerpo que dispara el evento.
    ///  3. _objectiveID → "watch_body" (debe coincidir con el ObjectiveData SO).
    ///  4. _onBodySeen → UnityEvent donde tu compañero conecta su animación.
    ///  5. _requireStage → marcá si solo debe activarse en cierto stage.
    ///
    ///  El trigger requiere que:
    ///   - El raycast desde la cámara impacte el _bodyCollider.
    ///   - La linterna esté encendida (FlashlightController.IsOn).
    ///   - El stage actual sea >= _minimumStage (configurable).
    /// ═══════════════════════════════════════
    /// </summary>
    public class BodyWatchTrigger : MonoBehaviour
    {
        [Header("Referencia al cuerpo")]
        [SerializeField] private Collider _bodyCollider;
        [SerializeField] private float _detectionRange = 8f;

        [Header("Objetivo que completa")]
        [SerializeField] private string _objectiveID = "watch_body";

        [Header("Stage mínimo para activarse")]
        [SerializeField] private bool _requireStage = true;
        [SerializeField] private GameStage _minimumStage = GameStage.Blackout;

        [Header("Evento para la cinemática ")]
        public UnityEvent OnBodySeen;

        [Header("Referencia a la linterna (opcional)")]
        [Tooltip("Si está asignado, solo dispara cuando la linterna está encendida.")]
        [SerializeField] private FlashlightController _flashlight;

        // ── Estado ────────────────────────────────────────────────────
        private bool _triggered;
        private Camera _cam;

        // ── Lifecycle ─────────────────────────────────────────────────
        private void Awake()
        {
            _cam = Camera.main;
        }

        private void Update()
        {
            if (_triggered) return;
            if (InputLock.IsLocked) return;
            if (_bodyCollider == null) return;

            // Validación de stage
            if (_requireStage && GameStageManager.Instance != null)
                if (!GameStageManager.Instance.IsAtLeast(_minimumStage)) return;

            // Validación de linterna (si está asignada)
            // FlashlightController.IsOn es una propiedad pública que agregamos abajo
            if (_flashlight != null && !_flashlight.IsOn) return;

            CheckRaycast();
        }

        // ── Interno ───────────────────────────────────────────────────
        private void CheckRaycast()
        {
            Ray ray = new(_cam.transform.position, _cam.transform.forward);

            if (!Physics.Raycast(ray, out RaycastHit hit, _detectionRange)) return;
            if (hit.collider != _bodyCollider) return;

            // ¡Impacto! Disparar una sola vez.
            _triggered = true;

            ObjectiveSystem.Instance?.TryCompleteObjective(_objectiveID);
            OnBodySeen?.Invoke();

            Debug.Log("<color=red>BodyWatchTrigger: cuerpo observado — cinemática disparada.</color>");
        }
    }
}