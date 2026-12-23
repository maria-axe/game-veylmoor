using UnityEngine;

namespace Veylmoor.Player
{
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public class FirstPersonController : MonoBehaviour
    {
        [SerializeField] Transform head;
        [SerializeField] float walkSpeed = 1.8f;
        [SerializeField] float gravity = -9.81f;
        [SerializeField] float maxPitch = 80f;

        CharacterController body;
        PlayerInputReader input;
        float pitch;
        float fallSpeed;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();
        }

        void Update()
        {
            // Uma leitura inválida do mouse (NaN) travaria a câmera até reiniciar.
            Vector2 look = input.Look;
            if (!float.IsFinite(look.x) || !float.IsFinite(look.y)) look = Vector2.zero;

            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -maxPitch, maxPitch);
            head.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            fallSpeed = body.isGrounded ? -1f : fallSpeed + gravity * Time.deltaTime;
            Vector3 direction = transform.right * input.Move.x + transform.forward * input.Move.y;
            body.Move((direction * walkSpeed + Vector3.up * fallSpeed) * Time.deltaTime);
        }
    }
}
