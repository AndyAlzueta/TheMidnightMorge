using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MidnightMorgue.Core;

namespace MidnightMorgue.Environment
{
    public class Aparicion : StagedReactableBase
    {
        public enum VisualMode { Sprite2D, HumanoidPrefab }

        [Serializable]
        public class VisualSettings
        {
            public VisualMode Mode;
            public SpriteRenderer SpriteTarget;
            public GameObject HumanoidPrefab;
            [Range(0f, 1f)] public float MaxAlpha = 0.8f;
            public float FadeInDuration = 0.5f;
            public float FadeOutDuration = 1f;
            public string PropertyName = "_Color";
            public bool KeepVisible;
        }

        [Serializable]
        public class MovementSettings
        {
            public bool UseMovement;
            public Transform StartPoint;
            public Transform EndPoint;
            public AnimationCurve EaseCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

            [Header("Configuración de Velocidad")]
            [Tooltip("Unidades por segundo. Si es 0, usará el valor de Duration.")]
            public float Speed = 0f;
            [Tooltip("Tiempo fijo de viaje si Speed es 0.")]
            public float Duration = 2f;
        }

        [SerializeField] private VisualSettings _visuals;
        [SerializeField] private MovementSettings _movement;

        private List<Renderer> _activeRenderers = new List<Renderer>();
        private MaterialPropertyBlock _block;
        private Coroutine _activeRoutine;

        private void Awake()
        {
            _block = new MaterialPropertyBlock();
            SetupVisuals();
        }

        private void SetupVisuals()
        {
            _activeRenderers.Clear();
            if (_visuals.Mode == VisualMode.Sprite2D && _visuals.SpriteTarget != null)
            {
                _activeRenderers.Add(_visuals.SpriteTarget);
            }
            else if (_visuals.Mode == VisualMode.HumanoidPrefab && _visuals.HumanoidPrefab != null)
            {
                _activeRenderers.AddRange(_visuals.HumanoidPrefab.GetComponentsInChildren<Renderer>());
            }

            ToggleRenderers(false);
            SetAllAlphas(0f);
        }

        public override void ApplyIntensity(int intensity)
        {
            float targetAlpha = Mathf.Lerp(0.05f, _visuals.MaxAlpha, intensity / 10f);

            if (_activeRoutine != null) StopCoroutine(_activeRoutine);
            _activeRoutine = StartCoroutine(RutinaAparicion(targetAlpha));
        }

        // Fix: Implementación obligatoria de OnExit
        public override void OnExit()
        {
            if (_visuals.KeepVisible) return;

            if (_activeRoutine != null) StopCoroutine(_activeRoutine);
            _activeRoutine = StartCoroutine(RutinaDesvanecer());
        }

        private IEnumerator RutinaAparicion(float targetAlpha)
        {
            ToggleRenderers(true);
            float elapsed = 0f;
            float startAlpha = GetCurrentAlpha();

            // Cacheo de posiciones
            Vector3 startPos = _movement.StartPoint != null ? _movement.StartPoint.position : transform.position;
            Vector3 endPos = _movement.EndPoint != null ? _movement.EndPoint.position : transform.position;

            if (_movement.UseMovement) transform.position = startPos;

            // Lógica de duración corregida
            float moveDuration = _movement.Duration;
            if (_movement.UseMovement && _movement.Speed > 0)
            {
                float distance = Vector3.Distance(startPos, endPos);
                // Evitamos división por casi cero
                moveDuration = distance > 0.001f ? distance / _movement.Speed : 0.01f;
            }

            // La corrutina debe durar lo que tarde el movimiento O el fade, lo que sea más largo
            float totalDuration = Mathf.Max(_visuals.FadeInDuration, moveDuration);

            // Si no hay movimiento y el fade es 0, nos aseguramos de que no sea un loop infinito
            if (totalDuration <= 0) totalDuration = 0.01f;

            while (elapsed < totalDuration)
            {
                elapsed += Time.deltaTime;
                float normalizedTime = elapsed / totalDuration;

                // 1. Manejo de Alpha (basado en su propia duración)
                float tAlpha = _visuals.FadeInDuration > 0 ? Mathf.Clamp01(elapsed / _visuals.FadeInDuration) : 1f;
                SetAllAlphas(Mathf.Lerp(startAlpha, targetAlpha, tAlpha));

                // 2. Manejo de Movimiento (basado en su propia duración)
                if (_movement.UseMovement && moveDuration > 0)
                {
                    float tMove = Mathf.Clamp01(elapsed / moveDuration);
                    float curvedT = _movement.EaseCurve.Evaluate(tMove);
                    transform.position = Vector3.Lerp(startPos, endPos, curvedT);
                }

                yield return null;
            }

            // Asegurar estados finales
            SetAllAlphas(targetAlpha);
            if (_movement.UseMovement) transform.position = endPos;
        }

        private IEnumerator RutinaDesvanecer()
        {
            float elapsed = 0f;
            float startAlpha = GetCurrentAlpha();

            while (elapsed < _visuals.FadeOutDuration)
            {
                elapsed += Time.deltaTime;
                SetAllAlphas(Mathf.Lerp(startAlpha, 0f, elapsed / _visuals.FadeOutDuration));
                yield return null;
            }

            SetAllAlphas(0f);
            ToggleRenderers(false);
        }

        private void SetAllAlphas(float alpha)
        {
            foreach (var r in _activeRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_block);

                if (_visuals.PropertyName.ToLower().Contains("color"))
                {
                    Color c = r.sharedMaterial.HasProperty(_visuals.PropertyName) ?
                              r.sharedMaterial.GetColor(_visuals.PropertyName) : Color.white;
                    c.a = alpha;
                    _block.SetColor(_visuals.PropertyName, c);
                }
                else
                {
                    _block.SetFloat(_visuals.PropertyName, alpha);
                }
                r.SetPropertyBlock(_block);
            }
        }

        private float GetCurrentAlpha()
        {
            if (_activeRenderers.Count == 0) return 0f;
            _activeRenderers[0].GetPropertyBlock(_block);

            if (_visuals.PropertyName.ToLower().Contains("color"))
                return _block.GetColor(_visuals.PropertyName).a;

            return _block.GetFloat(_visuals.PropertyName);
        }

        private void ToggleRenderers(bool state)
        {
            foreach (var r in _activeRenderers)
                if (r != null) r.enabled = state;
        }
    }
}