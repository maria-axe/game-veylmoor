using UnityEngine;

namespace Veylmoor.Interaction
{
    /// Porta que gira em torno da dobradiça (o próprio transform).
    public class Door : MonoBehaviour, IInteractable
    {
        [SerializeField] float openAngle = 90f;
        [SerializeField] float degreesPerSecond = 70f;

        Quaternion closedRotation;
        Quaternion openRotation;
        bool isOpen;

        public string Prompt => isOpen ? "Fechar porta" : "Abrir porta";

        void Awake()
        {
            closedRotation = transform.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        }

        public void Interact() => isOpen = !isOpen;

        void Update()
        {
            var target = isOpen ? openRotation : closedRotation;
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, target, degreesPerSecond * Time.deltaTime);
        }
    }
}
