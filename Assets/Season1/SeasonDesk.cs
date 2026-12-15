using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PosJaga
{
    public sealed class SeasonDesk : MonoBehaviour
    {
        public SeasonFilm film;
        ShiftBreak Breaks => film ? film.breaks : null;
        public Transform story;
        public SeasonMarket market;
        public Text chapter, heading, title, dialogue, note, source, progress;
        public Button first, second, next, restart;
        public AudioSource radio;
        public AudioClip signal;
        public Camera deskCamera;
        public SeasonMenu menu;
        int slot, replayChapter = -1;
        public bool Replaying => replayChapter >= 0;
        public StoryBeat[] Pages => pages;
        public int Page => page;
        public string Choices => choices;
        static string Key(int index) => "PosJaga.S1.v1" + (index == 0 ? "" : "." + index);
        StoryBeat[] pages;
        int page;
        string choices = "";
        bool result, reviewing;
        float originalSize, readyAt;
        bool started;

        void Start()
        {
            pages = story.GetComponentsInChildren<StoryBeat>(true);
            originalSize = deskCamera.orthographicSize;
            Fit();
            first.onClick.AddListener(() => Choose('A'));
            second.onClick.AddListener(() => Choose('B'));
            next.onClick.AddListener(Continue);
            restart.onClick.AddListener(Restart);
            started = true;
            if (menu) menu.Initialize(this);
            else Begin(0, false);

        }

        void Fit()
        {
            deskCamera.orthographicSize = originalSize * Mathf.Max(1, (1440f / 840) / deskCamera.aspect);
        }

        void Update()
        {
            if (started && !film) Fit();
        }

        public bool Read(int index, out int saved, out string log)
        {
            saved = 0;
            log = "";
            string[] parts = PlayerPrefs.GetString(Key(index)).Split('|');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int p) || p < 0 || p >= pages.Length) return false;
            int before = pages.Take(p).Count(x => x.key.Length > 0);
            int length = parts[1].Length;
            if (parts[1].Trim('A','B').Length > 0 || length < before ||
                length > before + (pages[p].key.Length > 0 ? 1 : 0)) return false;
            log = parts[1];
            saved = p;
            return true;
        }

        public void Begin(int index, bool fresh, int chapter = -1)
        {
            slot = index;
            replayChapter = chapter;
            Read(index, out page, out choices);
            if (fresh) { page = 0; choices = ""; }
            if (Replaying)
            {
                page = Array.FindIndex(pages, b => b.transform.parent.GetSiblingIndex() == chapter);
                choices = choices.Substring(0, pages.Take(page).Count(b => b.key.Length > 0));
            }
            if (Breaks) Breaks.Load(slot, fresh, replayChapter);
            if (film && film.dispatch && film.dispatch.investigation)
                film.dispatch.investigation.Load(slot, fresh, replayChapter);
            result = choices.Length > pages.Take(page).Count(b => b.key.Length > 0);
            reviewing = false;
            if (film && film.voices)
            {
                film.voices.SelectSlot(index, Replaying);
                film.voices.Load(fresh || !PlayerPrefs.HasKey(Key(index)));
                if (Replaying) film.voices.BeforeChapter(chapter);
            }
            Save();
            Display();
        }

        public void Save()
        {
            if (Replaying) return;
            if (Breaks) Breaks.Save();
            if (film && film.voices) film.voices.Save();
            PlayerPrefs.SetString(Key(slot), page + "|" + choices);
            PlayerPrefs.Save();
        }

        public void SkipToChoice()
        {
            while (page < pages.Length - 1 && (result || pages[page].key.Length == 0))
            {
                if (ReplayFinished()) return;
                page++;
                result = false;
            }
            Save();
            Display();
            if (pages[page].key.Length > 0) film.SkipToChoice();
        }

        bool ReplayFinished()
        {
            if (!Replaying || !menu || pages[page + 1].transform.parent.GetSiblingIndex() == replayChapter)
                return false;
            menu.ReturnHome();
            return true;
        }

        void Restart()
        {
            if (Time.unscaledTime < readyAt) return;
            if (menu) { menu.ReturnHome(); return; }
            if (!reviewing && page != pages.Length - 1)
            {
                reviewing = true;
                Display();
                return;
            }
            if (film && film.voices) film.voices.Load(true);
            page = 0;
            choices = "";
            result = reviewing = false;
            Save();
            Display();
        }

        public void Choose(char id)
        {
            if (Time.unscaledTime < readyAt || reviewing || result || pages[page].key.Length == 0) return;
            if (menu && menu.Confirm(id)) return;
            Commit(id);
        }

        public void Commit(char id)
        {
            choices += id;
            result = true;
            Save();
            if (film && film.dispatch && film.AtChoice) film.dispatch.Send(id, Display);
            else Display();
        }

        void Continue()
        {
            if (Time.unscaledTime < readyAt) return;
            if (Breaks && Breaks.Active) return;
            if (Breaks && !reviewing && (result || pages[page].key.Length == 0) && Breaks.Offer()) return;
            ContinueAfterBreak();
        }

        internal void ContinueAfterBreak()
        {
            if (reviewing)
                reviewing = false;
            else if (page < pages.Length - 1 && (result || pages[page].key.Length == 0))
            {
                if (ReplayFinished()) return;
                page++;
                result = false;
                Save();
            }
            Display();
        }

        string Format(string value) => FormatFor(value, choices);

        public static string FormatFor(string value, string choices)
        {
            return value.Replace("{lorong}", choices.StartsWith("A") ? "Pak Seno" : "Rani")
                .Replace("{gudang}", choices.Length > 3 && choices[3] == 'A' ? "Rani" : "Pak Seno")
                .Replace("{kiriman}", choices.Length > 11 && choices[11] == 'A' ? "Pak Seno" : "Rani");
        }

        string Recall(StoryBeat beat)
        {
            string lines = "";
            foreach (var memory in beat.memories)
            {
                int index = Array.FindIndex(pages, x => x.key == memory.key);
                if (index < 0 || index >= page) continue;
                int position = pages.Take(index).Count(x => x.key.Length > 0);
                string line = choices[position] == 'A' ? memory.ifA : memory.ifB;
                if (line.Length > 0) lines += line + "\n";
            }
            return Format(lines.TrimEnd());
        }

        static void Caption(Button button, string label)
        {
            button.GetComponentInChildren<Text>(true).text = label;
        }

        void Display()
        {
            readyAt = Time.unscaledTime + .18f;
            var beat = pages[page];
            bool decision = beat.key.Length > 0;
            bool ending = page == pages.Length - 1;
            bool choosing = decision && !result && !reviewing;
            first.gameObject.SetActive(choosing);
            second.gameObject.SetActive(choosing);
            next.gameObject.SetActive(!choosing && !ending);
            restart.gameObject.SetActive(page > 0);
            Caption(restart, menu ? "Menu utama" : ending ? "Mainkan lagi" : reviewing ? "Ya, mulai ulang" : "Mulai ulang");
            Caption(next, reviewing ? "Kembali ke giliran" : result ? "Teruskan" : "Lanjut");
            chapter.text = (Replaying ? "Putar ulang   /   " : "") + beat.chapter;
            progress.text = choices.Length + " / 14  keputusan";
            title.text = beat.title;
            source.text = beat.source;
            heading.text = result ? "KABAR LAPANGAN" : decision ? "LAPORAN MASUK" : "POS PASAR PAGI";
            dialogue.text = Format(beat.dialogue);
            note.text = Recall(beat);
            if (choosing)
            {
                Caption(first, "A    " + Format(beat.a.action));
                Caption(second, "B    " + Format(beat.b.action));
                if (!film || !film.dispatch) radio.PlayOneShot(signal);
            }
            if (result)
            {
                var response = choices.EndsWith("A") ? beat.a : beat.b;
                dialogue.text = Format(response.outcome);
                note.text = Format(response.summary);
            }
            if (Breaks)
            {
                Breaks.Scenery(choices);
                dialogue.text += Breaks.Aside(beat, result);
            }
            market.Show(choices, beat, result, ending);
            if (reviewing)
            {
                title.text = "Ulang dari Bab 1?";
                dialogue.text = "Catatan giliran Season 1 yang sedang dimainkan akan diganti.";
                note.text = "";
            }
            var focus = choosing ? first : ending ? restart : next;
            if (film)
            {
                next.gameObject.SetActive(reviewing);
                restart.gameObject.SetActive(!menu && page > 0 && !ending);
                film.Play(beat, dialogue.text, note.text, choices, result, choosing,
                    ending, reviewing, focus, Continue);
                if (Breaks) Breaks.Offer(true);
            }
            else EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }
    }
}
