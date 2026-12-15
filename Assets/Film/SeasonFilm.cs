using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PosJaga
{
    public sealed class SeasonFilm : MonoBehaviour
    {
        public Transform shoulder, operatorFace, marketWide;
        public FilmActor[] cast;
        public GameObject subtitles, options;
        public Text speaker, line, prompt, context, counter;
        public Button skip, pause;
        public GameObject receipt, drawing, tiltedFrame, invitation, secondChair;
        public AudioSource ambience, music;
        public Camera lens;
        public float fieldOfView = 38;
        public float readingSpeed = 1;
        ShotList shots;
        string[] paragraphs;
        int index;
        float remaining, duration;
        bool paused, waiting, deciding, ending;
        Transform current;
        CityShot city;
        public CityActivity activity;
        public SocialVoices voices;
        public MainCast mainCast;
        public SeasonMenu menu;
        public SeasonDispatch dispatch;
        public ShiftBreak breaks;
        public bool Paused => paused;
        [NonSerialized] public float motion = 1;
        FilmActor talking;
        Action advance;
        Button focus;

        void Awake()
        {
            pause.onClick.AddListener(() => { if (menu) menu.Pause(); else TogglePause(); });
            skip.onClick.AddListener(() => { if (!paused && !waiting) remaining = 0; });
        }

        public bool AtChoice => (waiting && deciding) || (breaks && breaks.Active);
        public bool Finished => waiting && ending;

        public void Suspend(bool value)
        {
            if (paused != value) TogglePause();
        }

        public void StopFilm()
        {
            if (breaks) breaks.Hide();
            if (dispatch) dispatch.Close();
            if (voices) voices.Stop();
            if (mainCast) mainCast.Stop();
            if (talking) talking.speaking = false;
            if (city) city.ShowActors(false);
            if (activity) activity.Freeze();
            current = null;
            city = null;
            waiting = deciding = ending = false;
            Suspend(false);
        }

        public void SkipToChoice()
        {
            if (voices) voices.Stop();
            if (deciding) WaitForChoice();
        }

        void TogglePause()
        {
            paused = !paused;
            if (voices) voices.Pause(paused);
            if (mainCast) mainCast.Pause(paused);
            if (paused && activity) activity.Freeze();
            pause.GetComponentInChildren<Text>().text = paused ? "Putar" : "Jeda";
            skip.interactable = !paused;
        }

        public void Play(StoryBeat beat, string text, string extra, string history,
            bool result, bool choosing, bool last, bool confirmReset, Button initial, Action done)
        {
            if (breaks) breaks.Hide();
            if (dispatch) dispatch.Close();
            shots = beat.GetComponent<ShotList>();
            int chapter = beat.transform.parent.GetSiblingIndex() + 1;
            if (voices) voices.Prepare(beat, chapter, history, !result && !confirmReset);
            if (activity) activity.SetScene(chapter, beat);
            receipt.SetActive(chapter >= 2);
            drawing.SetActive(chapter >= 4 || history.Length >= 9);
            tiltedFrame.transform.localRotation = Quaternion.Euler(0,0,chapter == 4 ? 13 : 0);
            invitation.SetActive(last);
            secondChair.SetActive(last);
            advance = done;
            focus = initial;
            deciding = choosing;
            ending = last;
            if (paused) TogglePause();
            waiting = false;
            options.SetActive(false);
            subtitles.SetActive(true);
            pause.gameObject.SetActive(true);
            skip.gameObject.SetActive(true);
            prompt.text = confirmReset ? "Ulang dari Bab 1?" : beat.title;
            counter.text = history.Length + " / 14";
            context.text = confirmReset ? text : extra.Length > 0 ? extra : beat.source;
            if (confirmReset)
            {
                WaitForChoice();
                return;
            }
            string full = text + (extra.Length == 0 || choosing ? "" : "\n\n" + extra);
            if (mainCast) full = mainCast.IncludeSpeech(beat, full, history, result, choosing, extra);
            paragraphs = full.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
            index = 0;
            Transform opener = shots.establishing;
            if (result) opener = history.EndsWith("A") ? shots.outcomeA : shots.outcomeB;
            if (city) city.ShowActors(false);
            city = opener ? opener.GetComponent<CityShot>() : null;
            if (city) city.ShowActors(true);
            Cut(opener, beat.source, beat.title, shots.openingSeconds);
            music.volume = .105f * (menu ? menu.Music : 1);
            ambience.volume = .14f * (menu ? menu.Effects : 1);
        }

        void Cut(Transform angle, string name, string words, float seconds)
        {
            if (mainCast) mainCast.Stop();
            if (talking) talking.speaking = false;
            talking = null;
            current = angle ? angle : marketWide;
            remaining = duration = seconds;
            if (menu && words.Length > 0 && seconds > 0) menu.Record(name, words);
            speaker.text = name;
            line.text = words;
        }

        void NextLine()
        {
            if (voices && voices.Next(out var view, out var person, out var wordsSpoken, out var seconds))
            {
                Cut(view, person, wordsSpoken, seconds);
                return;
            }
            if (index >= paragraphs.Length)
            {
                if (deciding) WaitForChoice();
                else if (ending)
                {
                    waiting = true;
                    pause.gameObject.SetActive(false);
                    skip.gameObject.SetActive(false);
                    Cut(shoulder, "SEASON 1   /   TAMAT", paragraphs[paragraphs.Length-1], 0);
                    focus.gameObject.SetActive(true);
                    EventSystem.current.SetSelectedGameObject(focus.gameObject);
                }
                else advance();
                return;
            }
            string paragraph = paragraphs[index++];
            int split = paragraph.IndexOf("    ", StringComparison.Ordinal);
            string name = split > 0 ? paragraph.Substring(0, split) : "";
            string words = split > 0 ? paragraph.Substring(split + 4) : paragraph;
            if (name == "" && words.StartsWith("“")) name = speaker.text.Split('/')[0].Trim();
            var cue = mainCast ? mainCast.Find(words) : null;
            if (cue != null) name = cue.actor;
            FilmActor actor = city ? Array.Find(city.actors, a => a && a.name == name) : null;
            if (!actor) actor = Array.Find(cast, a => a.name == name);
            Transform shot = actor ? actor.closeUp : index % 2 == 1 ? current : operatorFace;
            if (!actor && city)
                shot = city.detail && current != city.detail ? city.detail : city.transform;
            Cut(shot, name.Length == 0 ? "KOTA SELA" : name, words,
                Mathf.Max(2.6f, 1 + words.Length / shots.charactersPerSecond));
            if (cue != null && cue.clip)
            {
                mainCast.Play(cue);
                remaining = duration = Mathf.Max(duration, cue.clip.length + .25f);
            }
            talking = actor;
            if (actor) actor.speaking = true;
        }

        void WaitForChoice()
        {
            waiting = true;
            Cut(shoulder, "", "", 0);
            music.volume = .045f * (menu ? menu.Music : 1);
            subtitles.SetActive(false);
            pause.gameObject.SetActive(menu != null);
            if (dispatch && deciding)
            {
                skip.gameObject.SetActive(false);
                dispatch.Ring();
                return;
            }
            options.SetActive(true);
            EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }

        void LateUpdate()
        {
            if (!current || paused) return;
            if (!waiting && !paused)
            {
                remaining -= Time.deltaTime * ((mainCast && mainCast.Current != null || voices && voices.Speaking) ? Mathf.Min(1, readingSpeed) : readingSpeed);
                if (remaining <= 0)
                {
                    NextLine();
                    if (!current) return;
                }
            }
            if (mainCast) mainCast.Sample();
            if (activity) activity.ambientWindow = (!mainCast || mainCast.Current == null) && city && current == city.transform && city.streetView ? remaining : 0;
            if (voices && !paused) voices.Pose();
            if (activity)
                activity.Animate(city && !waiting && !paused ? Time.deltaTime : 0,
                    city && current == city.transform && city.streetView);
            float progress = duration > 0 ? Mathf.Clamp01(1 - remaining / duration) : 0;
            Vector3 move = current.forward * (.105f * progress);
            if (city && current == city.transform)
                move += current.right * (city.lateralTravel * Mathf.SmoothStep(0, 1, progress));
            if (waiting) move += current.right * (.013f * Mathf.Sin(Time.time));
            lens.transform.SetPositionAndRotation(current.position + move * motion, current.rotation);
            lens.fieldOfView = Mathf.Max(fieldOfView, Camera.HorizontalToVerticalFieldOfView(60, lens.aspect));
        }
    }
}
