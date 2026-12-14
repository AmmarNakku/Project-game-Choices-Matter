using UnityEngine;

namespace PosJaga
{
    public sealed class StoryBeat : MonoBehaviour
    {
        public string chapter, title, source;
        [TextArea(3, 10)] public string dialogue;
        public string key;
        public Response a, b;

        [System.Serializable]
        public class Response
        {
            [TextArea(2, 5)] public string action;
            [TextArea(3, 9)] public string outcome;
            public string summary;
        }

        [System.Serializable]
        public class Memory
        {
            public string key;
            [TextArea] public string ifA, ifB;
        }
        public Memory[] memories;
    }
}
