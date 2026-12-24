using System.Collections;
using UnityEngine;
using Veylmoor.Interaction;

namespace Veylmoor.Story
{
    /// A parada no posto: a gasolina acaba, ela abastece e o atendente sabe o nome dela.
    public class GasStation : MonoBehaviour
    {
        enum Step { Driving, Empty, Pumping, ToPay, Talking, Key, Done }

        [SerializeField] MotoRide moto;          // opcional: o modelo não vai para o Git
        [SerializeField] GameObject road;
        [SerializeField] Transform head;         // a câmera dela
        [SerializeField] Transform entrance;     // onde o motor começa a falhar
        [SerializeField] Transform counter;      // em frente ao balcão
        [SerializeField] Transform attendant;
        [SerializeField] Transform attendantHead;
        [SerializeField] GameObject key;
        [SerializeField] Light[] lights;
        [SerializeField] GameObject[] glows;   // o que brilha e apaga junto com a força
        [SerializeField] Transform[] pumps;
        [SerializeField] GameObject barrier;    // ela não segue viagem antes da chave
        [SerializeField] Font subtitleFont;
        [SerializeField] AudioClip[] voices;     // as oito falas, na ordem da conversa
        [SerializeField] AudioSource carolVoice;
        [SerializeField] AudioSource attendantVoice;   // sai de onde ele está

        Step step;
        string subtitle, thought;
        float thoughtUntil;
        bool wasRiding;
        float[] intensity;
        GUIStyle style;

        void Awake()
        {
            intensity = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++) intensity[i] = lights[i].intensity;
            attendant.gameObject.SetActive(false);
            key.SetActive(false);
        }

        public string PromptFor(bool isKey) =>
            isKey ? (step == Step.Key ? "Pegar a chave" : null) : (step == Step.Empty ? "Abastecer" : null);

        public void Use(bool isKey)
        {
            if (!isKey && step == Step.Empty)
            {
                if (BikeAtPump()) StartCoroutine(Pump());
                else Think("Preciso trazer a moto para perto da bomba.", 3f);
            }
            if (isKey && step == Step.Key)
            {
                step = Step.Done;
                key.SetActive(false);
                if (moto != null) moto.NoFuel = false;
                barrier.SetActive(false);
                Think("É a chave da cabana...", 4f);
            }
        }

        void Update()
        {
            if (!road.activeSelf)
            {
                if (step != Step.Driving) Restart();
                return;
            }
            if (moto == null) return;

            if (step == Step.Driving && moto.Riding && Flat(moto.transform.position, entrance.position) < 10f)
            {
                step = Step.Empty;
                moto.Reserve = true;
                barrier.SetActive(true);
                Think("A gasolina está acabando. Preciso parar no posto.", 5f);
            }
            if (moto.Riding && !wasRiding && step != Step.Driving && step != Step.Done)
                Think(step == Step.Empty ? "Só tem a reserva. Tenho que chegar na bomba." : "Tenho que pagar antes de ir.", 3f);
            wasRiding = moto.Riding;

            if (step == Step.ToPay && !moto.Riding && Flat(head.position, counter.position) < 1.8f)
                StartCoroutine(Talk());

            // Ele quase não se mexe: só a cabeça a acompanha, devagar
            if (attendant.gameObject.activeSelf)
            {
                var to = head.position - attendantHead.position;
                attendantHead.rotation = Quaternion.RotateTowards(attendantHead.rotation,
                    Quaternion.LookRotation(to), 18f * Time.deltaTime);
            }
        }

        IEnumerator Pump()
        {
            step = Step.Pumping;
            subtitle = null;
            Think("Abastecendo...", 3f);
            yield return new WaitForSeconds(1.6f);
            yield return Flicker();
            yield return new WaitForSeconds(1.2f);
            step = Step.ToPay;
            moto.Reserve = false;
            moto.NoFuel = true;   // só sai depois de acertar na loja
            Think("Agora é só pagar lá dentro.", 4f);
        }

