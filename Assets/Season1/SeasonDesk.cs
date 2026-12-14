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
        public Transform story;
        public SeasonMarket market;
        public Text chapter, heading, title, dialogue, note, source, progress;
        public Button first, second, next, restart;
        public AudioSource radio;
        public AudioClip signal;
        public Camera deskCamera;
        const string Key = "PosJaga.S1.v1";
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
            Restore();
            if (film && film.voices) film.voices.Load(!PlayerPrefs.HasKey(Key));
            started = true;
            Display();
        }

        void Fit()
        {
            deskCamera.orthographicSize = originalSize * Mathf.Max(1, (1440f / 840) / deskCamera.aspect);
        }

        void Update()
        {
            if (started && !film) Fit();
        }

        void Restore()
        {
            string[] parts = PlayerPrefs.GetString(Key).Split('|');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int saved) || saved < 0 || saved >= pages.Length)
                return;
            int before = pages.Take(saved).Count(x => x.key.Length > 0);
            int length = parts[1].Length;
            if (parts[1].Trim('A','B').Length > 0 || length < before ||
                length > before + (pages[saved].key.Length > 0 ? 1 : 0)) return;
            page = saved;
            choices = parts[1];
            result = length > before;
        }

        void Save()
        {
            if (film && film.voices) film.voices.Save();
            PlayerPrefs.SetString(Key, page + "|" + choices);
            PlayerPrefs.Save();
        }

        void Restart()
        {
            if (Time.unscaledTime < readyAt) return;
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

        void Choose(char id)
        {
            if (Time.unscaledTime < readyAt || reviewing || result || pages[page].key.Length == 0) return;
            choices += id;
            result = true;
            Save();
            Display();
        }

        void Continue()
        {
            if (Time.unscaledTime < readyAt) return;
            if (reviewing)
                reviewing = false;
            else if (page < pages.Length - 1 && (result || pages[page].key.Length == 0))
            {
                page++;
                result = false;
                Save();
            }
            Display();
        }

        string Format(string value)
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
            Caption(restart, ending ? "Mainkan lagi" : reviewing ? "Ya, mulai ulang" : "Mulai ulang");
            Caption(next, reviewing ? "Kembali ke giliran" : result ? "Teruskan" : "Lanjut");
            chapter.text = beat.chapter;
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
                radio.PlayOneShot(signal);
            }
            if (result)
            {
                var response = choices.EndsWith("A") ? beat.a : beat.b;
                dialogue.text = Format(response.outcome);
                note.text = Format(response.summary);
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
                restart.gameObject.SetActive(page > 0 && !ending);
                film.Play(beat, dialogue.text, note.text, choices, result, choosing,
                    ending, reviewing, focus, Continue);
            }
            else EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }
    }
}
