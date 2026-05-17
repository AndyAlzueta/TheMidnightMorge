using System;
using System.Collections.Generic;
using UnityEngine;

namespace MidnightMorgue.Core
{
    [Serializable]
    public class StagedReactableEntry
    {
        public StagedReactableBase reactable;
        [Range(0, 10)] public int intensity = 5;
    }

    public class StagedTrigger : MonoBehaviour
    {
       
        [Header("Condiciones")]
        [SerializeField] private bool _checkStage = true;
        [SerializeField] private GameStage _requiredStage = GameStage.Normal;

        [SerializeField] private bool _checkSanity = false;
        [SerializeField] private SanitySystem.SanityState _requiredSanity = SanitySystem.SanityState.Unstable;

        [Tooltip("Ambas condiciones deben cumplirse. Si está inactivo, alcanza con una.")]
        [SerializeField] private bool _requireBoth = false;

        [Header("Comportamiento")]
        [SerializeField] private bool _repeatable = false;
        [SerializeField] private float _cooldown = 0f;
        [SerializeField, Range(0f, 50f)] private float _sanityDamage = 0f;

        [Header("Reactables")]
        [SerializeField] private List<StagedReactableEntry> _entries = new();

        private bool _triggered;
        private float _cooldownTimer;
        private Collider _col;

        private void Awake()
        {
            _col = GetComponent<Collider>();
        }

        private void OnEnable()
        {
            if (GameStageManager.Instance != null)
                GameStageManager.Instance.OnStageChanged += HandleStageChanged;
        }

        private void OnDisable()
        {
            if (GameStageManager.Instance != null)
                GameStageManager.Instance.OnStageChanged -= HandleStageChanged;
        }

        private void Start() => EvaluateCollider();

        private void Update()
        {
            if (_cooldownTimer > 0f) _cooldownTimer -= Time.deltaTime;
        }

        private void HandleStageChanged(GameStage prev, GameStage current)
            => EvaluateCollider();

        // Habilita el collider solo si el stage es el requerido
        private void EvaluateCollider()
        {
            if (_col == null || !_checkStage) return;
            bool stageMatch = GameStageManager.Instance != null &&
                              GameStageManager.Instance.CurrentStage == _requiredStage;
            _col.enabled = stageMatch;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            if (!_repeatable && _triggered) return;
            if (_cooldownTimer > 0f) return;
            if (!ConditionsMet()) return;

            _triggered = true;
            _cooldownTimer = _cooldown;

            // CRÍTICO: Aquí recorremos SOLO los reactables asignados a ESTE trigger
            foreach (var entry in _entries)
            {
                if (entry.reactable == null) continue;

                // Llamamos a Activate (de la base) que luego dispara ApplyIntensity
                entry.reactable.Activate(entry.intensity);

                
            }

            if (_sanityDamage > 0f && SanitySystem.Instance != null)
                SanitySystem.Instance.ApplyDamage(_sanityDamage);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            foreach (var entry in _entries)
            {
                if (entry.reactable == null) continue;
                entry.reactable.OnExit();
            }
        }

        private bool ConditionsMet()
        {
            bool stageOk = !_checkStage ||
                           (GameStageManager.Instance != null &&
                            GameStageManager.Instance.CurrentStage == _requiredStage);

            bool sanityOk = !_checkSanity ||
                            (SanitySystem.Instance != null &&
                             SanitySystem.Instance.CurrentState >= _requiredSanity);

            return _requireBoth ? (stageOk && sanityOk) : (stageOk || sanityOk);
        }
    }
}