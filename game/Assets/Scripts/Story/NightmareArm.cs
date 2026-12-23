using UnityEngine;

namespace Veylmoor.Story
{
    /// O braço que sai do breu. +Z aponta para quem ele quer agarrar.
    public class NightmareArm : MonoBehaviour
    {
        [SerializeField] Transform[] joints;
        [SerializeField] float[] curl;   // quanto cada junta fecha, em graus

        [SerializeField] Transform[] hands;

        Quaternion[] open;
        Vector3[] apart;

        /// 1 = mãos na largura total, menos = mais juntas.
        public void Spread(float amount)
        {
            if (apart == null)
            {
                apart = new Vector3[hands.Length];
                for (int i = 0; i < hands.Length; i++) apart[i] = hands[i].localPosition;
            }
            for (int i = 0; i < hands.Length; i++)
                hands[i].localPosition = new Vector3(apart[i].x * amount, apart[i].y, apart[i].z);
        }

        /// 0 = mão aberta, 1 = fechada.
        public void Grip(float amount)
        {
            if (open == null)
            {
                open = new Quaternion[joints.Length];
                for (int i = 0; i < joints.Length; i++) open[i] = joints[i].localRotation;
            }
            for (int i = 0; i < joints.Length; i++)
                joints[i].localRotation = open[i] * Quaternion.Euler(curl[i] * amount, 0f, 0f);
        }
    }
}
