using UnityEngine;
using UnityEngine.InputSystem;

namespace Veylmoor.Player
{
    /// Lê teclado e mouse. O toque no celular entra aqui depois, sem mexer no movimento.
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] float mouseSensitivity = 0.1f;

        /// Direção desejada: x = lados, y = frente e trás.
        public Vector2 Move { get; private set; }

        /// Giro deste quadro, em graus.
        public Vector2 Look { get; private set; }

        void OnEnable() => SetCursorLocked(true);
        void OnDisable() => SetCursorLocked(false);

        void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            var move = Vector2.zero;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) move.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) move.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) move.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) move.x -= 1f;
                if (keyboard.escapeKey.wasPressedThisFrame) SetCursorLocked(false);
            }
            Move = Vector2.ClampMagnitude(move, 1f);

            if (mouse != null && mouse.leftButton.wasPressedThisFrame) SetCursorLocked(true);
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            Look = mouse != null && locked ? mouse.delta.ReadValue() * mouseSensitivity : Vector2.zero;
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
