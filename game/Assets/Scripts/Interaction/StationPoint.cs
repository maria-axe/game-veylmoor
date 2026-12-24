using UnityEngine;
using Veylmoor.Story;

namespace Veylmoor.Interaction
{
    /// Algo no posto em que dá para mexer: a bomba ou a chave.
    public class StationPoint : MonoBehaviour, IInteractable
    {
        [SerializeField] GasStation station;
        [SerializeField] bool key;

        public string Prompt => station.PromptFor(key);

        public void Interact() => station.Use(key);
    }
}
