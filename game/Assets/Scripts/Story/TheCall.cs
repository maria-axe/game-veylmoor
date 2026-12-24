using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Veylmoor.Interaction;

namespace Veylmoor.Story
{
    /// R6 e R7: a porta dos fundos abre enquanto ela bebe, alguém chama,
    /// duas mãos tentam agarrá-la e ela acorda: ainda era o pesadelo.
    public class TheCall : MonoBehaviour
    {
        [SerializeField] WaterTask water;
        [SerializeField] Door backDoor;
        [SerializeField] AudioSource voice;   // posicionada lá fora, para vir de uma direção
        [SerializeField] Font subtitleFont;
        [SerializeField] AudioClip secondCall;   // o chamado para a cabana

        [Header("Falas da Carol")]
        [SerializeField] AudioClip whatIsGoingOn;
        [SerializeField] AudioClip isSomeoneThere;
        [SerializeField] AudioClip scream;   // quando é agarrada; sem palavras

        [Header("O agarrão e o falso despertar")]
        [SerializeField] NightmareArm arm;
        [SerializeField] AudioClip grabSound;
        [SerializeField] Transform head;
        [SerializeField] WakeUpSequence wakeUp;
        [SerializeField] Lamp lamp;
        [SerializeField] GameObject doorwayBlock;   // impede que ela saia antes da hora
        [SerializeField] GameObject darkness;   // o breu do pesadelo atrás da porta
        [SerializeField] GameObject hallway;   // o que há de verdade lá fora: o corredor do prédio
        [SerializeField] Vector3 doorway = new Vector3(-1.15f, 1.2f, 7.47f);
        [SerializeField] Vector3 nightstand = new Vector3(-0.22f, 0.7f, -2.13f);
        [SerializeField] float reach = 1.5f;
        [SerializeField] Elevator lift;
        [SerializeField] MotoRide moto;   // opcional: o modelo não vai para o Git
        [SerializeField] RoadTrip trip;
        [SerializeField] GasStation station;
        [SerializeField] Cabin cabin;

        AudioSource carol;
        string subtitle;
        GUIStyle style;

        IEnumerator Start()
        {
            arm.gameObject.SetActive(false);
            carol = gameObject.AddComponent<AudioSource>();
            carol.playOnAwake = false;
            carol.spatialBlend = 0f;   // a voz dela não vem de lá fora

            while (!water.IsDrinking && !water.HasDrunk) yield return null;
            yield return new WaitForSeconds(1.2f);
            backDoor.OpenByItself();
            while (!water.HasDrunk) yield return null;

            // Espera ela olhar para a porta (ou desiste depois de um tempo)
            float limit = Time.time + 12f;
            while (!SeesDoorway() && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.8f);
            yield return Say(voice, voice.clip, "Carol...", 0.45f, 2.2f);
            yield return Say(carol, whatIsGoingOn, "O que está acontecendo?", 1f, 3f);

            yield return new WaitForSeconds(2.5f);
            yield return Say(voice, secondCall, "Volte para a cabana...", 0.6f, 2.8f);
            yield return new WaitForSeconds(0.6f);
            yield return Say(carol, isSomeoneThere, "Tem alguém aí?", 1f, 2.4f);

            // Enquanto ela não chega perto, o chamado insiste
            float again = Time.time + 9f;
            while (DistanceToDoorway() > reach)
            {
                if (Time.time > again)
                {
                    yield return Say(voice, voice.clip, "Carol...", 0.45f, 2.2f);
                    again = Time.time + 9f;
                }
                yield return null;
            }
            yield return Grab();
        }

        IEnumerator Grab()
        {
            wakeUp.Freeze();
            var eyes = head.position;
            var toEyes = (eyes - doorway).normalized;
            float length = Vector3.Distance(eyes, doorway);
            var looking = head.rotation;
            var atDoor = Quaternion.LookRotation(doorway - eyes);

            // As mãos surgem no vão, devagar, enquanto ela vira o rosto para lá
            arm.gameObject.SetActive(true);
            arm.transform.rotation = Quaternion.LookRotation(toEyes);
            arm.Grip(0f);
            arm.Spread(0.7f);   // juntas, para passar pelo vão
            bool screamed = false;
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                // Ela grita assim que vê as mãos vindo
                if (!screamed && t >= 0.25f)
                {
                    screamed = true;
                    subtitle = null;
                    carol.Stop();
                    carol.volume = 1f;
                    if (scream != null) carol.PlayOneShot(scream);
                }
                float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                arm.transform.position = doorway + toEyes * Mathf.Lerp(-0.45f, 0.15f, k);
                head.rotation = Quaternion.Slerp(looking, atDoor, Mathf.Clamp01(t / 0.4f));
                yield return null;
            }

