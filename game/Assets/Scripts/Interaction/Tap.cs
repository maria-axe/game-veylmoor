using UnityEngine;
using Veylmoor.Story;

namespace Veylmoor.Interaction
{
    /// A torneira da pia.
    public class Tap : MonoBehaviour, IInteractable
    {
        [SerializeField] WaterTask task;

        public string Prompt => task.TapPrompt;
        public void Interact() => task.Fill();
    }
}
