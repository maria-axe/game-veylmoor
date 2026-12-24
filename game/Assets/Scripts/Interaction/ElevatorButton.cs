using UnityEngine;

namespace Veylmoor.Interaction
{
    /// Um botão do elevador: o de chamar, do lado de fora, ou um andar, do lado de dentro.
    public class ElevatorButton : MonoBehaviour, IInteractable
    {
        [SerializeField] Elevator lift;
        [SerializeField] int stop;     // de que parada é o botão de chamar
        [SerializeField] bool call;
        [SerializeField] int level;    // para que andar leva o botão de dentro
        [SerializeField] string label;

        public string Prompt => lift.Busy ? null : (call ? "Chamar elevador" : label);

        public void Interact()
        {
            if (call) lift.Call(stop);
            else lift.GoTo(level);
        }
    }
}
