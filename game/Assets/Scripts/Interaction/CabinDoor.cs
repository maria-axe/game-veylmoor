using UnityEngine;
using Veylmoor.Story;

namespace Veylmoor.Interaction
{
    /// A porta da cabana: abre com a chave que ela recebeu no posto.
    public class CabinDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] Cabin cabin;

        public string Prompt => cabin.DoorPrompt;

        public void Interact() => cabin.Unlock();
    }
}
