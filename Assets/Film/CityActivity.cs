using System;
using UnityEngine.AI;
using Random = UnityEngine.Random;
using UnityEngine;

namespace PosJaga
{
    public sealed class CityActivity : MonoBehaviour
    {
        [Flags]
        public enum Bab { Pagi = 1, Kiriman = 2, Latihan = 4, Gempa = 8, Buka = 16 }
        public enum Gerak { Jalan, Mengobrol, Menyimak, Berkendara, Mengungsi, Berkumpul }

        [Serializable]
        public class Route
        {
            public Bab bab;
            public Gerak gerak;
            [Tooltip("Tujuan akhir kendaraan atau pengungsi. Warga biasa memakai daftar Stops.")]
            public Transform model, tujuan;
            [Min(0)] public float speed;
            [Range(0, 1)] public float phase;
            public Transform head, leftLeg, rightLeg, leftArm, rightArm;
            public Transform[] wheels;
            public NavMeshAgent agent;
            public Transform[] stops;
            public bool deliveryCrew;
            public string identity;
            public Transform mouth;
            Vector3 previousPosition, lips;
            Quaternion previousRotation;
            bool staged;

            public void Stage(Transform mark)
            {
                staged = true;
                previousPosition = model.position;
                previousRotation = model.rotation;
                if (mouth) lips = mouth.localScale;
                if (partner != null) partner.partner = null;
                partner = null;
                agent.enabled = false;
                destination = null;
                model.SetPositionAndRotation(mark.position, mark.rotation);
                leftLeg.localRotation = rightLeg.localRotation = Quaternion.identity;
                leftArm.localRotation = Quaternion.identity;
            }

            public void Pose(bool speaking, float time)
            {
                float wave = Mathf.Sin(time * 8);
                head.localRotation = Quaternion.Euler((speaking ? 4 : 7) * wave, 0, 0);
                rightArm.localRotation = Quaternion.Euler(speaking ? 42 + 18 * wave : 0, 0, 0);
                if (mouth) mouth.localScale = new Vector3(lips.x, lips.y *
                    (speaking ? 1.6f + .68f * Mathf.Sin(time * 27) : 1), lips.z);
            }

            public void Release()
            {
                if (!staged) return;
                staged = false;
                Pose(false, 0);
                model.SetPositionAndRotation(previousPosition, previousRotation);
                agent.enabled = true;
                agent.updateRotation = false;
                agent.isStopped = true;
            }

            [NonSerialized] public Route partner;
            [NonSerialized] public float availableAt;
            Vector3 start;
            Quaternion facing;
            float talkUntil, waitUntil, stride, stuck;
            bool answering;
            Transform destination;

            public void Remember()
            {
                start = model.position;
                facing = model.rotation;
            }

            public void Enter(bool visible)
            {
                partner = null;
                if (agent) agent.enabled = false;
                model.gameObject.SetActive(visible);
                if (!visible || !agent) return;

                destination = null;
                stride = stuck = waitUntil = 0;
                availableAt = deliveryCrew ? 0 : Random.Range(.12f, .9f);
                if (!NavMesh.SamplePosition(start, out var hit, 2, agent.areaMask))
                {
                    Debug.LogWarning("Di luar NavMesh: " + model.parent.name, model);
                    return;
                }
                model.SetPositionAndRotation(hit.position, facing);
                agent.enabled = true;
                agent.updatePosition = true;
                agent.speed = (speed > 0 ? speed : .75f) * Random.Range(.94f, 1.07f);
                agent.updateRotation = false;
                agent.isStopped = true;
            }

            public void Drive(float time, bool wide)
            {
                if (model.gameObject.activeSelf != wide) model.gameObject.SetActive(wide);
                if (!wide || !tujuan) return;
                float travel = time * speed;
                float u = travel / Mathf.Max(.01f, tujuan.localPosition.magnitude) + phase;
                model.localPosition = tujuan.localPosition * Mathf.Repeat(u, 1);
                foreach (var wheel in wheels)
                    wheel.localRotation = Quaternion.Euler(0, 0, -travel * Mathf.Rad2Deg / .37f);
            }

            public bool Ready(float time) => agent && agent.isActiveAndEnabled &&
                agent.isOnNavMesh && partner == null && time >= availableAt;

            public void Greet(Route other, float until, bool reply)
            {
                partner = other;
                answering = reply;
                talkUntil = until;
                availableAt = until + Random.Range(3f, 7f);
            }

            void Walk(float time, float dt)
            {
                if (destination && !agent.pathPending)
                {
                    stuck = agent.velocity.sqrMagnitude < .01f ? stuck + dt : 0;
                    if (!agent.hasPath || agent.pathStatus != NavMeshPathStatus.PathComplete ||
                        agent.remainingDistance <= agent.stoppingDistance + .08f || stuck > 2.5f)
                    {
                        agent.ResetPath();
                        destination = null;
                        waitUntil = time + Random.Range(.6f, 2.4f);
                    }
                }
                if (!destination && time >= waitUntil)
                {
                    Transform next = tujuan;
                    if (gerak != Gerak.Mengungsi)
                    {
                        if (stops == null || stops.Length == 0) return;
                        next = stops[Random.Range(0, stops.Length)];
                    }
                    waitUntil = time + .35f;
                    if (next && NavMesh.SamplePosition(next.position, out var hit, 1, agent.areaMask)
                        && Vector3.Distance(hit.position, model.position) > .55f && agent.SetDestination(hit.position))
                    {
                        destination = next;
                        stuck = 0;
                    }
                }
            }

