using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PosJaga
{
    public sealed class SeasonMenu : MonoBehaviour
    {
        public GameObject home, sheet;
        public CanvasGroup hud;
        public Transform panorama;
        public CityShot market;
        public Button[] main, rows, minus, plus;
        public Button back, previous, next;
        public Text status, title, hint, body, number;
        public Camera albumCamera;
        public RawImage photo;
        RenderTexture snapshot;
        public AudioSource clicks;
        public AudioClip tap;
        SeasonDesk desk;
        SeasonFilm film;
        int slot;
        bool playing;
        GameObject focus;
        Action goBack;
        readonly List<string> lines = new List<string>();
        const string Last = "PosJaga.LastSlot";
        const string Pref = "PosJaga.Options.";
        static readonly string[] labels = { "Musik", "Suara karakter", "Efek & suasana", "Laju teks", "Ukuran dialog", "Gerak kamera", "Konfirmasi pilihan" };
        readonly int[] values = { 8, 10, 8, 1, 1, 2, 1 };
        readonly int[] limits = { 10, 10, 10, 2, 2, 2, 2 };
        public float Music => values[0] * .125f;
        public float Effects => values[2] * .125f;
        float voice => values[1] * .1f;
        bool HasSave => desk.Read(slot, out _, out _);

        public void Initialize(SeasonDesk owner)
        {
            desk = owner;
            film = owner.film;
            slot = Mathf.Clamp(PlayerPrefs.GetInt(Last, 0), 0, 2);
            for (int i = 0; i < values.Length; i++)
                values[i] = Mathf.Clamp(PlayerPrefs.GetInt(Pref + i, values[i]), 0, limits[i]);
            Bind(main[0], () => StartSlot(!HasSave));
            Bind(main[1], Slots);
            Bind(main[2], Chapters);
            Bind(main[3], () => Album(0));
            Bind(main[4], Settings);
            Bind(main[5], Credits);
            Bind(main[6], () => Ask("Keluar dari kota?", "Progres tersimpan otomatis saat cerita berjalan.", Quit, Home));
            Bind(back, () => goBack?.Invoke());
            Home();
        }

        void Bind(Button button, Action action)
        {
            button.onClick.RemoveAllListeners();
            button.interactable = action != null;
            var label = button.GetComponentInChildren<Text>(true);
            if (label && button != main[0]) label.color = action == null ? new Color(.33f,.43f,.4f) :
                main.Contains(button) || button == previous || button == next ? new Color(1,.95f,.84f) : new Color(.063f,.24f,.24f);
            if (action != null) button.onClick.AddListener(() =>
            {
                clicks.PlayOneShot(tap);
                action();
            });
        }

        void Update()
        {
            if (!desk || Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            if (sheet.activeSelf) goBack?.Invoke();
            else if (playing) Pause();
        }

        void LateUpdate()
        {
            if (!desk || playing) return;
            float t = Time.unscaledTime;
            film.lens.transform.SetPositionAndRotation(panorama.position +
                panorama.right * (.42f * film.motion * Mathf.Sin(t * .22f)), panorama.rotation);
            film.lens.fieldOfView = Mathf.Max(39, Camera.HorizontalToVerticalFieldOfView(64, film.lens.aspect));
            foreach (var r in film.activity.routes)
                if (r.gerak == CityActivity.Gerak.Berkendara && (r.bab & CityActivity.Bab.Pagi) != 0)
                    r.Drive(t, true);
        }

        void SetHud(bool on)
        {
            hud.interactable = hud.blocksRaycasts = on;
            hud.alpha = on ? 1 : 0;
        }

        void Home()
        {
            playing = false;
            SetHud(false);
            sheet.SetActive(false);
            home.SetActive(true);
            market.ShowActors(true);
            foreach (var r in film.activity.routes)
                if (r.gerak == CityActivity.Gerak.Berkendara) r.model.gameObject.SetActive(false);
            bool valid = desk.Read(slot, out int p, out string choices);
            main[0].GetComponentInChildren<Text>().text = valid ? "Lanjutkan" : "Mulai cerita";
            main[2].interactable = valid;
            main[3].interactable = choices.Length > 0;
            for (int i = 2; i <= 3; i++)
                main[i].GetComponentInChildren<Text>().color = main[i].interactable ?
                    new Color(1,.95f,.84f) : new Color(.53f,.68f,.63f);
            status.text = valid ? $"SLOT {slot+1}    /    BAB {Chapter(p)+1}     •     {choices.Length} / 14 PILIHAN" :
                "KOTA SELA     /     PASAR PAGI";
            Apply();
            Select(main[0]);
        }

        int Chapter(int p) => desk.Pages[p].transform.parent.GetSiblingIndex();
        static void Select(Button b) => EventSystem.current.SetSelectedGameObject(b.gameObject);

        void StartSlot(bool fresh, int replay = -1)
        {
            if (replay < 0) PlayerPrefs.SetInt(Last, slot);
            market.ShowActors(false);
            foreach (var r in film.activity.routes)
                if (r.gerak == CityActivity.Gerak.Berkendara) r.model.gameObject.SetActive(false);
            home.SetActive(false);
            sheet.SetActive(false);
            SetHud(true);
            playing = true;
            lines.Clear();
            desk.Begin(slot, fresh, replay);
            Apply();
            if (!film.breaks || !film.breaks.Active) Select(film.skip);
        }

        public void ReturnHome()
        {
            desk.Save();
            film.StopFilm();
            desk.radio.Stop();
            Home();
        }

        void Panel(string heading, string sub, Action close)
        {
            home.SetActive(false);
            sheet.SetActive(true);
            title.text = heading;
            hint.text = sub;
            body.text = number.text = "";
            body.rectTransform.sizeDelta = new Vector2(782, 336);
            body.rectTransform.anchoredPosition = new Vector2(0,-20);
            photo.transform.parent.gameObject.SetActive(false);
            goBack = close;
            previous.gameObject.SetActive(false);
            next.gameObject.SetActive(false);
            foreach (var b in rows) b.gameObject.SetActive(false);
            Select(back);
        }

        void Row(int i, string text, Action action, bool adjust = false)
        {
            var b = rows[i];
            b.gameObject.SetActive(true);
            b.GetComponentInChildren<Text>().text = text;
            Bind(b, action);
            minus[i].gameObject.SetActive(adjust);
            plus[i].gameObject.SetActive(adjust);
            if (action != null && EventSystem.current.currentSelectedGameObject == back.gameObject) Select(b);
        }

        void Ask(string heading, string message, Action yes, Action no)
        {
            Panel(heading, "KONFIRMASI", no);
            body.text = message;
            Row(5, "Ya, lanjutkan", yes);
            Row(6, "Batal", no);
            Select(rows[6]);
        }

        void Slots()
        {
            Panel("Berkas cerita", "Pilih slot untuk membuka cerita atau memulai dari awal.", Home);
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                bool valid = desk.Read(i, out int p, out string log);
                string description = valid ? $"Bab {Chapter(p)+1}   /   {desk.Pages[p].title}     ·     {log.Length} pilihan" : "Kosong   /   Cerita baru";
                Row(i, $"0{i+1}     {description}", () =>
                {
                    if (!valid) { slot = index; StartSlot(true); return; }
                    Panel("Slot " + (index+1), description, Slots);
                    Row(0, "Lanjutkan cerita", () => { slot = index; StartSlot(false); });
                    Row(1, "Jadikan slot aktif", () =>
                    {
                        slot = index;
                        PlayerPrefs.SetInt(Last, slot);
                        PlayerPrefs.Save();
                        Home();
                    });
                    Row(2, "Mulai cerita baru", () => Ask("Ganti cerita?", $"Cerita dan hubungan warga di slot {index+1} akan dihapus. Slot lainnya tetap tersimpan.",
                        () => { slot = index; StartSlot(true); }, Slots));
                });
            }
        }

        void Chapters()
        {
            desk.Read(slot, out int p, out _);
            Panel("Pilih bab", $"Slot {slot+1}    /    Putar ulang satu bab tanpa mengubah simpanan.", Home);
            foreach (var b in desk.Pages.GroupBy(b => b.transform.parent))
            {
                int i = b.Key.GetSiblingIndex();
                bool open = i <= Chapter(p);
                Row(i, open ? b.First().chapter : $"Bab {i+1}     /     Terkunci", open ? () => StartSlot(false, i) : null);
            }
        }

        void Pager(int page, int count, Action<int> display)
        {
            previous.gameObject.SetActive(true);
            next.gameObject.SetActive(true);
            number.text = (page+1) + "  /  " + count;
            Bind(previous, page > 0 ? () => display(page-1) : null);
            Bind(next, page+1 < count ? () => display(page+1) : null);
            if (count > 1) Select(next.interactable ? next : previous);
        }

        void Album(int page)
        {
            desk.Read(slot, out _, out string log);
            var b = desk.Pages.Where(x => x.key.Length > 0).ElementAt(page);
            var response = log[page] == 'A' ? b.a : b.b;
            Panel("Album kenangan", b.chapter + "    /    " + b.title, Home);
            var shots = b.GetComponent<ShotList>();
            ShowPhoto(log[page] == 'A' ? shots.outcomeA : shots.outcomeB);
            body.text = "PILIHAN  " + log[page] + "\n" + SeasonDesk.FormatFor(response.action, log) +
                "\n\nHASIL\n" + SeasonDesk.FormatFor(response.summary, log);
            Pager(page, log.Length, Album);
        }

        void ShowPhoto(Transform angle)
        {
            if (!angle) return;
            if (!snapshot) snapshot = new RenderTexture(816, 540, 24);
            var location = angle.GetComponent<CityShot>();
            market.ShowActors(false);
            if (location) location.ShowActors(true);
            albumCamera.CopyFrom(film.lens);
            albumCamera.enabled = false;
            albumCamera.targetTexture = snapshot;
            albumCamera.aspect = 816f / 540;
            albumCamera.fieldOfView = 42;
            albumCamera.transform.SetPositionAndRotation(angle.position, angle.rotation);
            foreach (var r in film.activity.routes)
                if (r.gerak == CityActivity.Gerak.Berkendara) r.model.gameObject.SetActive(false);
            albumCamera.Render();
            if (location) location.ShowActors(false);
            market.ShowActors(true);
            photo.texture = snapshot;
            photo.transform.parent.gameObject.SetActive(true);
            body.rectTransform.sizeDelta = new Vector2(334, 380);
            body.rectTransform.anchoredPosition = new Vector2(228, -42);
        }

        void OnDestroy()
        {
            if (!snapshot) return;
            if (albumCamera) albumCamera.targetTexture = null;
            snapshot.Release();
            Destroy(snapshot);
        }

        public void Record(string speaker, string words)
        {
            if (playing && words != desk.Pages[desk.Page].title) lines.Add(speaker + "\n" + words);
        }

        void History(int page)
        {
            Panel("Riwayat dialog", "Percakapan sejak sesi ini dimulai, dari yang terbaru.", Pause);
            if (lines.Count == 0) { body.text = "Belum ada percakapan dalam sesi ini."; return; }
            body.text = string.Join("\n\n", lines.AsEnumerable().Reverse().Skip(page * 3).Take(3));
            Pager(page, (lines.Count + 2) / 3, History);
        }

        void Hold()
        {
            if (!sheet.activeSelf) focus = EventSystem.current.currentSelectedGameObject;
            film.Suspend(true);
            desk.radio.Pause();
            SetHud(false);
        }

        public void Pause()
        {
            Hold();
            Panel("Jeda", (desk.Replaying ? "Putar ulang" : $"Slot {slot+1}") + "    /    " + desk.Pages[desk.Page].chapter, Resume);
            Row(0, "Kembali bermain", Resume);
            Row(1, "Riwayat dialog", () => History(0));
            Row(2, "Pengaturan", Settings);
            Row(3, "Lewati ke pilihan berikutnya", !film.AtChoice && !film.Finished && desk.Page < desk.Pages.Length-1 ?
                () => { Resume(); desk.SkipToChoice(); } : null);
            Row(4, "Menu utama", ReturnHome);
        }

        void Resume()
        {
            sheet.SetActive(false);
            SetHud(true);
            film.Suspend(false);
            desk.radio.UnPause();
            EventSystem.current.SetSelectedGameObject(focus && focus.activeInHierarchy ? focus :
                film.AtChoice ? desk.first.gameObject : film.Finished ? desk.restart.gameObject : film.skip.gameObject);
        }

        public bool Confirm(char id)
        {
            if (values[6] == 0 || (values[6] == 1 && Chapter(desk.Page) != 3)) return false;
            Hold();
            Ask("Pilih tindakan " + id + "?", (id == 'A' ? desk.first : desk.second).GetComponentInChildren<Text>(true).text,
                () => { Resume(); desk.Commit(id); }, Resume);
            return true;
        }

        void Settings()
        {
            Panel("Pengaturan", "Perubahan langsung disimpan untuk semua slot.", playing ? Pause : Home);
            for (int i = 0; i < labels.Length; i++)
            {
                int index = i;
                Row(i, "", () => Change(index, 1), true);
                Bind(minus[i], () => Change(index, -1));
                Bind(plus[i], () => Change(index, 1));
                Label(i);
            }
        }

        void Label(int i)
        {
            int v = values[i];
            string value = i < 3 ? (10*v) + "%" :
                i == 3 ? new[]{"Pelan","Normal","Cepat"}[v] :
                i == 4 ? new[]{"Kecil","Normal","Besar"}[v] :
                i == 5 ? new[]{"Mati","Lembut","Penuh"}[v] :
                new[]{"Mati","Bab 4","Semua"}[v];
            rows[i].GetComponentInChildren<Text>().text = labels[i] + "     /     " + value;
        }

        void Change(int i, int step)
        {
            values[i] = (values[i] + step + limits[i] + 1) % (limits[i]+1);
            Label(i);
            PlayerPrefs.SetInt(Pref + i, values[i]);
            PlayerPrefs.Save();
            Apply();
        }

        void Apply()
        {
            film.music.volume = (playing && film.AtChoice ? .045f : .105f) * Music;
            film.ambience.volume = .14f * Effects;
            desk.radio.volume = clicks.volume = Mathf.Clamp01(Effects * .8f);
            film.mainCast.source.volume = .87f * voice;
            var social = film.voices;
            social.gain = voice;
            social.voice.volume = (social.Speaking ? .85f : social.backgroundVolume) * voice;
            film.readingSpeed = new[]{.75f,1,1.35f}[values[3]];
            film.motion = values[5] * .5f;
            film.line.resizeTextMaxSize = new[]{23,29,35}[values[4]];
        }

        void Credits()
        {
            Panel("Kredit", "POS JAGA KOTA    /    SEASON 1", Home);
            body.text = "Cerita dan pengembangan\nProyek Pos Jaga Kota\n\nMesin permainan    /    Unity\nSuara prototipe    /    Piper, Praat\nData suara    /    S. Sakti dkk. · CC BY-NC-SA 4.0\n\nHuruf    /    Lilita One dan Lato · SIL OFL";
        }

        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
