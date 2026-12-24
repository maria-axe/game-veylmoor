using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Veylmoor.Interaction;
using Veylmoor.Player;

namespace Veylmoor.Story
{
    /// O despertar: tela preta e respiração, os olhos se abrem, ela senta e levanta.
    public class WakeUpSequence : MonoBehaviour
    {
        [SerializeField] Transform head;
        [SerializeField] AudioSource breathing;
        [SerializeField] AudioClip nightmareLine;   // voz da Carol; opcional
        [SerializeField] Vector3 lyingPosition = new Vector3(-1.48f, 0.82f, -2.05f);
        [SerializeField] Vector3 sittingPosition = new Vector3(-1.35f, 1.2f, -1.6f);
        [SerializeField] Vector3 standingPosition = new Vector3(-0.4f, 0.05f, -1.35f);
        [SerializeField] float standingYaw = 185f;

        float openness;   // 0 = olhos fechados, 1 = abertos
        bool running;
        float eyeHeight;
        string subtitle;
        bool waitingToStand;
        string prompt;
        GUIStyle subtitleStyle;
        [SerializeField] Font subtitleFont;
        float nextBreath;
        bool panting;   // respiração ofegante repetida

        void Start()
        {
            eyeHeight = head.localPosition.y;
            SetControl(false);
            transform.SetPositionAndRotation(standingPosition, Quaternion.Euler(0f, standingYaw, 0f));
            head.SetPositionAndRotation(lyingPosition, Quaternion.Euler(-82f, 0f, 0f));
            running = true;
            StartCoroutine(Play());
        }

        void Update()
        {
            Breathe();

            // Atalho provisório para pular a sequência durante os testes.
            if (running && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                StopAllCoroutines();
                Finish();
            }
        }

        // Uma respirada por vez, com leve variação; quanto mais calma, mais espaçada.
        void Breathe()
        {
            if (!panting || breathing.clip == null || breathing.volume <= 0.02f || Time.time < nextBreath) return;
            breathing.pitch = Random.Range(0.94f, 1.05f);
            breathing.PlayOneShot(breathing.clip);
            float calm = 1f - Mathf.Clamp01(breathing.volume / 0.8f);
            nextBreath = Time.time + Mathf.Lerp(1.3f, 2.6f, calm) * Random.Range(0.93f, 1.07f);
        }

        IEnumerator Play()
        {
            breathing.volume = 0.8f;
            panting = true;
            yield return new WaitForSeconds(3f);

            // Três tentativas de abrir os olhos, cada uma um pouco mais desperta
            yield return Eyes(0.28f, 1.4f);
            yield return Eyes(0f, 0.8f);
            yield return new WaitForSeconds(0.7f);
            yield return Eyes(0.6f, 1.2f);
            yield return Eyes(0.1f, 0.6f);
            yield return new WaitForSeconds(0.3f);
            // A respiração se acalma junto com a última abertura e cessa com os olhos abertos
            StartCoroutine(CalmDown(2.2f));
            yield return Eyes(1f, 2.2f);
            yield return new WaitForSeconds(1.5f);

            // Senta de repente
            yield return MoveHead(sittingPosition, Quaternion.Euler(8f, 20f, 0f), 1.1f);
            // Uma única respirada baixa, para o silêncio não ser absoluto
            breathing.volume = 0.25f;
            breathing.pitch = 0.92f;
            if (breathing.clip != null) breathing.PlayOneShot(breathing.clip);
            yield return new WaitForSeconds(1.8f);

            // Ainda sentada, ela se acalma
            // Uma só gravação, duas legendas; a segunda indica ao jogador o próximo passo
            breathing.volume = 1f;
            breathing.pitch = 1f;
            if (nightmareLine != null) breathing.PlayOneShot(nightmareLine);
            subtitle = "Ah... foi só um pesadelo.";
            yield return new WaitForSeconds(3.2f);
            subtitle = "Meu Deus, preciso de um copo d'água.";
            yield return new WaitForSeconds(2.8f);
            subtitle = null;

            waitingToStand = true;
            var player = GetComponent<PlayerInputReader>();
            yield return null;
            while (!player.InteractPressed) yield return null;
            waitingToStand = false;

            var standingHead = standingPosition + Vector3.up * eyeHeight;
            yield return MoveHead(standingHead, Quaternion.Euler(0f, standingYaw, 0f), 1.8f);
            Finish();
        }

        /// Atalho de teste: encerra qualquer despertar e devolve o controle.
        public void Skip()
        {
            StopAllCoroutines();
            prompt = null;
            panting = false;
            Finish();
        }

        /// Tira o controle do jogador (o roteiro assume a câmera).
        public void Freeze() => SetControl(false);