            public void Tick(float time, float dt, Transform attention, bool festive)
            {
                if (!agent || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;
                if (!agent.updatePosition)
                {
                    agent.nextPosition = model.position;
                    agent.updatePosition = true;
                }
                if (partner != null && (attention || time >= talkUntil)) partner = null;
                bool talking = partner != null;
                bool hold = attention || talking;
                if (agent.isStopped != hold) agent.isStopped = hold;
                if (!hold) Walk(time, dt);

                Vector3 look = attention ? attention.position - model.position :
                    talking ? partner.model.position - model.position : agent.desiredVelocity;
                look.y = 0;
                if (look.sqrMagnitude > .01f)
                    model.rotation = Quaternion.RotateTowards(model.rotation,
                        Quaternion.LookRotation(-look), 245 * dt);

                float speedNow = hold ? 0 : agent.velocity.magnitude;
                stride += speedNow * dt * 7;
                float swing = Mathf.Sin(stride) * Mathf.Clamp01(speedNow * 1.6f);
                float cycle = time * 2.4f + phase * 6.28f;
                bool speaker = talking && ((talkUntil - time < 1.24f) == answering);
                float wave = deliveryCrew ? 76 + 7 * Mathf.Sin(time * 5) :
                    festive ? 118 + 19 * Mathf.Sin(time * 10) : 58 + 23 * Mathf.Sin(time * 7);
                leftLeg.localRotation = Quaternion.Euler(swing * 28, 0, 0);
                rightLeg.localRotation = Quaternion.Euler(-swing * 28, 0, 0);
                if (leftArm) leftArm.localRotation = Quaternion.Euler(-swing * 21, 0, 0);
                if (rightArm) rightArm.localRotation = Quaternion.RotateTowards(rightArm.localRotation,
                    Quaternion.Euler(speaker ? wave : swing * 21, 0, 0), dt * 360);
                float nod = talking && !speaker ? 10 * Mathf.Sin(time * 7) : 4 * Mathf.Cos(cycle);
                head.localRotation = Quaternion.Euler(nod, Mathf.Sin(cycle * .48f) * 6, 0);
            }
        }

        public Route[] routes;
        public SocialVoices voices;
        public Camera lens;
        [NonSerialized] public float ambientWindow;
        public StoryBeat meeting, drill, drillEnd, inspection;
        public Transform loudspeaker;
        [Range(1, 4)] public float greetingDistance = 2.35f;
        [Range(0, 1)] public float greetingChance = .68f;
        Bab active;
        bool gathered, listening, checking;
        float elapsed, nextCheck;

        void Awake()
        {
            foreach (var route in routes) route.Remember();
        }

        public void SetScene(int chapter, StoryBeat beat)
        {
            Bab next = (Bab)(1 << (chapter - 1));
            int index = beat.transform.GetSiblingIndex();
            bool arrived = next == Bab.Gempa && meeting && index >= meeting.transform.GetSiblingIndex();
            listening = next == Bab.Latihan && drill && drillEnd &&
                index >= drill.transform.GetSiblingIndex() && index <= drillEnd.transform.GetSiblingIndex();
            checking = beat == inspection;
            if (next == active && arrived == gathered) return;
            active = next;
            gathered = arrived;
            elapsed = nextCheck = 0;
            foreach (var r in routes)
                r.Enter((r.bab & active) != 0 && (r.gerak != Gerak.Mengungsi || !gathered)
                    && (r.gerak != Gerak.Berkumpul || gathered));
        }

        void Meet()
        {
            foreach (var a in routes)
            {
                if (!a.Ready(elapsed)) continue;
                Route match = null;
                float best = greetingDistance * greetingDistance;
                foreach (var b in routes)
                {
                    if (a == b || !b.Ready(elapsed)) continue;
                    if (checking && a.deliveryCrew != b.deliveryCrew) continue;
                    float d = (a.model.position - b.model.position).sqrMagnitude;
                    if (d >= best || a.agent.Raycast(b.model.position, out _)) continue;
                    match = b;
                    best = d;
                }
                if (match == null) continue;
                a.availableAt = elapsed + 1;
                float chance = greetingChance;
                if (voices && voices.Familiar(a, match)) chance += (1 - chance) * .35f;
                if (!(checking && a.deliveryCrew) && Random.value >= chance) continue;
                if (voices) voices.Encounter(a, match, lens, ambientWindow);
                float until = elapsed + Random.Range(2.45f, 3.65f);
                a.Greet(match, until, false);
                match.Greet(a, until, true);
            }
        }

        public void Freeze()
        {
            foreach (var r in routes)
            {
                var agent = r.agent;
                if (!agent || !agent.isActiveAndEnabled || !agent.isOnNavMesh || !agent.updatePosition) continue;
                agent.isStopped = true;
                agent.updatePosition = false;
            }
        }

        public void Animate(float delta, bool wide)
        {
            if (delta <= 0)
            {
                Freeze();
                return;
            }
            elapsed += delta;
            if (voices) voices.Ambient(delta);
            if (!listening && active != Bab.Gempa && elapsed >= nextCheck)
            {
                Meet();
                nextCheck = elapsed + .32f;
            }
            foreach (var r in routes)
            {
                if ((r.bab & active) == 0) continue;
                if (r.gerak == Gerak.Berkendara) r.Drive(elapsed, wide);
                else r.Tick(elapsed, delta, listening ? loudspeaker : null, active == Bab.Buka);
            }
        }
    }
}
