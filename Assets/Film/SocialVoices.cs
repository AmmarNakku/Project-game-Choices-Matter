using System;
using System.Collections.Generic;
using UnityEngine;
using Route = PosJaga.CityActivity.Route;

namespace PosJaga
{
    public sealed class SocialVoices : MonoBehaviour
    {
        [Serializable] public class Exchange
        {
            public string id, first, second;
            public AudioClip call, reply;
        }

        [Serializable] public class Scene
        {
            public StoryBeat beat;
            public Transform cameraPoint, left, right;
            public string firstId, secondId;
            public string firstName, secondName;
            public string topic, alternative, unfamiliar;
            [Tooltip("Nomor keputusan Season 1 mulai dari 1. Nol untuk percakapan tanpa cabang.")]
            public int choice;
            public int sharedChapter;
        }

        [Serializable] public class Bond
        {
            public string pair;
            public int meetings, chapters;
            public string lastTopic;
        }

        [Serializable] class Journal { public List<Bond> entries = new List<Bond>(); }
        string Key = "PosJaga.S1.Social.v1";
        bool temporary;
        public void BeforeChapter(int chapter)
        {
            if (!temporary) return;
            foreach (var item in journal.entries)
            {
                item.chapters &= (1 << chapter) - 1;
                item.lastTopic = "";
            }
            journal.entries.RemoveAll(item => item.chapters == 0);
        }

        public void SelectSlot(int index, bool replay)
        {
            Key = "PosJaga.S1.Social.v1" + (index == 0 ? "" : "." + index);
            temporary = replay;
        }
        public CityActivity city;
        public AudioSource voice;
        [NonSerialized] public float gain = 1;
        public Exchange[] exchanges;
        public Scene[] scenes;
        [Range(0, 1)] public float backgroundVolume = .32f;
        public IReadOnlyList<Bond> Relationships => journal.entries;
        Journal journal = new Journal();
        Scene cue;
        Exchange dialogue, background;
        Route left, right;
        Bond bond;
        string history;
        int chapter, turn;
        float defaultPitch;
        float nextAmbient, replyAt;
        bool pending;
        public bool Speaking => turn > 0;

        void Awake() => defaultPitch = voice.pitch;

        public void Load(bool newGame)
        {
            journal = new Journal();
            if (newGame) { nextAmbient = 0; if (!temporary) PlayerPrefs.DeleteKey(Key); return; }
            string saved = PlayerPrefs.GetString(Key);
            if (saved.Length == 0) return;
            try { journal = JsonUtility.FromJson<Journal>(saved) ?? new Journal(); }
            catch (ArgumentException) { journal = new Journal(); }
            if (journal.entries == null) journal = new Journal();
        }

        public void Save() { if (!temporary) PlayerPrefs.SetString(Key, JsonUtility.ToJson(journal)); }

        Bond Find(string a, string b, bool add)
        {
            string pair = string.CompareOrdinal(a, b) < 0 ? a + "/" + b : b + "/" + a;
            var item = journal.entries.Find(x => x.pair == pair);
            if (item == null && add)
            {
                item = new Bond { pair = pair };
                journal.entries.Add(item);
            }
            return item;
        }

        public bool Familiar(Route a, Route b) => Find(a.identity, b.identity, false) != null;

        void Remember(Bond item, string topic)
        {
            item.meetings++;
            item.chapters |= 1 << (chapter - 1);
            item.lastTopic = topic;
            Save();
        }

        public void Prepare(StoryBeat beat, int number, string choices, bool allow)
        {
            Stop();
            chapter = number;
            history = choices;
            cue = allow ? Array.Find(scenes, s => s.beat == beat) : null;
            pending = cue != null;
        }

        public void Pause(bool value)
        {
            if (value) voice.Pause();
            else voice.UnPause();
        }

