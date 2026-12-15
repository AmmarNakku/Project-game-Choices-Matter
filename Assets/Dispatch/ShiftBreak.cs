using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PosJaga
{
    public sealed class ShiftBreak : MonoBehaviour
    {
        [Serializable] public class Activity
        {
            public string title, friend;
            public Transform view;
            [TextArea] public string greeting;
            public string sayA, sayB;
            [TextArea] public string replyA, replyB, laterA, laterB;
        }

        [Serializable] public class Chapter
        {
            public StoryBeat after, incident;
            public string title;
            public Transform view;
            public int decision, surpriseDecision;
            [TextArea] public string introA, introB, surpriseA, surpriseB;
            [TextArea] public string returnA, returnB;
            public Activity[] activities;
        }

        [Serializable] public class Landmark
        {
            public int decision;
            public GameObject ifA, ifB;
        }

        [Serializable] class Journal
        {
            public string answers = ".....";
            public int pending = -1, activity = -1;
            public string history;
        }

        public SeasonDesk desk;
        public Chapter[] chapters;
        public Landmark[] landmarks;
        public GameObject panel;
        public Text heading, title, words, first, second, footer;
        public Button left, right, leave;
        public RawImage portraitA, portraitB;
        public GameObject souvenir, yellow, red;
        public bool Active => panel.activeSelf;
        SeasonFilm Film => desk.film;
        Journal log;
        string key;
        int index;
        Transform view;
        float shotTime;
        Chapter Current => chapters[index];

        void Awake()
        {
            left.onClick.AddListener(() => Choose(0));
            right.onClick.AddListener(() => Choose(1));
            leave.onClick.AddListener(Finish);
        }

        public void Load(int slot, bool fresh, int replay)
        {
            key = "PosJaga.Breaks.v1." + slot;
            log = new Journal();
            if (!fresh && PlayerPrefs.HasKey(key))
            {
                var saved = JsonUtility.FromJson<Journal>(PlayerPrefs.GetString(key));
                if (saved != null && saved.history != null && saved.answers?.Length == chapters.Length &&
                    saved.answers.All(c => ".-ABCD".Contains(c)) &&
                    (replay >= 0 ? saved.history.StartsWith(desk.Choices) : saved.history == desk.Choices))
                    log = saved;
            }
            if (replay >= 0)
            {
                log.answers = log.answers.Substring(0, replay).PadRight(chapters.Length, '.');
                log.pending = log.activity = -1;
            }
        }

        public void Save()
        {
            if (desk.Replaying || log == null) return;
            log.history = desk.Choices;
            PlayerPrefs.SetString(key, JsonUtility.ToJson(log));
        }

        public void Hide()
        {
            panel.SetActive(false);
            view = null;
        }

        public void Scenery(string choices)
        {
            foreach (var item in landmarks)
            {
                int i = item.decision - 1;
                item.ifA.SetActive(i >= 0 && i < choices.Length && choices[i] == 'A');
                item.ifB.SetActive(i >= 0 && i < choices.Length && choices[i] == 'B');
            }
            souvenir.SetActive(log.answers[0] == 'B');
            yellow.SetActive(log.answers[4] == 'A');
            red.SetActive(log.answers[4] == 'B');
        }

        Activity Selected(int chapter)
        {
            int code = log.answers[chapter] - 'A';
            return code < 0 || code > 3 ? null : chapters[chapter].activities[code / 2];
        }

        public string Friend(int chapter) => Selected(chapter)?.friend;

        // Only append to story text. The original actions, voice cues and outcome summary stay intact.
        public string Aside(StoryBeat beat, bool result)
        {
            int chapter = beat.transform.parent.GetSiblingIndex();
            var data = chapters[chapter];
            if (beat.key == "B5-P2" && result)
                return "\n\n" + (desk.Choices[0] == 'A' ? data.returnA : data.returnB);
            if (beat.key == "B5-P3" && !result && Selected(chapter) != null)
                return "\n\n" + Friend(chapter) + "    " + Memory(chapter);
            if (beat != data.incident || (beat.key.Length > 0 && !result)) return "";
            string text = "";
            if (chapter > 0)
            {
                var prior = Selected(chapter - 1);
                if (prior != null)
                    text = "\n\n" + prior.friend + "    " + Memory(chapter - 1);
            }
            bool a = desk.Choices[data.surpriseDecision - 1] == 'A';
            return text + "\n\n" + (a ? data.surpriseA : data.surpriseB);
        }

        public string Memory(int chapter)
        {
            var activity = Selected(chapter);
            if (activity == null) return "";
            return (log.answers[chapter] - 'A') % 2 == 0 ? activity.laterA : activity.laterB;
        }

        public bool Offer(bool resume = false)
        {
            var beat = desk.Pages[desk.Page];
            index = beat.transform.parent.GetSiblingIndex();
            if (Current.after != beat || (resume && log.pending != index)) return false;
            if (!resume && log.answers[index] != '.') return false;
            Film.StopFilm();
            Film.subtitles.SetActive(false);
            Film.options.SetActive(false);
            Film.skip.gameObject.SetActive(false);
            Film.pause.gameObject.SetActive(true);
            panel.SetActive(true);
            log.pending = index;
            desk.Save();
            Paint();
            return true;
        }

        void Paint()
        {
            bool menu = log.activity < 0;
            bool answered = Selected(index) != null;
            left.gameObject.SetActive(!answered);
            right.gameObject.SetActive(!answered);
            portraitA.gameObject.SetActive(menu);
            portraitB.gameObject.SetActive(menu);
            footer.text = answered ? "Lanjut cerita" : "Lewati jeda";
            heading.text = "WAKTU SANTAI    /    BAB " + (index + 1);
            if (menu)
            {
                title.text = Current.title;
                words.text = desk.Choices[Current.decision - 1] == 'A' ? Current.introA : Current.introB;
                view = Current.view;
                first.text = Current.activities[0].title;
                second.text = Current.activities[1].title;
                portraitA.texture = Photo(Current.activities[0]);
                portraitB.texture = Photo(Current.activities[1]);
            }
            else
            {
                var activity = Current.activities[log.activity];
                title.text = activity.friend;
                view = activity.view;
                words.text = !answered ? activity.greeting :
                    (log.answers[index] - 'A') % 2 == 0 ? activity.replyA : activity.replyB;
                first.text = activity.sayA;
                second.text = activity.sayB;
                if (answered) heading.text = "KENANGAN BARU    /    " + activity.title;
            }
            foreach (var label in new[] { first, second })
            {
                var rect = label.rectTransform;
                rect.anchoredPosition = new Vector2(menu ? 35 : 0, 0);
                rect.sizeDelta = new Vector2(menu ? 302 : 365, 71);
            }
            shotTime = 0;
            if (desk.menu) desk.menu.Record(title.text, words.text);
            EventSystem.current.SetSelectedGameObject((answered ? leave : left).gameObject);
        }

        Texture2D Photo(Activity a) => Film.dispatch.people.First(p => p.label == a.friend).photo;

        void Choose(int choice)
        {
            if (!Active || Film.Paused || Selected(index) != null) return;
            if (log.activity < 0) log.activity = choice;
            else
            {
                Write((char)('A' + log.activity * 2 + choice));
                Scenery(desk.Choices);
            }
            desk.Save();
            Paint();
        }

        void Write(char value)
        {
            char[] chars = log.answers.ToCharArray();
            chars[index] = value;
            log.answers = new string(chars);
        }

        void Finish()
        {
            if (!Active || Film.Paused) return;
            if (log.answers[index] == '.') Write('-');
            log.pending = log.activity = -1;
            Hide();
            desk.Save();
            desk.ContinueAfterBreak();
        }

        void LateUpdate()
        {
            if (!view || Film.Paused) return;
            shotTime += Time.deltaTime;
            var lens = Film.lens;
            float drift = Mathf.SmoothStep(0, .09f, shotTime / 3) * Film.motion;
            lens.transform.SetPositionAndRotation(view.position + view.forward * drift, view.rotation);
            lens.fieldOfView = Mathf.Max(Film.fieldOfView, Camera.HorizontalToVerticalFieldOfView(60, lens.aspect));
        }
    }
}