        /// Falso despertar: ela acorda de novo na cama e, ao acender o abajur, vê o copo.
        public IEnumerator WakeAgain(Lamp lamp, Vector3 glassPosition)
        {
            SetControl(false);
            openness = 0f;
            subtitle = null;
            transform.SetPositionAndRotation(standingPosition, Quaternion.Euler(0f, standingYaw, 0f));
            head.SetPositionAndRotation(lyingPosition, Quaternion.Euler(-82f, 0f, 0f));
            lamp.Switch(false);
            yield return new WaitForSeconds(2f);   // o grito termina no escuro
            breathing.volume = 0.8f;
            panting = true;
            yield return new WaitForSeconds(1.5f);

            // Desta vez os olhos abrem de uma vez e ela se senta no susto
            yield return Eyes(1f, 0.3f);
            yield return MoveHead(sittingPosition, Quaternion.Euler(8f, 20f, 0f), 0.6f);
            yield return CalmDown(4f);

            var player = GetComponent<PlayerInputReader>();
            prompt = "Acender o abajur  [E]";
            yield return null;
            while (!player.InteractPressed) yield return null;
            prompt = null;
            lamp.Switch(true);
            yield return new WaitForSeconds(0.8f);
            var toGlass = Quaternion.LookRotation(glassPosition + Vector3.up * 0.05f - sittingPosition);
            yield return MoveHead(sittingPosition, toGlass, 1.8f);
            yield return new WaitForSeconds(4f);

            prompt = "Levantar  [E]";
            yield return null;
            while (!player.InteractPressed) yield return null;
            prompt = null;
            yield return MoveHead(standingPosition + Vector3.up * eyeHeight, Quaternion.Euler(0f, standingYaw, 0f), 1.8f);
            Finish();
        }

        IEnumerator Eyes(float target, float seconds)
        {
            float from = openness;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                openness = Mathf.SmoothStep(from, target, t / seconds);
                yield return null;
            }
            openness = target;
        }

        IEnumerator MoveHead(Vector3 position, Quaternion rotation, float seconds)
        {
            var fromPosition = head.position;
            var fromRotation = head.rotation;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / seconds);
                head.SetPositionAndRotation(Vector3.Lerp(fromPosition, position, k), Quaternion.Slerp(fromRotation, rotation, k));
                yield return null;
            }
            head.SetPositionAndRotation(position, rotation);
        }

        void Finish()
        {
            running = false;
            subtitle = null;
            waitingToStand = false;
            openness = 1f;
            head.localPosition = Vector3.up * eyeHeight;
            head.localRotation = Quaternion.identity;
            SetControl(true);
            breathing.Stop();
            breathing.volume = 0f;
        }

        // A respiração vai baixando até sumir.
        IEnumerator CalmDown(float seconds)
        {
            float from = breathing.volume;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                breathing.volume = Mathf.Lerp(from, 0f, t / seconds);
                yield return null;
            }
            panting = false;
            breathing.volume = 0f;
            breathing.Stop();
        }

        void SetControl(bool on)
        {
            GetComponent<CharacterController>().enabled = on;
            GetComponent<FirstPersonController>().enabled = on;
            GetComponent<PlayerInteractor>().enabled = on;
        }

        // Pálpebras: uma abertura curva, de borda esfumada, desenhada numa textura pequena.
        const int LidWidth = 96;
        const int LidHeight = 54;
        const float LidSoftness = 0.45f;

        Texture2D lids;
        Color32[] pixels;
        float paintedOpenness = -1f;

        void OnGUI()
        {
            if (subtitle != null) Caption(subtitle, Screen.height * 0.84f);
            else if (waitingToStand) Caption("Levantar  [E]", Screen.height * 0.6f);
            else if (prompt != null) Caption(prompt, Screen.height * 0.6f);
            if (openness >= 1f) return;
            if (!Mathf.Approximately(openness, paintedOpenness)) PaintLids();
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), lids, ScaleMode.StretchToFill, true);
        }

        void Caption(string text, float y)
        {
            subtitleStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, font = subtitleFont };
            subtitleStyle.fontSize = Mathf.RoundToInt(Screen.height * 0.042f);
            var area = new Rect(0, y, Screen.width, Screen.height * 0.08f);
            var previous = GUI.color;
            GUI.color = Color.black;
            GUI.Label(new Rect(area.x + 2, area.y + 2, area.width, area.height), text, subtitleStyle);
            GUI.color = previous;
            GUI.Label(area, text, subtitleStyle);
        }

        void PaintLids()
        {
            if (lids == null)
            {
                lids = new Texture2D(LidWidth, LidHeight, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                pixels = new Color32[LidWidth * LidHeight];
            }
            float haze = (1f - openness) * 0.4f;
            for (int y = 0; y < LidHeight; y++)
            {
                float ny = Mathf.Abs(y / (LidHeight - 1f) * 2f - 1f);
                for (int x = 0; x < LidWidth; x++)
                {
                    float nx = x / (LidWidth - 1f) * 2f - 1f;
                    float gap = openness * 2.2f * (1f - 0.3f * nx * nx);
                    float cover = Mathf.SmoothStep(0f, 1f, (ny - gap + LidSoftness) / LidSoftness);
                    pixels[y * LidWidth + x] = new Color32(0, 0, 0, (byte)(Mathf.Max(cover, haze) * 255f));
                }
            }
            lids.SetPixels32(pixels);
            lids.Apply();
            paintedOpenness = openness;
        }

        void OnDestroy()
        {
            if (lids != null) Destroy(lids);
        }
    }
}
