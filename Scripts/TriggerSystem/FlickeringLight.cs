using System.Collections;
using UnityEngine;

namespace MidnightMorgue.Environment
{
    [RequireComponent(typeof(Light))]
    public class FlickeringLight : MidnightMorgue.Core.StagedReactableBase
    {
        [Header("Intensidad")]
        [SerializeField] private float _stableIntensity = 1f;
        [SerializeField] private float _minFlicker = 0f;
        [SerializeField] private float _maxFlicker = 1.5f;

        private Light _light;
        private float _targetMax;
        private bool _isFlickering;
        private bool _isOff;

        private void Start()
        {
            _light = GetComponent<Light>();
            _light.intensity = _stableIntensity;
            _targetMax = _maxFlicker;
            StartCoroutine(FlickerLoop());
        }

        private void Update()
        {
            _maxFlicker = Mathf.Lerp(_maxFlicker, _targetMax, Time.deltaTime * 2f);
        }

        public override void ApplyIntensity(int intensity)
        {
            if (intensity == 0)
            {
                _isOff = true;
                _isFlickering = false;
                _targetMax = 0f;
                PlayIn();
                return;
            }

            _isOff = false;
            _isFlickering = true;
            _targetMax = Mathf.Lerp(0.5f, 2f, intensity / 10f);
            PlayIn();
            PlayWhile();
        }

        public override void OnExit()
        {
            _isFlickering = false;
            _targetMax = _stableIntensity;
            StopWhile();
            PlayExit();
        }

        // Llamable desde Inspector via UnityEvent o EventType legacy
        public void SetBlackout(bool isBlackout)
        {
            _isOff = isBlackout;
            _isFlickering = false;
            _targetMax = isBlackout ? 0f : _stableIntensity;
        }

        private IEnumerator FlickerLoop()
        {
            while (true)
            {
                if (!_isFlickering || _isOff)
                {
                    _light.intensity = _isOff ? 0f : _stableIntensity;
                    yield return null;
                    continue;
                }

                _light.intensity = Random.Range(_minFlicker, _maxFlicker);
                yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
            }
        }
    }
}