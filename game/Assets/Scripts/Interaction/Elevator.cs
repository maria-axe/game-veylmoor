using System;
using System.Collections;
using UnityEngine;

namespace Veylmoor.Interaction
{
    /// O elevador não se move de verdade: cada parada tem a sua cabine, e a jogadora é
    /// levada de uma para a outra, na mesma posição, enquanto as portas estão fechadas.
    public class Elevator : MonoBehaviour
    {
        [Serializable]
        public class Stop
        {
            public int level;             // 7 = apartamento, 0 = lazer, -1 = estacionamento; a parada dos andares 1 a 6 muda
            public GameObject floor;      // o que existe do lado de fora
            public Transform cabin;
            public Transform leftDoor, rightDoor;
            public Renderer[] displays;
            [NonSerialized] public float open;
        }

        const float Slide = 0.52f;

        [SerializeField] Stop[] stops;
        [SerializeField] Texture2D[] digits;   // G, L, 1 ... 7
        [SerializeField] CharacterController player;
        [SerializeField] AudioClip ding, motor, doorSound;
        [SerializeField] Renderer[] doorPlates;   // placas do corredor dos andares 1 a 6
        [SerializeField] Texture2D[] plateNumbers; // 101..104, 201..204 ... 601..604

        int current;
        bool wantOpen;
        AudioSource audioSource;
        Vector3[] leftClosed, rightClosed;

        public bool Busy { get; private set; }

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            leftClosed = new Vector3[stops.Length];
            rightClosed = new Vector3[stops.Length];
            for (int i = 0; i < stops.Length; i++)
            {
                leftClosed[i] = stops[i].leftDoor.localPosition;
                rightClosed[i] = stops[i].rightDoor.localPosition;
                Show(i, stops[current].level);
            }
        }

        public void Call(int stop)
        {
            if (!Busy && stop == current) StartCoroutine(Arrive(1.5f));
        }

        public void GoTo(int level)
        {
            if (Busy) return;
            // Paradas: 0 = 7º andar, 1 = estacionamento, 2 = lazer, 3 = os andares iguais (1 a 6)
            int target = level == 7 ? 0 : level == -1 ? 1 : level == 0 ? 2 : 3;
            if (target == current && level == stops[current].level) Open(true);
            else StartCoroutine(Travel(target, level));
        }

        /// Volta ao 7º andar, fechado (atalho de teste).
        public void ResetHome()
        {
            StopAllCoroutines();
            Busy = false;
            wantOpen = false;
            for (int i = 0; i < stops.Length; i++)
            {
                stops[i].open = 0f;
                if (i > 0) stops[i].floor.SetActive(false);
                Show(i, stops[0].level);
            }
            current = 0;
        }

        IEnumerator Arrive(float delay)
        {
            if (wantOpen) yield break;
            Busy = true;
            yield return new WaitForSeconds(delay);
            Play(ding);
            Open(true);
            Busy = false;
        }

        IEnumerator Travel(int target, int destination)
        {
            var from = stops[current];
            if (!Inside(from)) yield break;
            Busy = true;
            Open(false);
            while (from.open > 0f)
            {
                if (InDoorway(from)) { Open(true); Busy = false; yield break; }
                yield return null;
            }

            var to = stops[target];
            int start = from.level;
            Play(motor);
            int step = Math.Sign(destination - start);
            for (int level = start; level != destination; level += step)
            {
                Show(current, level);
                yield return new WaitForSeconds(Mathf.Clamp(3.2f / Mathf.Abs(destination - start), 0.4f, 1.6f));
            }

            to.level = destination;
            if (target == 3) Number(destination);
            to.floor.SetActive(true);
            var offset = to.cabin.position - from.cabin.position;
            player.enabled = false;
            player.transform.position += offset;
            player.enabled = true;
            if (from != to) from.floor.SetActive(false);
            current = target;
            Show(current, destination);

            audioSource.Stop();
            Play(ding);
            yield return new WaitForSeconds(0.6f);
            Open(true);
            Busy = false;
        }

        void Update()
        {
            var stop = stops[current];
            if (wantOpen && !Busy && Vector3.Distance(player.transform.position, stop.cabin.position) > 3.5f) Open(false);
            if (!wantOpen && !Busy && stop.open > 0f && InDoorway(stop)) Open(true);

            for (int i = 0; i < stops.Length; i++)
            {
                var s = stops[i];
                s.open = Mathf.MoveTowards(s.open, i == current && wantOpen ? Slide : 0f, 0.6f * Time.deltaTime);
                s.leftDoor.localPosition = leftClosed[i] + Vector3.left * s.open;
                s.rightDoor.localPosition = rightClosed[i] + Vector3.right * s.open;
            }
        }

        void Open(bool open)
        {
            if (wantOpen != open) Play(doorSound);
            wantOpen = open;
        }

        bool Inside(Stop stop)
        {
            var p = stop.cabin.InverseTransformPoint(player.transform.position);
            return Mathf.Abs(p.x) < 0.85f && p.z > 0.3f && p.z < 1.75f;
        }

        bool InDoorway(Stop stop)
        {
            var p = stop.cabin.InverseTransformPoint(player.transform.position);
            return Mathf.Abs(p.x) < 0.7f && p.z > -0.35f && p.z <= 0.45f;
        }

        void Show(int stop, int level)
        {
            var block = new MaterialPropertyBlock();
            block.SetTexture("_BaseMap", digits[level + 1]);
            foreach (var display in stops[stop].displays) display.SetPropertyBlock(block);
        }

        void Number(int floor)
        {
            var block = new MaterialPropertyBlock();
            for (int i = 0; i < doorPlates.Length; i++)
            {
                block.SetTexture("_BaseMap", plateNumbers[(floor - 1) * 4 + i]);
                doorPlates[i].SetPropertyBlock(block);
            }
        }

        void Play(AudioClip clip)
        {
            if (clip != null) audioSource.PlayOneShot(clip);
        }
    }
}
