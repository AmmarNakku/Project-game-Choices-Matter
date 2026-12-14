using UnityEngine;

namespace PosJaga
{
    public sealed class ShotList : MonoBehaviour
    {
        public Transform establishing, outcomeA, outcomeB;
        [Min(0)] public float openingSeconds = 2.4f;
        [Range(8,32)] public float charactersPerSecond = 18;
    }
}
