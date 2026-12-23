using UnityEngine;

namespace Veylmoor.Interaction
{
    public class Lamp : MonoBehaviour, IInteractable
    {
        [SerializeField] Light bulb;
        [SerializeField] Renderer shade;
        [SerializeField] Color glow = new Color(1f, 0.72f, 0.42f);
        [SerializeField] bool startsOn;

        Material cloth;
        bool isOn;

        public string Prompt => isOn ? "Apagar abajur" : "Acender abajur";

        void Start() => Set(startsOn);

        void OnDestroy()
        {
            if (cloth != null) Destroy(cloth);
        }

        public void Interact() => Set(!isOn);

        /// Usado pelo roteiro (falso despertar).
        public void Switch(bool on) => Set(on);

        void Set(bool on)
        {
            isOn = on;
            bulb.enabled = on;
            // Cópia do material só desta cúpula, para não alterar o arquivo.
            if (cloth == null) cloth = shade.material;
            cloth.EnableKeyword("_EMISSION");
            cloth.SetColor("_EmissionColor", on ? glow : Color.black);
        }
    }
}
