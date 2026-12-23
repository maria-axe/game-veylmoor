using UnityEngine;
using Veylmoor.Story;

namespace Veylmoor.Interaction
{
    /// O copo em cima da bancada.
    public class Glass : MonoBehaviour, IInteractable
    {
        [SerializeField] WaterTask task;

        public string Prompt => "Pegar copo";
        public void Interact() => task.PickUp();
    }
}
