using System.Collections;
using UnityEngine;
using Veylmoor.Interaction;
using Veylmoor.Player;

namespace Veylmoor.Story
{
    /// O fim da estrada: a trilha a pé, a chave na porta e o que espera lá dentro.
    public class Cabin : MonoBehaviour
    {
        [SerializeField] MotoRide moto;        // opcional: o modelo não vai para o Git
        [SerializeField] PlayerInputReader input;
        [SerializeField] GameObject road;
        [SerializeField] Transform head;
        [SerializeField] Transform parking;    // onde a estrada acaba
        [SerializeField] Transform hinge;      // dobradiça da porta
        [SerializeField] Transform inside;     // meio da sala
        [SerializeField] Light flashlight;     // a lanterna do celular
        [SerializeField] Light fire;
        [SerializeField] GameObject flames;
        [SerializeField] AudioSource voice;    // dentro da cabana
        [SerializeField] AudioSource doorSource;
        [SerializeField] AudioClip whisper;
        [SerializeField] AudioSource carolVoice;
        [SerializeField] AudioClip isSomeoneThere;
        [SerializeField] AudioClip creak;
        [SerializeField] AudioClip slam;
        [SerializeField] Font subtitleFont;

        bool arrived, opened, entered, torch = true;
        float black, thoughtUntil, fireIntensity;
        string subtitle, thought, ending;
        GUIStyle style;

        void Awake()
        {
            fireIntensity = fire.intensity;
            PutOut();
        }

        public string DoorPrompt => opened ? null : "Destrancar a porta";

        public void Unlock()
        {
            if (opened) return;
            opened = true;
            StartCoroutine(Open());
        }

        void Update()
        {
            if (!road.activeSelf)
            {
                if (arrived || opened) Restart();
                return;
            }

            if (!arrived && moto != null && moto.Riding && Flat(moto.transform.position, parking.position) < 14f)
            {
                arrived = true;
                moto.NoFuel = true;   // ela desliga o motor
                Think("A estrada acaba aqui. A cabana é pela trilha.", 5f);
            }

            bool walking = arrived && (moto == null || !moto.Riding);
            if (walking && !entered && input.LightPressed) torch = !torch;
            flashlight.enabled = walking && !entered && torch;

            if (fire.enabled) fire.intensity = fireIntensity * (0.75f + 0.5f * Mathf.PerlinNoise(Time.time * 7f, 0f));

            var local = inside.InverseTransformPoint(head.position);
            if (opened && !entered && Mathf.Abs(local.x) < 2.8f && local.z > -1.8f && local.z < 2.8f)
                StartCoroutine(Inside());
        }

        IEnumerator Open()
        {
            Think("A chave serve.", 3f);
            if (creak != null) doorSource.PlayOneShot(creak);
            yield return Swing(-105f, 2.4f);
        }

        IEnumerator Inside()
        {
            entered = true;
            thought = null;
            yield return new WaitForSeconds(1.5f);
            // A porta bate atrás dela e tudo apaga
            yield return Swing(0f, 0.22f);
            if (slam != null) doorSource.PlayOneShot(slam);
            yield return new WaitForSeconds(2.2f);
            fire.enabled = true;   // a lareira acende sozinha
            flames.SetActive(true);
            yield return new WaitForSeconds(3f);
            voice.PlayOneShot(whisper);
            subtitle = "Carol...";
            yield return new WaitForSeconds(2.5f);
            subtitle = null;
            yield return new WaitForSeconds(0.5f);
            carolVoice.PlayOneShot(isSomeoneThere);
            subtitle = "Tem alguém aí?";
            yield return new WaitForSeconds(2.6f);
            subtitle = null;
            yield return new WaitForSeconds(2f);
            PutOut();
            black = 1f;
            voice.PlayOneShot(whisper);
            yield return new WaitForSeconds(2.5f);
            ending = "Continua...";
        }

        IEnumerator Swing(float angle, float seconds)
        {
            var from = hinge.localRotation;
            var to = Quaternion.Euler(0f, angle, 0f);
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                hinge.localRotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds));
                yield return null;
            }
            hinge.localRotation = to;
        }

        void PutOut()
        {
            fire.enabled = false;
            flames.SetActive(false);
        }

        void Think(string line, float seconds)
        {
            thought = line;
            thoughtUntil = Time.time + seconds;
        }

        static float Flat(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

        void Restart()
        {
            StopAllCoroutines();
            arrived = opened = entered = false;
            torch = true;
            black = 0f;
            subtitle = thought = ending = null;
            hinge.localRotation = Quaternion.identity;
            flashlight.enabled = false;
            PutOut();
        }

        /// Atalho de teste: leva a moto para pouco antes do fim da estrada.
        public void JumpNear()
        {
            Restart();
            if (moto != null) moto.MoveTo(parking.position - parking.forward * 45f, parking.forward);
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
            var line = ending ?? subtitle ?? (Time.time < thoughtUntil ? thought : null);
            if (line == null) return;
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, font = subtitleFont };
            style.fontSize = Mathf.RoundToInt(Screen.height * 0.042f);
            float y = ending != null ? Screen.height * 0.46f : Screen.height * 0.82f;
            GUI.Label(new Rect(0, y, Screen.width, Screen.height * 0.08f), line, style);
        }
    }
}