        IEnumerator Talk()
        {
            step = Step.Talking;
            thought = null;
            yield return new WaitForSeconds(1f);
            Think("Olá? Tem alguém aqui?", 3f);
            carolVoice.PlayOneShot(voices[0]);

            // Ele aparece quando ela desvia os olhos do balcão
            float limit = Time.time + 6f;
            while (Time.time < limit && Angle(attendantHead.position) < 65f) yield return null;
            Power(0f);
            yield return new WaitForSeconds(0.35f);
            attendant.gameObject.SetActive(true);
            Power(1f);

            limit = Time.time + 8f;
            while (Time.time < limit && Angle(attendantHead.position) > 30f) yield return null;
            yield return new WaitForSeconds(1.2f);
            thought = null;

            yield return Say(1, "Atendente: Faz tempo que ninguém sobe essa estrada.");
            yield return Say(2, "Carol: Só quero pagar a gasolina.");
            yield return Say(3, "Atendente: Já está paga.");
            yield return Say(4, "Carol: Paga? Por quem?");
            yield return Say(5, "Atendente: Por você. Da última vez.");
            yield return Say(6, "Carol: Eu nunca estive aqui.");
            yield return Say(7, "Atendente: Foi o que você disse da última vez, Carol.");
            yield return new WaitForSeconds(1f);

            yield return Flicker();
            Power(0f);
            yield return new WaitForSeconds(2.2f);
            attendant.gameObject.SetActive(false);
            key.SetActive(true);
            Power(1f);
            step = Step.Key;
        }

        bool BikeAtPump()
        {
            foreach (var pump in pumps)
                if (moto != null && Flat(moto.transform.position, pump.position) < 3.8f) return true;
            return false;
        }

        IEnumerator Flicker()
        {
            foreach (var level in new[] { 0.1f, 1f, 0f, 0.7f, 0.05f, 1f })
            {
                Power(level);
                yield return new WaitForSeconds(Random.Range(0.05f, 0.16f));
            }
        }

        // As ímpares são dele, as pares são dela
        IEnumerator Say(int index, string line)
        {
            var clip = voices[index];
            (index % 2 == 1 ? attendantVoice : carolVoice).PlayOneShot(clip);
            subtitle = line;
            yield return new WaitForSeconds(clip.length + 0.5f);
            subtitle = null;
            yield return new WaitForSeconds(0.25f);
        }

        void Power(float level)
        {
            for (int i = 0; i < lights.Length; i++) lights[i].intensity = intensity[i] * level;
            foreach (var glow in glows) glow.SetActive(level > 0.3f);
        }

        void Think(string line, float seconds)
        {
            thought = line;
            thoughtUntil = Time.time + seconds;
        }

        float Angle(Vector3 point) => Vector3.Angle(head.forward, point - head.position);

        static float Flat(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

        void Restart()
        {
            StopAllCoroutines();
            carolVoice.Stop();
            attendantVoice.Stop();
            step = Step.Driving;
            subtitle = thought = null;
            wasRiding = false;
            attendant.gameObject.SetActive(false);
            key.SetActive(false);
            barrier.SetActive(false);
            if (intensity != null) Power(1f);
        }

        /// Atalho de teste: leva a moto para pouco antes do posto.
        public void JumpNear()
        {
            Restart();
            if (moto != null) moto.MoveTo(entrance.position - entrance.forward * 40f, entrance.forward);
        }

        void OnGUI()
        {
            var line = subtitle ?? (Time.time < thoughtUntil ? thought : null);
            if (line == null) return;
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, font = subtitleFont };
            style.fontSize = Mathf.RoundToInt(Screen.height * 0.042f);
            var area = new Rect(0, Screen.height * 0.82f, Screen.width, Screen.height * 0.08f);
            var previous = GUI.color;
            GUI.color = Color.black;
            GUI.Label(new Rect(area.x + 2, area.y + 2, area.width, area.height), line, style);
            GUI.color = previous;
            GUI.Label(area, line, style);
        }
    }
}
