using UnityEngine;
using Veylmoor.Player;

namespace Veylmoor.Interaction
{
    /// A moto da Carol: subir, pilotar em primeira pessoa e descer.
    public class MotoRide : MonoBehaviour, IInteractable
    {
        [SerializeField] Transform seat;        // altura dos olhos; +Z é a frente da moto
        [SerializeField] Transform lean;        // o que inclina nas curvas
        [SerializeField] Transform head;
        [SerializeField] PlayerInputReader input;
        [SerializeField] PlayerInteractor interactor;
        [SerializeField] FirstPersonController walking;
        [SerializeField] CharacterController walker;
        [SerializeField] CharacterController body;   // colisão da moto em movimento
        [SerializeField] BoxCollider parked;
        [SerializeField] Light headlight;
        [SerializeField] AudioSource engine;
        [SerializeField] float topSpeed = 11f;
        [SerializeField] GameObject arms;       // os braços dela no guidão
        [SerializeField] GameObject hands;      // as mãos, presas ao guidão
        [SerializeField] Transform steering;    // guidão, garfo, roda da frente e farol
        [SerializeField] Vector3 steeringAxis = Vector3.up;   // eixo do garfo, no espaço do pai
        [SerializeField] Transform[] sleeves;   // mangas: origem no punho, +Z vai para o ombro
        [SerializeField] Transform[] cuffs;     // onde cada punho está, preso ao guidão

        public bool Riding { get; private set; }
        public bool NoFuel { get; set; }   // o motor morre e ela só embala até parar
        public bool Reserve { get; set; }   // na reserva: anda, mas devagar
        public bool HighBeam => headlight.enabled && highBeam;
        bool highBeam;
        float lowIntensity, lowRange, lowAngle, lowInner;
        public bool Frozen { get; set; }   // o roteiro segura a moto (tela escurecida)
        public float TopSpeed { get => topSpeed; set => topSpeed = value; }
        Transform homeParent;
        public string Prompt => Riding ? null : "Subir na moto";

        float speed, pitch, yaw, tilt, steer, sinceLook;
        Quaternion steeringRest = Quaternion.identity;
        Vector3[] shoulders;
        int mountedFrame;
        bool homeKnown;   // a garagem começa desligada: a vaga só é lida quando ela liga
        Vector3 homePosition, headRest;
        Quaternion homeRotation;
        GUIStyle style;

        void Awake()
        {
            homeParent = transform.parent;
            homePosition = transform.position;
            homeRotation = transform.rotation;
            homeKnown = true;
            body.enabled = false;
            headlight.enabled = false;
            lowIntensity = headlight.intensity;
            lowRange = headlight.range;
            lowAngle = headlight.spotAngle;
            lowInner = headlight.innerSpotAngle;
            if (steering != null) steeringRest = steering.localRotation;
            // Os ombros ficam parados no corpo dela; as mangas apontam do punho para eles
            shoulders = new Vector3[sleeves.Length];
            for (int i = 0; i < sleeves.Length; i++) shoulders[i] = seat.InverseTransformPoint(sleeves[i].position + sleeves[i].forward * 0.4f);
            if (arms != null) arms.SetActive(false);
            if (hands != null) hands.SetActive(false);
        }

        // Farol alto: vai mais longe e aponta um pouco mais para cima
        void Beam(bool high)
        {
            if (high != highBeam) headlight.transform.Rotate(high ? -5f : 5f, 0f, 0f, Space.Self);
            highBeam = high;
            headlight.intensity = lowIntensity * (high ? 3.5f : 1f);
            headlight.range = lowRange * (high ? 2.6f : 1f);
            headlight.spotAngle = lowAngle * (high ? 0.85f : 1f);
            headlight.innerSpotAngle = lowInner * (high ? 0.85f : 1f);
        }

        // Vira o guidão (e tudo que vai preso nele)
        void Steer(float angle)
        {
            if (steering != null) steering.localRotation = Quaternion.AngleAxis(angle, steeringAxis) * steeringRest;
        }

        public void Interact()
        {
            if (Riding) return;
            Riding = true;
            mountedFrame = Time.frameCount;
            speed = pitch = yaw = steer = tilt = 0f;
            headRest = head.localPosition;
            walking.enabled = false;
            interactor.enabled = false;
            walker.enabled = false;
            parked.enabled = false;
            body.enabled = true;
            headlight.enabled = true;
            engine.Play();
            if (arms != null) arms.SetActive(true);
            if (hands != null) hands.SetActive(true);
        }

        void GetOff()
        {
            // Desce para o lado esquerdo; se ali houver parede, para o direito
            var side = -seat.right;
            if (Physics.Raycast(transform.position + Vector3.up * 0.8f, side, 1.1f, ~0, QueryTriggerInteraction.Ignore)) side = -side;
            Dismount();
            walker.transform.position = transform.position + side * 0.9f + Vector3.up * 0.05f;
            walker.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(seat.forward, Vector3.up));
            walker.enabled = true;
        }

        void Dismount()
        {
            Riding = false;
            speed = 0f;
            body.enabled = false;
            parked.enabled = true;
            headlight.enabled = false;
            engine.Stop();
            if (arms != null) arms.SetActive(false);
            if (hands != null) hands.SetActive(false);
            lean.localRotation = Quaternion.identity;
            Steer(0f);
            head.localPosition = headRest;
            head.localRotation = Quaternion.identity;
            walking.enabled = true;
            interactor.enabled = true;
        }

