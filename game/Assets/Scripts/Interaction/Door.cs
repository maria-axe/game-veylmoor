using UnityEngine;

namespace Veylmoor.Interaction
{
    /// Porta que gira em torno da dobradiça (o próprio transform).
    public class Door : MonoBehaviour, IInteractable
    {
        [SerializeField] float openAngle = 90f;
        [SerializeField] float degreesPerSecond = 70f;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip openSound;
        [SerializeField] AudioClip creakSound;
        [SerializeField] AudioClip slamSound;
        [SerializeField] string label = "porta";
        [SerializeField] Light inside;   // luz interna (geladeira); opcional

        Quaternion closedRotation;
        Quaternion openRotation;
        bool isOpen;
        bool closing;

        public string Prompt => (isOpen ? "Fechar " : "Abrir ") + label;

        void Awake()
        {
            closedRotation = transform.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        }

        public void Interact()
        {
            isOpen = !isOpen;
            closing = !isOpen;
            if (audioSource == null) return;
            audioSource.Stop();
            if (isOpen) Play(openSound);   // maçaneta
            Play(creakSound);              // rangido
        }

        void Update()
        {
            var target = isOpen ? openRotation : closedRotation;
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, target, degreesPerSecond * Time.deltaTime);
            if (inside != null) inside.enabled = isOpen || Quaternion.Angle(transform.localRotation, closedRotation) > 1f;
            // A batida soa só quando a folha chega ao batente
            if (closing && Quaternion.Angle(transform.localRotation, closedRotation) < 0.5f)
            {
                closing = false;
                Play(slamSound);
            }
        }

        void Play(AudioClip clip)
        {
            if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
        }
    }
}