        public void Stop()
        {
            voice.Stop();
            voice.pitch = defaultPitch;
            background = null;
            if (Speaking)
            {
                left.Release();
                right.Release();
            }
            turn = 0;
            pending = false;
        }

        public bool Next(out Transform point, out string who, out string words, out float seconds)
        {
            point = null;
            who = words = "";
            seconds = 0;
            if (turn == 2)
            {
                Remember(bond, dialogue.id);
                Stop();
                return false;
            }
            if (pending)
            {
                pending = false;
                left = Array.Find(city.routes, r => r.identity == cue.firstId);
                right = Array.Find(city.routes, r => r.identity == cue.secondId);
                if (left == null || right == null || !left.model.gameObject.activeInHierarchy ||
                    !right.model.gameObject.activeInHierarchy) return false;

                bond = Find(cue.firstId, cue.secondId, true);
                string topic = cue.topic;
                if (cue.sharedChapter > 0 && (bond.chapters & (1 << (cue.sharedChapter - 1))) == 0)
                    topic = cue.unfamiliar;
                else if (cue.choice > 0 && history.Length >= cue.choice && history[cue.choice-1] == 'B')
                    topic = cue.alternative;
                else if (cue.choice == 0 && bond.meetings >= 4 && (bond.chapters & 1) != 0 && !string.IsNullOrEmpty(cue.alternative))
                    topic = cue.alternative;
                dialogue = Array.Find(exchanges, e => e.id == topic);
                if (dialogue == null || !dialogue.call || !dialogue.reply) return false;
                left.Stage(cue.left);
                right.Stage(cue.right);
            }
            else if (!Speaking) return false;

            bool first = ++turn == 1;
            point = cue.cameraPoint;
            who = first ? cue.firstName : cue.secondName;
            words = first ? dialogue.first : dialogue.second;
            voice.Stop();
            background = null;
            voice.volume = .85f * gain;
            voice.pitch = defaultPitch * (cue.firstId == "sari" ? (first ? 1.08f : .93f) : 1f);
            voice.clip = first ? dialogue.call : dialogue.reply;
            voice.Play();
            seconds = voice.clip.length / voice.pitch + .38f;
            return true;
        }

        public void Pose()
        {
            if (!Speaking) return;
            float t = voice.time;
            left.Pose(turn == 1 && voice.isPlaying, t);
            right.Pose(turn == 2 && voice.isPlaying, t);
        }

        public void Encounter(Route a, Route b, Camera lens, float remaining)
        {
            var item = Find(a.identity, b.identity, true);
            string topic = item.meetings == 0 ? "sapa" : item.meetings >= 3 ? "akrab" : "lagi";
            if (item.meetings == 0 && chapter == 1 && remaining >= 2.6f) topic = "baru";
            if (item.meetings >= 3 && chapter == 5 && remaining >= 3.9f) topic = "pulang";
            if (topic == item.lastTopic) topic = item.meetings >= 3 ? "kabar" : "lewat";
            Remember(item, topic);
            if (Speaking || background != null || Time.time < nextAmbient || remaining < 1.6f) return;
            Vector3 pos = lens.WorldToViewportPoint((a.head.position + b.head.position) * .5f);
            if (pos.z <= 0 || pos.z > 35 || pos.x < .05f || pos.x > .95f || pos.y < .25f || pos.y > .94f) return;
            var clip = Array.Find(exchanges, e => e.id == topic);
            if (clip == null || !clip.call || !clip.reply || clip.call.length + clip.reply.length + .24f > remaining) return;
            background = clip;
            voice.volume = backgroundVolume * gain;
            voice.clip = clip.call;
            voice.Play();
            replyAt = clip.call.length + .14f;
            nextAmbient = Time.time + 8;
        }

        public void Ambient(float dt)
        {
            if (background == null || dt <= 0) return;
            replyAt -= dt;
            if (replyAt <= 0)
            {
                voice.clip = background.reply;
                voice.Play();
                background = null;
            }
        }
    }
}
