using UnityEngine;

namespace Veylmoor.Story
{
    /// A placa do posto: lâmpadas que correm em volta, um mau contato de vez em quando
    /// e a televisão chiando no balcão.
    public class NeonSign : MonoBehaviour
    {
        [SerializeField] GameObject[] bulbs;   // em ordem, ao redor do letreiro
        [SerializeField] GameObject[] face;
        [SerializeField] Light glow;
        [SerializeField] Renderer screen;

        float nextFailure = 3f;
        MaterialPropertyBlock block;

        void Update()
        {
            int phase = (int)(Time.time * 6f);
            for (int i = 0; i < bulbs.Length; i++) bulbs[i].SetActive((i + phase) % 3 != 0);

            bool failing = Time.time > nextFailure;
            bool lit = !failing || Mathf.PerlinNoise(Time.time * 25f, 0f) > 0.5f;
            foreach (var part in face) part.SetActive(lit);
            glow.enabled = lit;
            if (Time.time > nextFailure + 0.6f) nextFailure = Time.time + Random.Range(3f, 8f);

            if (screen == null || !screen.gameObject.activeInHierarchy) return;
            block ??= new MaterialPropertyBlock();
            block.SetVector("_BaseMap_ST", new Vector4(1f, 1f, Random.value, Random.value));
            screen.SetPropertyBlock(block);
        }
    }
}
