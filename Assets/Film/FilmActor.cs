using UnityEngine;

namespace PosJaga
{
    [DefaultExecutionOrder(50)]
    public sealed class FilmActor : MonoBehaviour
    {
        public Transform eyes, mouth, head, arm, closeUp;
        public bool speaking;
        public Transform leftBrow, rightBrow;
        public MainCast performance;
        Quaternion rest, relaxed, leftRest, rightRest;
        Vector3 lips, mouthPosition, leftPosition, rightPosition;
        float clock;

        void Awake()
        {
            rest = head.localRotation;
            relaxed = arm.localRotation;
            lips = mouth.localScale;
            mouthPosition = mouth.localPosition;
            clock = Mathf.Repeat(transform.position.x, 4);
            if (!leftBrow || !rightBrow) return;
            leftRest = leftBrow.localRotation;
            rightRest = rightBrow.localRotation;
            leftPosition = leftBrow.localPosition;
            rightPosition = rightBrow.localPosition;
        }

        void LateUpdate()
        {
            if (performance && performance.Paused) return;
            clock += Time.deltaTime;
            bool active = speaking && performance && performance.Current != null;
            float open = active ? performance.Openness : 0;
            float lift = 0, slant = 0, tilt = 0, eye = 1, smile = 1, asymmetry = 0;
            if (active)
            {
                switch (performance.Current.mood)
                {
                    case MainCast.Mood.Gembira:
                        lift = .025f; eye = .78f; smile = 1.29f; tilt = 5; break;
                    case MainCast.Mood.Cemas:
                        lift = .018f; slant = 24; eye = 1.15f; smile = .83f; tilt = -4; break;
                    case MainCast.Mood.Tegas:
                        lift = -.022f; slant = -11; eye = .86f; break;
                    case MainCast.Mood.Penasaran:
                        lift = .012f; asymmetry = .027f; eye = 1.12f; tilt = 8; break;
                    case MainCast.Mood.Lega:
                        lift = .009f; slant = 11; eye = .72f; smile = 1.18f; tilt = -5; break;
                    default:
                        slant = 6; smile = 1.1f; tilt = 2; break;
                }
            }
            float blend = 1 - Mathf.Exp(-Time.deltaTime * 14);
            float nod = 1.7f * Mathf.Sin(clock * (active ? 4 : 1.8f)) + 3 * open;
            head.localRotation = Quaternion.Slerp(head.localRotation, rest *
                Quaternion.Euler(nod, 4 * Mathf.Sin(clock * .91f), tilt), blend);
            float blink = Mathf.Repeat(clock, 3.8f) < .115f ? .09f : 1;
            eyes.localScale = new Vector3(1, eye * blink, 1);
            if (leftBrow && rightBrow)
            {
                lift += open * .009f;
                leftBrow.localPosition = Vector3.Lerp(leftBrow.localPosition, leftPosition + Vector3.up * (lift + asymmetry), blend);
                rightBrow.localPosition = Vector3.Lerp(rightBrow.localPosition, rightPosition + Vector3.up * (lift - asymmetry), blend);
                leftBrow.localRotation = Quaternion.Slerp(leftBrow.localRotation, leftRest * Quaternion.Euler(0,0,slant), blend);
                rightBrow.localRotation = Quaternion.Slerp(rightBrow.localRotation, rightRest * Quaternion.Euler(0,0,-slant), blend);
            }
            mouth.localPosition = mouthPosition + Vector3.down * (.012f * open);
            mouth.localScale = new Vector3(lips.x * smile * (active ? performance.Width : 1),
                lips.y * (1 + open * 2.15f), lips.z);
            arm.localRotation = Quaternion.Slerp(arm.localRotation, relaxed *
                Quaternion.Euler(active ? 23 + 21 * open + 6 * Mathf.Sin(clock * 3) : 0, 0, 0), blend);
        }
    }
}
