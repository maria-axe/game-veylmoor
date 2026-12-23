using UnityEngine;

namespace Veylmoor.Interaction
{
    public class Lamp : MonoBehaviour, IInteractable
    {
        [SerializeField] Light bulb;
        [SerializeField] Renderer shade;
        [SerializeField] Color glow = new Color(1f, 0.72f, 0.42f);
        [SerializeField] bool startsOn;

        MaterialPropertyBlock block;
        bool isOn;

        public string Prompt => isOn ? "Apagar abajur" : "Acender abajur";

        void Start() => Set(startsOn);

        public void Interact() => Set(!isOn);

        void Set(bool on)
        {
            isOn = on;
            bulb.enabled = on;
            block ??= new MaterialPropertyBlock();
            block.SetColor("_EmissionColor", on ? glow : Color.black);
            shade.SetPropertyBlock(block);
        }
    }
}
