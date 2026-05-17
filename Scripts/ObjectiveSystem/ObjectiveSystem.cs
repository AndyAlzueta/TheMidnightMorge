using System;
using System.Collections.Generic;
using UnityEngine;
using MidnightMorgue.Core;

namespace MidnightMorgue.Objectives
{
    /// <summary>
    /// Orquestador central del progreso de la demo.
    ///
    /// ═══════════════════════════════════════
    ///  SETUP EN UNITY
    /// ═══════════════════════════════════════
    ///  1. GO bajo GameplaySystems → agregar este script.
    ///  2. Arrastrar los ObjectiveData SO en orden al array _objectives.
    ///  3. Cada InPlaceInteractable / PickupInteractable llama
    ///     ObjectiveSystem.Instance.TryCompleteObjective("id") al terminar.
    ///
    ///  FLUJO DE VALIDACIÓN:
    ///  - Solo se puede completar el objetivo ACTIVO.
    ///  - Si llegás un id incorrecto o fuera de orden, se ignora silenciosamente.
    ///  - Al completar, avanza al siguiente objetivo y (opcionalmente) cambia el stage.
    /// ═══════════════════════════════════════
    /// </summary>
    public class ObjectiveSystem : MonoBehaviour
    {
        public static ObjectiveSystem Instance { get; private set; }

        [Header("Objetivos en orden de la demo")]
        [SerializeField] private List<ObjectiveData> _objectives;

        // ── Estado ────────────────────────────────────────────────────
        private int _currentIndex = -1;     // -1 = no iniciado

        public ObjectiveData CurrentObjective =>
            (_currentIndex >= 0 && _currentIndex < _objectives.Count)
                ? _objectives[_currentIndex]
                : null;

        public bool AllCompleted => _currentIndex >= _objectives.Count;

        // ── Eventos ───────────────────────────────────────────────────
        /// Disparado cuando se activa un nuevo objetivo (para UI).
        public event Action<ObjectiveData> OnObjectiveActivated;

        /// Disparado cuando se completa un objetivo.
        public event Action<ObjectiveData> OnObjectiveCompleted;

        /// Disparado cuando se completan todos los objetivos.
        public event Action OnAllObjectivesCompleted;

        // ── Lifecycle ─────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            if (_objectives != null && _objectives.Count > 0)
                ActivateObjective(0);
            else
                Debug.LogWarning("ObjectiveSystem: no hay objetivos asignados.");
        }

        // ── API pública ───────────────────────────────────────────────

        /// <summary>
        /// Intenta completar el objetivo activo.
        /// Solo funciona si el id coincide con el objetivo ACTUAL.
        /// Llamá esto desde InPlaceInteractable, PickupInteractable, BodyWatchTrigger, etc.
        /// </summary>
        public bool TryCompleteObjective(string id)
        {
            if (CurrentObjective == null)
            {
                Debug.LogWarning($"ObjectiveSystem: TryComplete('{id}') — no hay objetivo activo.");
                return false;
            }

            if (CurrentObjective.ObjectiveID != id)
            {
                // Objetivo fuera de orden — se ignora silenciosamente
                return false;
            }

            CompleteCurrentObjective();
            return true;
        }

        /// <summary>
        /// Devuelve true si el objetivo con ese id ya fue completado
        /// (está antes del índice actual).
        /// </summary>
        public bool IsCompleted(string id)
        {
            for (int i = 0; i < _currentIndex && i < _objectives.Count; i++)
                if (_objectives[i].ObjectiveID == id) return true;
            return false;
        }

        // ── Interno ───────────────────────────────────────────────────
        private void CompleteCurrentObjective()
        {
            var completed = CurrentObjective;

            // Avanzar stage si corresponde (bug 6: validación centralizada)
            if (completed.AdvancesStage && GameStageManager.Instance != null)
                GameStageManager.Instance.AdvanceToStage(completed.NextStage);

            OnObjectiveCompleted?.Invoke(completed);
            Debug.Log($"<color=lime>Objetivo completado: {completed.ObjectiveID}</color>");

            int next = _currentIndex + 1;
            if (next < _objectives.Count)
                ActivateObjective(next);
            else
            {
                _currentIndex = _objectives.Count;  // marca AllCompleted
                OnAllObjectivesCompleted?.Invoke();
                Debug.Log("<color=lime>Todos los objetivos completados.</color>");
            }
        }

        private void ActivateObjective(int index)
        {
            _currentIndex = index;
            var obj = _objectives[index];
            OnObjectiveActivated?.Invoke(obj);
            Debug.Log($"<color=cyan>Objetivo activo: {obj.ObjectiveID} — {obj.Description}</color>");
        }
    }
}