        /// Volta para a vaga (atalho de teste).
        public void ResetHome()
        {
            if (!homeKnown) return;   // nunca saiu da vaga
            if (Riding) { Dismount(); walker.enabled = true; }
            Frozen = NoFuel = Reserve = false;
            Beam(false);
            transform.SetParent(homeParent, true);
            transform.SetPositionAndRotation(homePosition, homeRotation);
        }

        /// Leva a moto (com ela em cima) para outro lugar, apontando para a direção dada.
        public void MoveTo(Vector3 position, Vector3 forward)
        {
            transform.SetParent(null, true);
            body.enabled = false;
            var toFront = Quaternion.Inverse(transform.rotation) * seat.rotation;
            var flat = Quaternion.Euler(0f, toFront.eulerAngles.y, 0f);
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(forward) * Quaternion.Inverse(flat));
            body.enabled = Riding;
            yaw = pitch = tilt = 0f;
        }

        void Update()
        {
            if (!Riding || Frozen) return;
            var move = input.Move;
            if (input.LightPressed) headlight.enabled = !headlight.enabled;
            if (input.HighBeamPressed)
            {
                Beam(!HighBeam);   // com o farol apagado, G já acende no alto
                headlight.enabled = true;
            }

            // O guidão responde na hora, mesmo parada; em alta velocidade vira menos
            float fast = Mathf.Clamp01(Mathf.Abs(speed) / topSpeed);
            steer = Mathf.MoveTowards(steer, move.x * Mathf.Lerp(26f, 12f, fast), 90f * Time.deltaTime);
            Steer(steer);

            // Acelera, freia e dá ré devagar
            float target = move.y > 0f ? (Reserve ? 4.5f : topSpeed) : move.y < 0f ? -1.5f : 0f;
            float rate = move.y > 0f ? 4f : move.y < 0f && speed > 0f ? 9f : 2f;
            if (Reserve && speed > 4.5f) rate = 6f;   // o motor engasga até a marcha lenta
            if (NoFuel) { target = 0f; rate = 6f; }
            speed = Mathf.MoveTowards(speed, target, rate * Time.deltaTime);

            // A moto só vira em movimento
            float turn = steer / Mathf.Lerp(26f, 12f, fast) * Mathf.Clamp(speed / 3f, -1f, 1f) * 55f;
            transform.Rotate(0f, turn * Time.deltaTime, 0f, Space.World);
            // Inclina para dentro da curva (tilt negativo = direita)
            tilt = Mathf.Lerp(tilt, -move.x * Mathf.Clamp01(speed / topSpeed) * 16f, 5f * Time.deltaTime);
            var front = Vector3.ProjectOnPlane(seat.forward, Vector3.up).normalized;
            lean.localRotation = Quaternion.AngleAxis(tilt, lean.parent.InverseTransformDirection(front));

            var forward = Vector3.ProjectOnPlane(seat.forward, Vector3.up).normalized;
            var travel = forward * Mathf.Sign(speed);
            if (Mathf.Abs(speed) > 0.1f && Physics.Raycast(transform.position + Vector3.up * 0.6f, travel, out var hit, 1.35f, ~0, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(transform) && Vector3.Dot(hit.normal, travel) < -0.6f)
                speed = 0f;   // bateu de frente; de raspão, ela desliza
            body.Move((forward * speed + Vector3.down * 4f) * Time.deltaTime);

            engine.pitch = 0.85f + Mathf.Abs(speed) / topSpeed * 1.3f;
            engine.volume = NoFuel ? 0f : 0.35f + Mathf.Abs(speed) / topSpeed * 0.3f;

            var look = input.Look;
            if (float.IsFinite(look.x) && float.IsFinite(look.y))
            {
                yaw = Mathf.Clamp(yaw + look.x, -110f, 110f);
                pitch = Mathf.Clamp(pitch - look.y, -45f, 55f);
                sinceLook = look.sqrMagnitude > 0.01f ? 0f : sinceLook + Time.deltaTime;
            }
            // Andando, o olhar volta sozinho para a frente
            if (sinceLook > 0.8f && Mathf.Abs(speed) > 1f) yaw = Mathf.MoveTowards(yaw, 0f, 70f * Time.deltaTime);

            if (input.InteractPressed && Time.frameCount != mountedFrame && Mathf.Abs(speed) < 0.6f) GetOff();
        }

        void LateUpdate()
        {
            if (!Riding) return;
            walker.transform.position = transform.position;
            head.position = seat.position;
            head.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(seat.forward, Vector3.up))
                            * Quaternion.Euler(pitch, yaw, tilt * 0.35f);

            for (int i = 0; i < sleeves.Length; i++)
            {
                sleeves[i].position = cuffs[i].position;
                sleeves[i].rotation = Quaternion.LookRotation(seat.TransformPoint(shoulders[i]) - cuffs[i].position, seat.up);
            }
        }

        void OnGUI()
        {
            if (!Riding) return;
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 18 };
            GUI.Label(new Rect(Screen.width / 2f - 300, Screen.height - 40, 600, 30),
                $"{Mathf.RoundToInt(Mathf.Abs(speed) * 3.6f)} km/h    W acelera · S freia · A/D vira · F farol · G alta · E desce (parada)", style);
        }
    }
}
