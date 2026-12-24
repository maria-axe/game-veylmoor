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

        [SerializeField] bool locked;

        [SerializeField] AudioClip selfOpenSound;   // abrindo sozinha: alto, para chamar atenção

        Quaternion closedRotation;
        Quaternion openRotation;
        bool isOpen;
        bool closing;

        public string Prompt => locked ? "Trancada" : (isOpen ? "Fechar " : "Abrir ") + label;

        void Awake()
        {
            closedRotation = transform.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        }

        /// A porta abre sem ninguém tocar: devagar e só com o rangido.
        public void OpenByItself()
        {
            locked = false;
            isOpen = true;
            closing = false;
            degreesPerSecond = 18f;
            if (audioSource == null) return;
            audioSource.volume = 1f;
            audioSource.minDistance = 4f;
            Play(selfOpenSound != null ? selfOpenSound : creakSound);
        }

        /// Passa a abrir normalmente, pelo jogador.
        public void Unlock() => locked = false;

        /// Volta a fechada e trancada, sem som (ela acordou: nada daquilo aconteceu).
        public void ResetLocked()
        {
            locked = true;
            isOpen = false;
            closing = false;
            if (audioSource != null) audioSource.Stop();
            transform.localRotation = closedRotation;
        }

        public void Interact()
        {
            if (locked) return;
            degreesPerSecond = 70f;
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
