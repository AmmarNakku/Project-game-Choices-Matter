using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PosJaga
{
    [DefaultExecutionOrder(80)]
    public sealed class OperatorRoom : MonoBehaviour
    {
        public enum Tool { Radio, Monitor, Mic, Journal, Phone, Photos, Calendar, Coffee }
        [Serializable] public class Station
        {
            public Tool tool;
            public Transform point, view;
            public Button button;
            public Text label;
        }

        public SeasonDispatch dispatch;
        public Transform overview, lamp, head;
        public Transform[] steam;
        public Station[] stations;
        public GameObject controls, detail;
        public Text instruction, heading, message;
        public Button close;
        public float seconds = .52f;

        SeasonDesk Desk => dispatch.desk;
        SeasonFilm Film => Desk.film;
        StoryBeat Beat => Desk.Pages[Desk.Page];
        Station current;
        bool received, broadcast;
        float progress, clock;
        Vector3 from;
        Quaternion rotation, headRest;
        Action arrived;
        public bool ReadingJournal => current != null && current.tool == Tool.Journal;

        void Awake()
        {
            foreach (var station in stations)
                station.button.onClick.AddListener(() => Visit(station));
            close.onClick.AddListener(Return);
        }

        public void Begin(bool announcement)
        {
            broadcast = announcement;
            received = false;
            clock = 0;
            headRest = head.localRotation;
            gameObject.SetActive(true);
            from = Film.shoulder.position;
            rotation = Film.shoulder.rotation;
            Home();
        }

        void OnDisable()
        {
            arrived = null;
            if (lamp) lamp.gameObject.SetActive(false);
            foreach (var puff in steam) if (puff) puff.gameObject.SetActive(false);
            if (head) head.localRotation = headRest;
        }

        void Home()
        {
            current = null;
            detail.SetActive(false);
            controls.SetActive(false);
            progress = 0;
            Tool next = !received ? Tool.Radio : broadcast ? Tool.Mic : Tool.Monitor;
            instruction.text = !received ? "Panggilan masuk   /   Klik radio untuk menjawab" :
                broadcast ? "Pilih mikrofon untuk menyiarkan pesan" : "Buka monitor untuk menugaskan tim";
            foreach (var station in stations)
            {
                bool active = station.tool == next;
                station.button.targetGraphic.color = active ? dispatch.gold : new Color(.055f,.22f,.23f);
                station.label.color = active ? new Color(.055f,.22f,.23f) : dispatch.paper;
            }
            arrived = () => {
                controls.SetActive(true);
                Focus(stations.First(s => s.tool == next).button);
            };
        }

        static void Focus(Button button) => EventSystem.current.SetSelectedGameObject(button.gameObject);

        public void Return()
        {
            Film.mainCast.Stop();
            dispatch.incoming.SetActive(false);
            dispatch.board.SetActive(false);
            dispatch.journal.SetActive(false);
            from = Film.lens.transform.position;
            rotation = Film.lens.transform.rotation;
            Home();
        }

        void Visit(Station station)
        {
            if (!controls.activeSelf || Film.Paused) return;
            controls.SetActive(false);
            from = overview.position;
            rotation = overview.rotation;
            current = station;
            progress = 0;
            arrived = Open;
        }

        void Open()
        {
            switch (current.tool)
            {
                case Tool.Radio:
                    received = true;
                    dispatch.incoming.SetActive(true);
                    dispatch.ReadReport();
                    PlayCall();
                    break;
                case Tool.Mic:
                case Tool.Monitor:
                    if (!received) Note("Panggilan masuk", "Jawab radio dulu untuk mendengar laporan dari lapangan.");
                    else if (current.tool == Tool.Mic && !broadcast)
                        Note("Mikrofon siaga", "Laporan ini perlu bantuan langsung. Buka monitor untuk memilih petugas.");
                    else if (dispatch.investigation) dispatch.investigation.OpenMonitor();
                    else dispatch.ShowMap(true);
                    break;
                case Tool.Journal:
                    dispatch.ReadPage(Desk.Choices.Length - 1);
                    break;
                case Tool.Phone:
                    var call = PlayCall();
                    Note(call == null ? Beat.source : "Pesan suara   /   " + call.actor,
                        call == null ? Desk.dialogue.text : "“" + call.text + "”");
                    break;
                case Tool.Calendar:
                    int chapter = Beat.transform.parent.GetSiblingIndex();
                    int count = Desk.Pages.Take(Desk.Page).Count(b => b.transform.parent == Beat.transform.parent && b.key.Length > 0);
                    Note("Kalender   /   Bab " + (chapter + 1) + " dari 5", Beat.chapter + "\n\nLaporan ke-" + (count + 1) + "   ·   " + Beat.title +
                        "\n\n" + Desk.Choices.Length + " dari " + dispatch.reports.Length + " keputusan sudah dicatat.");
                    break;
                case Tool.Photos:
                    if (dispatch.team) { dispatch.team.Open(); break; }
                    string list = "";
                    for (int i = 0; i < Desk.Choices.Length; i++)
                    {
                        var r = dispatch.reports[i];
                        if (r.broadcast) continue;
                        string person = SeasonDesk.FormatFor(Desk.Choices[i] == 'A' ? r.leadA : r.leadB, Desk.Choices);
                        list = person + "   /   " + dispatch.places.First(p => p.id == r.incident).pin.GetComponentInChildren<Text>().text + "\n" + list;
                    }
                    Note("Teman satu giliran", list.Length == 0 ? "Rani, Damar, dan Pak Seno siap menerima laporan pertama." :
                        "Rekan di laporan terakhir\n" + string.Join("\n", list.Split('\n').Take(3)) + "\n" + Desk.note.text);
                    break;
                case Tool.Coffee:
                    Note("Istirahat sebentar", "Kopi masih hangat. Tarik napas pelan.\n\nLaporan tetap menunggumu di meja.");
                    break;
            }
        }

        MainCast.Line PlayCall()
        {
            var call = Film.mainCast.Find(Desk.dialogue.text);
            if (call != null) Film.mainCast.Play(call);
            return call;
        }

        void Note(string title, string text)
        {
            detail.SetActive(true);
            heading.text = title;
            message.text = text;
            Focus(close);
        }

        void LateUpdate()
        {
            if (Film.Paused) return;
            clock += Time.deltaTime;
            progress = Film.motion <= 0 ? 1 : Mathf.Min(1, progress + Time.deltaTime / Mathf.Max(.01f, seconds));
            float blend = Mathf.SmoothStep(0, 1, progress);
            var view = current == null ? overview : current.view;
            var cam = Film.lens;
            cam.transform.SetPositionAndRotation(Vector3.Lerp(from, view.position, blend),
                Quaternion.Slerp(rotation, view.rotation, blend));
            head.localRotation = headRest * Quaternion.Euler(0, !received || current?.tool == Tool.Radio ? 28 : 0, 0);
            lamp.gameObject.SetActive(!received && (Film.motion <= 0 || Mathf.Repeat(clock, .85f) < .56f));
            for (int i = 0; i < steam.Length; i++)
            {
                var puff = steam[i];
                puff.gameObject.SetActive(current?.tool == Tool.Coffee);
                float t = Mathf.Repeat(clock * .49f * Film.motion + i / (float)steam.Length, 1);
                puff.localPosition = new Vector3(.035f * Mathf.Sin(t * 7), .18f + .31f * t, 0);
                puff.localScale = Vector3.one * (.035f * Mathf.Sin(t * Mathf.PI));
            }
            if (progress >= 1 && arrived != null)
            {
                var callback = arrived;
                arrived = null;
                callback();
            }
            if (controls.activeSelf) PositionLabels(cam);
        }

        void PositionLabels(Camera cam)
        {
            foreach (var station in stations)
            {
                var screen = cam.WorldToViewportPoint(station.point.position);
                var canvas = (RectTransform)station.label.canvas.transform;
                station.button.transform.position = canvas.TransformPoint(new Vector3(
                    (screen.x - .5f) * canvas.rect.width, (screen.y - .5f) * canvas.rect.height, 0));
            }
        }
    }
}
