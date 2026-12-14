using UnityEngine;
using UnityEngine.UI;

namespace PosJaga
{
    public sealed class SeasonMarket : MonoBehaviour
    {
        [System.Serializable]
        public class Officer
        {
            public Transform model;
            public Text status;
            Vector3 start, target;
            public void Init() => start = model.position;
            public void Assign(Transform marker = null)
            {
                target = marker ? marker.position : start;
                status.text = marker ? marker.name : "Siap";
            }
            public void Move(float step) => model.position = Vector3.MoveTowards(model.position, target, step);
        }

        public Officer rani, damar, seno;
        public Transform gate, middle, storage, rear, field, south, cart, sign, jati, nisa;
        public GameObject spare, crowd, crates, radioBox, delegates, arrow, bench, rubble, chairs, directory;
        Vector3 cartTarget, cartHome, jatiHome, nisaHome, jatiTarget, nisaTarget;
        Quaternion wrongWay;

        void Awake()
        {
            rani.Init();
            damar.Init();
            seno.Init();
            cartHome = cart.position;
            jatiHome = jati.position;
            nisaHome = nisa.position;
            wrongWay = sign.localRotation;
        }

        public void Show(string history, StoryBeat beat, bool result, bool ending)
        {
            bool A(int i) => history.Length > i && history[i] == 'A';
            bool B(int i) => history.Length > i && history[i] == 'B';
            int chapter = beat.transform.parent.GetSiblingIndex() + 1;
            int count = history.Length;
            bool quake = chapter == 4;
            bool evacuation = quake && beat.transform.GetSiblingIndex() > 0;
            bool reunited = evacuation && count >= 11;
            sign.localRotation = count == 0 ? wrongWay : wrongWay * Quaternion.Euler(0,180,0);
            spare.SetActive(A(0));
            crowd.SetActive(beat.key == "B1-P2" && !result);
            crates.SetActive((chapter <= 2 && count >= 3 && count < 5) || (chapter == 5 && count < 14));
            radioBox.SetActive(A(7));
            delegates.SetActive(B(7));
            arrow.SetActive(A(8));
            bench.SetActive(B(8));
            rubble.SetActive(quake);
            directory.SetActive(B(11));
            chairs.SetActive(ending);
            nisaTarget = evacuation ? field.position + Vector3.right * .6f : nisaHome;
            jatiTarget = reunited ? field.position + Vector3.left * .6f : jatiHome;
            cart.gameObject.SetActive(beat.key == "B1-P2" || chapter == 2 || chapter == 5);
            cartTarget = cartHome;
            rani.Assign();
            damar.Assign();
            seno.Assign();
            switch (chapter)
            {
                case 1:
                    if (count > 0 && beat.key != "B1-P3" && count < 3)
                        (A(0) ? rani : damar).Assign(gate);
                    if (A(1) && beat.key == "B1-P2")
                        (A(0) ? seno : rani).Assign(middle);
                    if (count >= 2) cartTarget = B(1) ? rear.position : gate.position;
                    break;
                case 2:
                    if (B(3) && count < 5) rani.Assign(middle);
                    if (A(4) && beat.key == "B2-P2") (A(3) ? rani : seno).Assign(storage);
                    if (B(4) && beat.key == "B2-P2") damar.Assign(A(1) ? middle : rear);
                    cartTarget = count < 5 ? storage.position : jatiHome + Vector3.right * 1.8f;
                    break;
                case 3:
                    if (count == 7) (A(6) ? rani : damar).Assign(rear);
                    if (A(7))
                    {
                        damar.Assign(rear);
                        if (count == 8 && B(6)) seno.Assign(storage);
                        if (count == 8 && A(6)) rani.Assign(middle);
                    }
                    if (B(7)) rani.Assign(middle);
                    if (count == 9) seno.Assign(field);
                    break;
                case 4:
                    if (evacuation)
                    {
                        if (count >= 11)
                        {
                            (B(10) ? seno : rani).Assign(south);
                            (B(10) ? rani : seno).Assign(field);
                        }
                        damar.Assign(A(7) ? rear : middle);
                    }
                    break;
                case 5:
                    if (count >= 12 && count < 14) (A(11) ? rani : damar).Assign(gate);
                    if (A(12) && beat.key == "B5-P2") (A(11) ? seno : rani).Assign(rear);
                    cartTarget = count < 14 ? rear.position : jatiHome + Vector3.left * .85f;
                    break;
            }
        }

        void Update()
        {
            float step = 4 * Time.deltaTime;
            rani.Move(step);
            damar.Move(step);
            seno.Move(step);
            cart.position = Vector3.MoveTowards(cart.position, cartTarget, step);
            WalkToField(nisa, nisaTarget, step);
            WalkToField(jati, jatiTarget, step);
        }

        void WalkToField(Transform actor, Vector3 target, float step)
        {
            // Follow the aisle to the southern exit before crossing to the field.
            var aisle = middle.parent;
            Vector3 position = aisle.InverseTransformPoint(actor.position);
            if (target.z < south.position.z && position.z > south.localPosition.z)
            {
                if (position.x < -.4f)
                    target = middle.position;
                else
                    target = south.position;
            }
            actor.position = Vector3.MoveTowards(actor.position, target, step);
        }
    }
}
