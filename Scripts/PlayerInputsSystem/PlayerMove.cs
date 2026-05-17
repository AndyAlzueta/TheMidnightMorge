using UnityEngine;
using UnityEngine.InputSystem;
using MidnightMorgue.Core;          // InputLock

namespace MidnightMorgue.Player     // ← corregido (era TheMidnightMorgue.Player)
{
    public class PlayerMove : MonoBehaviour
    {
        [Header("Movimiento")]
        public float playerRunSpeed = 7f;
        public float mouseSensitivity = 0.5f;

        [Header("Cámara")]
        public Transform camPivot;
        public float upperLookLimit = 80f;
        public float lowerLookLimit = -70f;

        private float _pitch = 0f;
        public Rigidbody rb;
        private Vector2 _moveInput;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            // No acumular input si está bloqueado
            _moveInput = InputLock.IsLocked ? Vector2.zero : context.ReadValue<Vector2>();
        }

        private void Update()
        {
            if (InputLock.IsLocked) return;
            ManejarRotacion();
        }

        private void FixedUpdate()
        {
            if (InputLock.IsLocked)
            {
                // Frena al jugador inmediatamente cuando se bloquea
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
                return;
            }
            ManejarMovimiento();
        }

        private void ManejarRotacion()
        {
            if (Mouse.current == null) return;
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            if (mouseDelta == Vector2.zero) return;

            transform.Rotate(Vector3.up * mouseDelta.x * mouseSensitivity);

            _pitch -= mouseDelta.y * mouseSensitivity;
            _pitch = Mathf.Clamp(_pitch, lowerLookLimit, upperLookLimit);

            if (camPivot != null)
                camPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void ManejarMovimiento()
        {
            Vector3 dir = transform.forward * _moveInput.y + transform.right * _moveInput.x;
            if (dir.magnitude > 0.1f)
            {
                dir.Normalize();
                rb.linearVelocity = new Vector3(
                    dir.x * playerRunSpeed,
                    rb.linearVelocity.y,
                    dir.z * playerRunSpeed);
            }
            else
            {
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            }
        }
    }
}