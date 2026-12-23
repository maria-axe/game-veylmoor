using UnityEngine;
using Veylmoor.Player;

namespace Veylmoor.Interaction
{
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] Transform head;
        [SerializeField] float reach = 1.8f;

        PlayerInputReader input;
        IInteractable target;
        GUIStyle style;

        public bool HasTarget => target != null;

        void Awake() => input = GetComponent<PlayerInputReader>();

        void Update()
        {
            target = Physics.Raycast(head.position, head.forward, out var hit, reach)
                ? hit.collider.GetComponentInParent<IInteractable>()
                : null;
            if (target != null && target.Prompt == null) target = null;   // nada a fazer agora
            if (target != null && input.InteractPressed) target.Interact();
        }

        // Indicador provisório; vira interface de verdade na etapa de acabamento.
        void OnGUI()
        {
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22 };
            float x = Screen.width / 2f, y = Screen.height / 2f;
            float size = target != null ? 10f : 4f;
            GUI.DrawTexture(new Rect(x - size / 2, y - size / 2, size, size), Texture2D.whiteTexture);
            if (target != null) GUI.Label(new Rect(x - 200, y + 16, 400, 32), target.Prompt + "  [E]", style);
        }
    }
}
