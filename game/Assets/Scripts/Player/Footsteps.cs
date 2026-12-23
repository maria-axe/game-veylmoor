using UnityEngine;

namespace Veylmoor.Player
{
    /// Passos leves na madeira, um a cada trecho percorrido.
    [RequireComponent(typeof(CharacterController))]
    public class Footsteps : MonoBehaviour
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip[] steps;
        [SerializeField] float stride = 0.65f;
        [SerializeField] float volume = 0.15f;

        CharacterController body;
        FirstPersonController movement;
        Vector3 last;
        float travelled;
        int previous = -1;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            movement = GetComponent<FirstPersonController>();
            last = transform.position;
        }

        void LateUpdate()
        {
            var delta = transform.position - last;
            last = transform.position;
            delta.y = 0f;
            // Sem passos enquanto o jogador não controla a Carol (despertar, beber)
            if (!movement.enabled || !body.isGrounded || delta.sqrMagnitude < 1e-7f) return;
            travelled += delta.magnitude;
            if (travelled < stride || steps == null || steps.Length == 0) return;
            travelled = 0f;
            int i = Random.Range(0, steps.Length);
            if (i == previous) i = (i + 1) % steps.Length;
            previous = i;
            audioSource.pitch = Random.Range(0.92f, 1.08f);
            audioSource.PlayOneShot(steps[i], volume);
        }
    }
}
