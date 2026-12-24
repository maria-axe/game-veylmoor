using System.Collections;
using UnityEngine;
using Veylmoor.Interaction;

namespace Veylmoor.Story
{
    /// A saída da cidade: no fim da rua a tela escurece e ela reaparece na estrada da cabana.
    public class RoadTrip : MonoBehaviour
    {
        [SerializeField] MotoRide moto;          // opcional: o modelo não vai para o Git
        [SerializeField] GameObject city;        // garagem e rua
        [SerializeField] GameObject road;
        [SerializeField] Transform roadStart;    // +Z = sentido da viagem
        [SerializeField] Transform view;
        [SerializeField] float cityEdge = 58f;   // distância da saída até sumir na neblina

        bool onRoad, leaving;
        float black;

        void Update()
        {
            Fog();
            if (moto == null || !moto.Riding || leaving) return;
            var position = moto.transform.position;
            if (!onRoad && city.activeInHierarchy && Mathf.Abs(position.x - city.transform.position.x) > cityEdge)
                StartCoroutine(Leave());
        }

        // Neblina só ao ar livre, para o fim da rua e da estrada se perderem no escuro
        void Fog()
        {
            var eye = view.position;
            bool street = city.activeInHierarchy && eye.y < city.transform.position.y + 8f
                          && eye.y > city.transform.position.y - 2f && eye.z < city.transform.position.z - 12f;
            RenderSettings.fog = street || onRoad;
            if (!RenderSettings.fog) return;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.012f, 0.018f, 0.038f);
            RenderSettings.fogDensity = onRoad ? (moto != null && moto.HighBeam ? 0.015f : 0.022f) : 0.017f;
        }

        IEnumerator Leave()
        {
            leaving = true;
            yield return Fade(1f, 1.6f);
            moto.Frozen = true;
            EnterRoad();
            yield return new WaitForSeconds(1.2f);
            moto.Frozen = false;
            yield return Fade(0f, 2f);
            leaving = false;
        }

        void EnterRoad()
        {
            onRoad = true;
            road.SetActive(true);
            moto.MoveTo(roadStart.position, roadStart.forward);
            moto.TopSpeed = 18f;
            city.SetActive(false);
        }

        IEnumerator Fade(float target, float seconds)
        {
            float from = black;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                black = Mathf.Lerp(from, target, t / seconds);
                yield return null;
            }
            black = target;
        }

        /// Atalho de teste: sobe na moto e vai direto para a estrada.
        public void JumpToRoad()
        {
            if (moto == null) return;
            city.SetActive(true);   // a moto precisa estar ligada para subir
            moto.Interact();
            EnterRoad();
        }

        public void ResetHome()
        {
            StopAllCoroutines();
            onRoad = leaving = false;
            black = 0f;
            road.SetActive(false);
            if (moto != null) moto.TopSpeed = 11f;
        }

        void OnGUI()
        {
            if (black > 0f)
            {
                var previous = GUI.color;
                GUI.color = new Color(0f, 0f, 0f, black);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = previous;
            }
        }
    }
}
