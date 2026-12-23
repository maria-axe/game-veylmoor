using UnityEngine;
using Veylmoor.Story;

namespace Veylmoor.Interaction
{
    /// A bancada: onde o copo vazio pode ser guardado.
    public class GlassSpot : MonoBehaviour, IInteractable
    {
        [SerializeField] WaterTask task;

        public string Prompt => task.PutBackPrompt;
        public void Interact() => task.PutBack();
    }
}