            // E dá o bote
            var from = arm.transform.position;
            var to = eyes - toEyes * 0.62f + Vector3.down * 0.1f;
            for (float t = 0f; t < 0.28f; t += Time.deltaTime)
            {
                float k = t / 0.28f;
                arm.transform.position = Vector3.Lerp(from, to, k * k);
                arm.Spread(Mathf.Lerp(0.7f, 1f, k));
                arm.Grip(Mathf.Clamp01(k * 2f - 1f));
                head.rotation = Quaternion.LookRotation(doorway - eyes);
                yield return null;
            }
            arm.Grip(1f);
            voice.Stop();
            carol.PlayOneShot(grabSound);

            // Ela é puxada para o breu
            for (float t = 0f; t < 0.35f; t += Time.deltaTime)
            {
                var pull = -toEyes * Mathf.Min(length * 0.6f, t * 1.6f);
                head.position = eyes + pull + Random.insideUnitSphere * 0.015f;
                arm.transform.position = to + pull;
                yield return null;
            }

            var waking = StartCoroutine(wakeUp.WakeAgain(lamp, nightstand));   // já começa de olhos fechados
            arm.gameObject.SetActive(false);
            BecomeAwake();
            yield return waking;
        }

        // Acordada, a porta dos fundos é só a porta de serviço do apartamento
        void BecomeAwake()
        {
            backDoor.ResetLocked();
            backDoor.Unlock();
            doorwayBlock.SetActive(false);
            darkness.SetActive(false);
            hallway.SetActive(true);
            water.LeaveHalfFull(nightstand);
        }

#if UNITY_EDITOR
        // Atalhos de teste (só no editor): P pula para depois do despertar, na porta de serviço;
        // O vai direto para a estrada, já na moto; I vai para pouco antes do posto; U, para o fim da estrada.
        void Update()
        {
            if (Keyboard.current == null) return;
            bool gas = Keyboard.current.iKey.wasPressedThisFrame;
            bool end = Keyboard.current.uKey.wasPressedThisFrame;
            bool road = gas || end || Keyboard.current.oKey.wasPressedThisFrame;
            if (!road && !Keyboard.current.pKey.wasPressedThisFrame) return;
            StopAllCoroutines();
            subtitle = null;
            if (carol != null) carol.Stop();
            voice.Stop();
            arm.gameObject.SetActive(false);
            trip.ResetHome();
            if (moto != null) moto.ResetHome();
            wakeUp.Skip();
            lift.ResetHome();
            lamp.Switch(true);
            BecomeAwake();
            var player = wakeUp.GetComponent<CharacterController>();
            player.enabled = false;
            player.transform.SetPositionAndRotation(new Vector3(0.3f, 0.05f, 7.45f), Quaternion.Euler(0f, 270f, 0f));
            player.enabled = true;
            if (road) trip.JumpToRoad();
            if (gas) station.JumpNear();
            if (end) cabin.JumpNear();
        }
#endif

        float DistanceToDoorway()
        {
            var offset = head.position - doorway;
            offset.y = 0f;
            return offset.magnitude;
        }

        bool SeesDoorway()
        {
            var inside = doorway + Vector3.right * 0.3f;   // um passo para dentro do vão
            return Vector3.Angle(head.forward, inside - head.position) < 40f
                && !Physics.Linecast(head.position, inside, ~0, QueryTriggerInteraction.Ignore);
        }

        IEnumerator Say(AudioSource source, AudioClip clip, string line, float volume, float seconds)
        {
            source.volume = volume;
            if (clip != null) source.PlayOneShot(clip);
            subtitle = line;
            yield return new WaitForSeconds(seconds);
            subtitle = null;
        }

        void OnGUI()
        {
            if (subtitle == null) return;
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, font = subtitleFont };
            style.fontSize = Mathf.RoundToInt(Screen.height * 0.042f);
            var area = new Rect(0, Screen.height * 0.84f, Screen.width, Screen.height * 0.08f);
            var previous = GUI.color;
            GUI.color = Color.black;
            GUI.Label(new Rect(area.x + 2, area.y + 2, area.width, area.height), subtitle, style);
            GUI.color = previous;
            GUI.Label(area, subtitle, style);
        }
    }
}
