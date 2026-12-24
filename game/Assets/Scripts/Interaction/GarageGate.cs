using UnityEngine;

namespace Veylmoor.Interaction
{
    /// Portão da garagem: sobe sozinho quando alguém chega perto.
    public class GarageGate : MonoBehaviour
    {
        [SerializeField] Transform visitor;
        [SerializeField] float range = 4.5f;
        [SerializeField] float lift = 2.45f;
        [SerializeField] AudioSource audioSource;

        Vector3 closed;
        bool open;

        void Awake() => closed = transform.localPosition;

        void Update()
        {
            var offset = visitor.position - transform.parent.TransformPoint(closed);
            offset.y = 0f;
            bool wanted = offset.magnitude < (open ? range + 1.5f : range);
            if (wanted != open)
            {
                open = wanted;
                audioSource.Play();
            }
            var target = closed + (open ? Vector3.up * lift : Vector3.zero);
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, 1.1f * Time.deltaTime);
        }
    }
}
