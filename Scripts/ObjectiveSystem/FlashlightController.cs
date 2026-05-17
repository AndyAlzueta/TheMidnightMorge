using MidnightMorgue.Core;
using MidnightMorgue.Interaction;
using MidnightMorgue.Inventory;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MidnightMorgue.Player
{
    public class FlashlightController : MonoBehaviour
    {
        [Header("Luz (hijo de la cámara)")]
        [SerializeField] private Light _flashlightLight;

        [Header("Modelo en la mano (hijo del Player o de la cámara)")]
        [Tooltip("El prefab/GO de la linterna en la mano. " +
                 "Se activa cuando el ítem está en el inventario y se desactiva si no.")]
        [SerializeField] private GameObject _flashlightModel;

        [Header("Ítem de inventario que habilita la linterna")]
        [SerializeField] private ItemData _flashlightItemData;

        [Header("Parpadeo del evento crítico")]
        [SerializeField] private int _flickerCount = 6;
        [SerializeField] private float _flickerInterval = 0.08f;

        // ── Estado ─────────────────────────────────────────────────────
        private bool _isOn;
        private bool _isFlickering;
        private bool _hadFlashlight;   // para detectar el momento exacto del pickup

        /// <summary>True si la linterna está actualmente encendida.</summary>
        public bool IsOn => _isOn;

        private bool HasFlashlight =>
            _flashlightItemData != null &&
            InventorySystem.Instance != null &&
            InventorySystem.Instance.Contains(_flashlightItemData);

        // ── Lifecycle ──────────────────────────────────────────────────
        private void Awake()
        {
            // Todo empieza apagado y oculto
            SetLight(false);
            if (_flashlightModel != null)
                _flashlightModel.SetActive(false);
        }

        private void Update()
        {
            bool has = HasFlashlight;

            // Momento exacto del pickup: mostrar el modelo en la mano
            if (has && !_hadFlashlight)
            {
                if (_flashlightModel != null)
                    _flashlightModel.SetActive(true);
            }
            // Si por alguna razón se pierde el ítem (nunca debería en esta demo,
            // pero por robustez), ocultar modelo y apagar luz
            else if (!has && _hadFlashlight)
            {
                if (_flashlightModel != null)
                    _flashlightModel.SetActive(false);
                _isOn = false;
                SetLight(false);
            }

            _hadFlashlight = has;

            // Input solo si tiene la linterna y el input no está bloqueado
            if (!has || InputLock.IsLocked) return;

            var kb = Keyboard.current;
            if (kb != null && kb.fKey.wasPressedThisFrame)
                Toggle();
        }

        // ── API pública ────────────────────────────────────────────────

        /// <summary>Enciende o apaga la linterna.</summary>
        public void Toggle()
        {
            if (_isFlickering) return;
            _isOn = !_isOn;
            SetLight(_isOn);
        }

        /// <summary>
        /// Parpadeo para el evento crítico.
        /// Llamalo desde BodyWatchTrigger o un UnityEvent.
        /// Después del parpadeo la linterna queda en el estado previo.
        /// </summary>
        public void ForceFlicker()
        {
            if (!_isFlickering)
                StartCoroutine(FlickerCoroutine());
        }

        // ── Interno ────────────────────────────────────────────────────
        private void SetLight(bool on)
        {
            if (_flashlightLight != null)
                _flashlightLight.enabled = on;
        }

        private IEnumerator FlickerCoroutine()
        {
            _isFlickering = true;
            bool stateAntes = _isOn;

            for (int i = 0; i < _flickerCount; i++)
            {
                SetLight(!_flashlightLight.enabled);
                yield return new WaitForSeconds(_flickerInterval);
            }

            _isOn = stateAntes;
            SetLight(_isOn);
            _isFlickering = false;
        }
    }
}