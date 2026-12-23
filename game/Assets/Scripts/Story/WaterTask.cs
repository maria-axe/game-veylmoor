using System.Collections;
using UnityEngine;
using Veylmoor.Interaction;
using Veylmoor.Player;

namespace Veylmoor.Story
{
    /// R5: pegar o copo, encher e beber, nessa ordem.
    public class WaterTask : MonoBehaviour
    {
        enum Step { OnCounter, Empty, Busy, Full }

        [SerializeField] Transform head;
        [SerializeField] PlayerInputReader input;
        [SerializeField] PlayerInteractor interactor;
        [SerializeField] Transform glass;
        [SerializeField] Transform water;
        [SerializeField] GameObject stream;
        [SerializeField] FirstPersonController movement;
        [SerializeField] AudioClip gulp;
        [SerializeField] AudioClip pour;   // água da torneira
        [SerializeField] Vector3 underTap = new Vector3(1.2f, 0.93f, 7.86f);

        const float FullHalfHeight = 0.05f;
        static readonly Vector3 InHand = new Vector3(0.17f, -0.2f, 0.45f);
        static readonly Vector3 AtMouth = new Vector3(0f, -0.11f, 0.18f);
        const float HeadBack = -8f;

        Step step = Step.OnCounter;
        Vector3 counterPosition;
        float level;
        GUIStyle style;
        AudioSource audioSource;

        public string TapPrompt => step switch
        {
            Step.OnCounter => "Preciso de um copo",
            Step.Empty => "Encher o copo",
            _ => null
        };

        /// Verdadeiro depois que ela bebe; a voz (R6) começa a partir daqui.
        public bool HasDrunk { get; private set; }

        public bool IsDrinking { get; private set; }

        /// No falso despertar o copo aparece pela metade, longe da cozinha.
        public void LeaveHalfFull(Vector3 position)
        {
            StopAllCoroutines();
            step = Step.Busy;   // a tarefa acabou
            audioSource.Stop();
            stream.SetActive(false);
            glass.SetParent(null, true);
            glass.SetPositionAndRotation(position, Quaternion.identity);
            glass.GetComponent<Collider>().enabled = false;
            SetLevel(0.5f);
        }

        public string PutBackPrompt => step == Step.Empty ? "Guardar o copo" : null;

        public void PutBack()
        {
            if (step != Step.Empty) return;
            step = Step.Busy;
            glass.SetParent(null, true);
            StartCoroutine(Then(ReturnRoutine(), Step.OnCounter));
        }

        void Start()
        {
            counterPosition = glass.position;
            stream.SetActive(false);
            SetLevel(0f);
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        public void PickUp()
        {
            if (step != Step.OnCounter) return;
            glass.GetComponent<Collider>().enabled = false;
            glass.SetParent(head, true);
            step = Step.Busy;
            StartCoroutine(Then(Move(InHand, 0f, 0.5f), Step.Empty));
        }

        public void Fill()
        {
            if (step != Step.Empty) return;
            step = Step.Busy;
            StartCoroutine(Then(FillRoutine(), Step.Full));
        }

        void Update()
        {
            // Só bebe quando não está mirando em outra coisa.
            if (step == Step.Full && !interactor.HasTarget && input.InteractPressed)
            {
                step = Step.Busy;
                StartCoroutine(Then(DrinkRoutine(), Step.Empty));
            }
        }

        IEnumerator Then(IEnumerator action, Step next)
        {
            yield return action;
            step = next;
        }

        IEnumerator FillRoutine()
        {
            glass.SetParent(null, true);
            yield return MoveWorld(underTap, 0.6f);
            stream.SetActive(true);
            if (pour != null) audioSource.PlayOneShot(pour);
            yield return ChangeLevel(1f, 2f);
            stream.SetActive(false);
            yield return new WaitForSeconds(0.3f);
            glass.SetParent(head, true);
            yield return Move(InHand, 0f, 0.6f);
        }

        // A cabeça vai para trás enquanto o copo chega à boca; o copo continua na mão depois.
        IEnumerator DrinkRoutine()
        {
            movement.enabled = false;
            IsDrinking = true;
            var looking = head.localRotation;
            StartCoroutine(TurnHead(Quaternion.Euler(HeadBack, 0f, 0f), 0.8f));
            yield return Move(AtMouth, -50f, 0.9f);

            StartCoroutine(ChangeLevel(0f, 2.1f));
            for (int i = 0; i < 3; i++)
            {
                audioSource.pitch = Random.Range(0.93f, 1.07f);
                if (gulp != null) audioSource.PlayOneShot(gulp);
                yield return new WaitForSeconds(0.7f);
            }

            StartCoroutine(TurnHead(looking, 0.8f));
            yield return Move(InHand, 0f, 0.8f);
            movement.enabled = true;
            IsDrinking = false;
            HasDrunk = true;
        }

        IEnumerator ReturnRoutine()
        {
            yield return MoveWorld(counterPosition, 0.6f);
            glass.GetComponent<Collider>().enabled = true;
        }

        IEnumerator TurnHead(Quaternion target, float seconds)
        {
            var from = head.localRotation;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                head.localRotation = Quaternion.Slerp(from, target, Mathf.SmoothStep(0f, 1f, t / seconds));
                yield return null;
            }
            head.localRotation = target;
        }

        IEnumerator Move(Vector3 localPosition, float tilt, float seconds)
        {
            var fromPosition = glass.localPosition;
            var fromRotation = glass.localRotation;
            var toRotation = Quaternion.Euler(tilt, 0f, 0f);
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / seconds);
                glass.localPosition = Vector3.Lerp(fromPosition, localPosition, k);
                glass.localRotation = Quaternion.Slerp(fromRotation, toRotation, k);
                yield return null;
            }
            glass.localPosition = localPosition;
            glass.localRotation = toRotation;
        }

        IEnumerator MoveWorld(Vector3 position, float seconds)
        {
            var fromPosition = glass.position;
            var fromRotation = glass.rotation;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / seconds);
                glass.SetPositionAndRotation(Vector3.Lerp(fromPosition, position, k), Quaternion.Slerp(fromRotation, Quaternion.identity, k));
                yield return null;
            }
            glass.SetPositionAndRotation(position, Quaternion.identity);
        }

        IEnumerator ChangeLevel(float target, float seconds)
        {
            float from = level;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                SetLevel(Mathf.Lerp(from, target, t / seconds));
                yield return null;
            }
            SetLevel(target);
        }

        void SetLevel(float value)
        {
            level = value;
            water.gameObject.SetActive(value > 0.01f);
            var scale = water.localScale;
            water.localScale = new Vector3(scale.x, FullHalfHeight * value, scale.z);
            water.localPosition = new Vector3(0f, 0.008f + FullHalfHeight * value, 0f);
        }

        void OnGUI()
        {
            if (step != Step.Full || interactor.HasTarget) return;
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 22 };
            GUI.Label(new Rect(Screen.width / 2f - 200, Screen.height / 2f + 16, 400, 32), "Beber  [E]", style);
        }
    }
}
