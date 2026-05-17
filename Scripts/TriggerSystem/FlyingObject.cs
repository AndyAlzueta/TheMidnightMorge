using UnityEngine;

namespace MidnightMorgue.Environment
{
    [RequireComponent(typeof(Rigidbody))]
    public class FlyingObject : MidnightMorgue.Core.StagedReactableBase
    {
        [Header("Física")]
        [SerializeField] private float _minForce = 2f;
        [SerializeField] private float _maxForce = 10f;

        private Rigidbody _rb;

        private void Awake() => _rb = GetComponent<Rigidbody>();

        public override void ApplyIntensity(int intensity)
        {
            float force = Mathf.Lerp(_minForce, _maxForce, intensity / 10f);
            _rb.AddForce(Random.onUnitSphere * force, ForceMode.Impulse);
            PlayIn();
        }

        public override void OnExit() { }
    }
}