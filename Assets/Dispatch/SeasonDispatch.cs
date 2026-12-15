using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PosJaga
{
    public sealed class SeasonDispatch : MonoBehaviour
    {
        [Serializable] public class Report
        {
            public string key, incident;
            [TextArea] public string brief;
            public bool broadcast;
            public string leadA, targetA, leadB, targetB;
            public string helperA, helperB;
            [TextArea] public string memoryA, memoryB, supportA, supportB;
        }
        [Serializable] public class Place
        {
            public string id, description;
            public Button pin;
            public RectTransform pulse;
            public Vector2 Point => ((RectTransform)pin.transform).anchoredPosition;
        }
        [Serializable] public class Person
        {
            public string label, skill;
            public Texture2D photo;
        }
        [Serializable] public class Card
        {
            public Button button;
            public RawImage photo;
            public Text title, detail, action;
        }

        public SeasonDesk desk;
        public OperatorRoom room;
        public TeamRoster team;
        public MarketInvestigation investigation;
        public Report[] reports;
        public Place[] places;
        public Person[] people;
        public GameObject incoming, board, journal, microphone;
        public Button receive, openMap, back, send, book, previous, next, closeBook;
        public Text source, headline, brief, memory, mode, title, location, hint, roster, command;
        public Text pageNumber, recordTitle, recordAction, recordResult;
        public Card[] cards;
        public Image[] trail;
        public RectTransform token, antenna;
        public RawImage traveler, partnerPhoto;
        public RectTransform partner;
        public RectTransform[] levels;
        public Color paper, gold, coral, mint;

        Report report;
        StoryBeat beat;
        Place incident, target;
        int selected, page;
        float elapsed, clock, preparation, partnerPreparation;
        Action complete;

        void Awake()
        {
            receive.onClick.AddListener(ReadReport);
            openMap.onClick.AddListener(() => { if (room) room.Return(); else ShowMap(true); });
            back.onClick.AddListener(() => { if (room) room.Return(); else ShowMap(false); });
            foreach (var place in places)
                place.pin.onClick.AddListener(() => Inspect(place));
            cards[0].button.onClick.AddListener(() => Select(0));
            cards[1].button.onClick.AddListener(() => Select(1));
            send.onClick.AddListener(() => {
                if (selected >= 0 && complete == null && !desk.film.Paused)
                    desk.Choose(selected == 0 ? 'A' : 'B');
            });
            book.onClick.AddListener(() => ReadPage(desk.Choices.Length - 1));
            previous.onClick.AddListener(() => ReadPage(page - 1));
            next.onClick.AddListener(() => ReadPage(page + 1));
            closeBook.onClick.AddListener(() => { if (room && room.ReadingJournal) room.Return(); else ShowMap(true); });
        }

        void Focus(Button button) => EventSystem.current.SetSelectedGameObject(button.gameObject);
        string Format(string value) => SeasonDesk.FormatFor(value, desk.Choices);
        Place Find(string id) => places.First(p => p.id == id);
        string Lead(int index) => Format(index == 0 ? report.leadA : report.leadB);
        Person Profile(int index) => people.First(p => p.label == (report.broadcast ? "Pos" : Lead(index)));

        public void Close()
        {
            complete = null;
            gameObject.SetActive(false);
        }

        public void Ring()
        {
            beat = desk.Pages[desk.Page];
            report = reports.First(r => r.key == beat.key);
            incident = Find(report.incident);
            selected = -1;
            clock = 0;
            gameObject.SetActive(true);
            journal.SetActive(false);
            board.SetActive(false);
            incoming.SetActive(true);
            source.text = beat.source;
            headline.text = beat.title;
            brief.text = "Pos jaga, masuk. Ada kabar dari lapangan.";
            memory.text = "";
            receive.gameObject.SetActive(true);
            openMap.gameObject.SetActive(false);
            if (investigation) investigation.Prepare(beat.key);
            if (team) team.Refresh();
            desk.radio.PlayOneShot(desk.signal);
            if (room)
            {
                incoming.SetActive(false);
                room.Begin(report.broadcast);
            }
            else Focus(receive);
        }

        internal void ReadReport()
        {
            brief.text = report.brief;
            memory.text = desk.note.text;
            receive.gameObject.SetActive(false);
            openMap.gameObject.SetActive(true);
            title.text = beat.title;
            mode.text = report.broadcast ? "PILIH PESAN" : "PILIH TINDAKAN";
            var market = desk.market;
            roster.text = $"Rani · {market.rani.status.text}    /    Damar · {market.damar.status.text}    /    Pak Seno · {market.seno.status.text}";
            foreach (var place in places)
            {
                place.pin.interactable = true;
                place.pulse.gameObject.SetActive(place == incident);
                place.pin.image.color = place == incident ? coral : paper;
            }
            Inspect(incident);
            for (int i = 0; i < 2; i++)
            {
                var card = cards[i];
                var profile = Profile(i);
                card.button.interactable = true;
                card.button.image.color = paper;
                card.photo.texture = profile.photo;
                card.title.text = Lead(i);
                card.detail.text = report.broadcast ? "Siaran dari pos" : profile.skill;
                if (team && !report.broadcast) card.detail.text += "   /   " + team.Status(Lead(i)).Condition;
                card.action.text = Format((i == 0 ? beat.a : beat.b).action);
            }
            book.interactable = back.interactable = true;
            send.interactable = false;
            token.gameObject.SetActive(false);
            partner.gameObject.SetActive(false);
            microphone.SetActive(report.broadcast);
            command.text = report.broadcast ? "Pilih pesan dulu" : "Pilih kartu dulu";
            foreach (var dot in trail) dot.enabled = false;
            Focus(openMap);
        }

        internal void ShowMap(bool show)
        {
            journal.SetActive(false);
            incoming.SetActive(!show);
            board.SetActive(show);
            if (show && selected < 0) Inspect(incident);
            Focus(!show ? openMap : selected < 0 ? cards[0].button : send);
        }

        void Inspect(Place place)
        {
            location.text = place.pin.GetComponentInChildren<Text>(true).text;
            string finding = investigation ? investigation.Finding(beat.key) : "";
            hint.text = place != incident ? place.description : finding.Length > 0 ? finding : report.brief;
        }

        void Select(int index)
        {
            selected = index;
            for (int i = 0; i < 2; i++) cards[i].button.image.color = i == index ? gold : paper;
            string id = index == 0 ? report.targetA : report.targetB;
            if (report.key == "B2-P2" && index == 1 && desk.Choices[1] == 'A') id = "Lorong";
            target = Find(id);
            Inspect(target);
            if (team && !report.broadcast)
            {
                var state = team.Status(Lead(index));
                location.text += "   /   " + Lead(index) + "   ·   " + state.Bond;
                hint.text = team.Preview(Lead(index));
            }
            send.interactable = true;
            command.text = report.broadcast ? "Siarkan pesan" :
                report.key == "B5-P3" ? "Jalan bersama " + Lead(index) :
                report.key == "B4-P2" ? "Bagi tugas" : "Tugaskan " + Lead(index);
            traveler.texture = Profile(index).photo;
            for (int i = 0; i < trail.Length; i++)
            {
                var dot = trail[i];
                dot.enabled = true;
                dot.rectTransform.anchoredPosition = Route(target, (i + 1f) / (trail.Length + 1));
                dot.color = coral;
            }
            Focus(send);
        }

        Vector2 Route(Place destination, float t)
        {
            var start = Find("Pos").Point + Vector2.down * 34;
            var end = destination.Point + Vector2.down * 34;
            var bend = new Vector2(end.x, start.y);
            float across = Mathf.Abs(start.x - bend.x);
            float distance = (across + Mathf.Abs(start.y - end.y)) * t;
            return distance < across ? Vector2.MoveTowards(start, bend, distance)
                : Vector2.MoveTowards(bend, end, distance - across);
        }

        // The save already contains this decision, even if the player exits in transit.
        public void Send(char id, Action done)
        {
            elapsed = 0;
            preparation = team && !report.broadcast ? team.Preparation(Lead(selected)) : 0;
            partnerPreparation = team && report.key == "B4-P2" ? team.Preparation(Lead(1 - selected)) : 0;
            complete = done;
            back.interactable = book.interactable = send.interactable = false;
            foreach (var card in cards) card.button.interactable = false;
            foreach (var place in places) place.pin.interactable = false;
            command.text = report.broadcast ? "Sedang mengudara" : "Dalam perjalanan";
            token.gameObject.SetActive(true);
            token.anchoredPosition = Route(target, 0);
            if (report.key == "B4-P2")
            {
                partner.gameObject.SetActive(true);
                partnerPhoto.texture = Profile(1 - selected).photo;
                partner.anchoredPosition = token.anchoredPosition;
            }
            location.text = report.broadcast ? "Pengumuman pasar" : "Kabar lapangan";
            hint.text = Format((id == 'A' ? beat.a : beat.b).summary);
            Focus(desk.film.pause);
        }

        void Update()
        {
            if (desk.film.Paused || journal.activeSelf || (!incoming.activeSelf && !board.activeSelf)) return;
            clock += Time.deltaTime;
            float wave = Mathf.Sin(clock * 5) * desk.film.motion;
            if (incoming.activeSelf)
            {
                antenna.localScale = Vector3.one * (1 + .07f * wave);
                return;
            }
            incident.pulse.localScale = Vector3.one * (1.05f + .05f * wave);
            if (report.broadcast)
                for (int i = 0; i < levels.Length; i++)
                    levels[i].localScale = new Vector3(1, 1 + .55f * Mathf.Sin(clock * 9 + i) * desk.film.motion, 1);
            if (complete == null) return;
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01((elapsed - preparation) / 1.55f);
            float other = Mathf.Clamp01((elapsed - partnerPreparation) / 1.22f);
            if (!report.broadcast)
            {
                if (elapsed < preparation)
                    command.text = team.Status(Lead(selected)).energy <= 1 ? "Istirahat sebentar" : "Persiapan tim";
                else command.text = "Dalam perjalanan";
            }
            float position = desk.film.motion > 0 || elapsed < preparation ? t : 1;
            token.anchoredPosition = Route(target, position);
            if (partner.gameObject.activeSelf)
                partner.anchoredPosition = Route(Find("Lapangan"), desk.film.motion > 0 || elapsed < partnerPreparation ? other : 1);
            for (int i = 0; i < trail.Length; i++)
                if (i < t * trail.Length) trail[i].color = mint;
            if (t >= 1 && (!partner.gameObject.activeSelf || other >= 1)) command.text = report.broadcast ? "Pesan terkirim" : "Sudah tiba";
            if (elapsed > 2.2f + Mathf.Max(preparation, partnerPreparation)) complete();
        }

        internal void ReadPage(int index)
        {
            board.SetActive(false);
            journal.SetActive(true);
            page = index;
            previous.interactable = index > 0;
            next.interactable = index + 1 < desk.Choices.Length;
            pageNumber.text = $"CATATAN   {index + 1} / {desk.Choices.Length}";
            if (index < 0)
            {
                recordTitle.text = "Giliran pertamamu";
                recordAction.text = "Setelah kamu bertindak, keputusan dan kabar dari lapangan akan muncul di sini.";
                recordResult.text = "";
            }
            else
            {
                var entry = desk.Pages.Where(b => b.key.Length > 0).ElementAt(index);
                var answer = desk.Choices[index] == 'A' ? entry.a : entry.b;
                recordTitle.text = entry.chapter + "   /   " + entry.title;
                recordAction.text = Format(answer.action);
                recordResult.text = Format(answer.summary);
                string finding = investigation ? investigation.Finding(entry.key) : "";
                if (finding.Length > 0) recordResult.text += "\n" + finding;
            }
            Focus(closeBook);
        }
    }
}
