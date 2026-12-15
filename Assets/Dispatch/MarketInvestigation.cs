using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PosJaga
{
    public sealed class MarketInvestigation : MonoBehaviour
    {
        [Serializable] public class Case
        {
            public string key, title;
            [TextArea] public string instructions, finding;
            public GameObject board;
            public Button[] buttons;
        }

        [Serializable] class Progress
        {
            public bool solved, skipped;
            public int camera, matched, channel = 2, gain = 6, located;
            public int[] turns = { 1, 1, 3, 2, 1 };
        }
        [Serializable] class Notebook
        {
            public Progress[] pages;
        }

        public SeasonDispatch dispatch;
        public Case[] cases;
        public GameObject panel;
        public Text chapter, title, task, clue, status, mainLabel;
        public Button help, leave;
        [Header("Rekaman pasar")]
        public Texture2D[] stills;
        public RawImage screen;
        public Text cameraName;
        public string[] feeds;
        [Header("Gudang")]
        public string[] labels;
        public int[] ticketForCrate;
        public Text[] crateCodes, ticketCodes;
        [Header("Uji radio")]
        public Text channel, gain, signal;
        public RectTransform[] wave;
        [Range(1,7)] public int clearChannel = 5, clearGain = 3;
        public AudioClip testVoice;
        [Header("Lapangan")]
        public Text caller, transcript;
        public RawImage face;
        public Texture2D[] portraits;
        [Header("Jalur kios")]
        public RectTransform[] tiles;

        Notebook book;
        string saveKey;
        int index = -1, crate = -1;
        float clock;
        bool listening;
        SeasonDesk Desk => dispatch.desk;
        Case Current => cases[index];
        Progress P => book.pages[index];
        public bool Active => panel.activeInHierarchy;

        void Awake()
        {
            foreach (var entry in cases)
                for (int i = 0; i < entry.buttons.Length; i++)
                {
                    int id = i;
                    entry.buttons[i].onClick.AddListener(() => Act(id));
                }
            help.onClick.AddListener(Help);
            leave.onClick.AddListener(Finish);
        }

        public void Load(int slot, bool fresh, int replay)
        {
            saveKey = "PosJaga.Investigation.v1." + slot;
            book = !fresh && PlayerPrefs.HasKey(saveKey)
                ? JsonUtility.FromJson<Notebook>(PlayerPrefs.GetString(saveKey)) : null;
            if (book?.pages == null || book.pages.Length != cases.Length)
                book = new Notebook { pages = cases.Select(_ => new Progress()).ToArray() };
            if (replay >= 0)
                for (int i = replay; i < cases.Length; i++) book.pages[i] = new Progress();
            Save();
        }

        void Save()
        {
            if (Desk.Replaying) return;
            PlayerPrefs.SetString(saveKey, JsonUtility.ToJson(book));
            PlayerPrefs.Save();
        }

        public void Prepare(string key)
        {
            panel.SetActive(false);
            crate = -1;
            index = Array.FindIndex(cases, c => c.key == key);
        }

        public string Finding(string key)
        {
            int i = Array.FindIndex(cases, c => c.key == key);
            return i >= 0 && book.pages[i].solved ? cases[i].finding : "";
        }

        public void OpenMonitor()
        {
            if (index < 0 || P.skipped || P.solved)
            {
                dispatch.ShowMap(true);
                return;
            }
            panel.SetActive(true);
            foreach (var entry in cases) entry.board.SetActive(entry == Current);
            chapter.text = "INVESTIGASI     /     BAB " + (index + 1);
            title.text = Current.title;
            task.text = Current.instructions;
            status.text = "Pilih bantuan kapan saja.";
            clock = 0;
            Draw();
            Focus(Current.buttons.First(b => b.interactable));
        }

        static void Focus(Button b) => EventSystem.current.SetSelectedGameObject(b.gameObject);

        void Finish()
        {
            if (!Active || Desk.film.Paused) return;
            if (!P.solved) P.skipped = true;
            Save();
            if (listening) Desk.film.mainCast.Stop();
            listening = false;
            panel.SetActive(false);
            dispatch.ShowMap(true);
        }

        void OnDisable()
        {
            listening = false;
        }

        void Act(int id)
        {
            if (!Active || P.solved || Desk.film.Paused) return;
            switch (index)
            {
                case 0:
                    if (id < 3)
                    {
                        P.camera = id;
                        status.text = "Klik objek yang membuat pengunjung salah arah.";
                    }
                    else if (id == 3 && P.camera == 1) P.solved = true;
                    else if (P.camera == 1) status.text = "Periksa tulisan pada tiang di dekat pintu masuk.";
                    else status.text = "Papan masuk ada di gerbang. Coba rekaman lain.";
                    break;
                case 1:
                    if (id < 3)
                    {
                        crate = id;
                        status.text = "Cari tanda terima bernomor " + labels[id] + ".";
                    }
                    else if (crate < 0) status.text = "Pilih salah satu peti dahulu.";
                    else if (ticketForCrate[crate] == id - 3)
                    {
                        P.matched |= 1 << crate;
                        crate = -1;
                        P.solved = P.matched == 7;
                        status.text = "Nomor cocok. Lanjut ke peti lain.";
                    }
                    else status.text = "Nomornya berbeda. Periksa dua digit terakhir.";
                    break;
                case 2:
                    int delta = id % 2 == 0 ? -1 : 1;
                    if (id < 2) P.channel = Mathf.Clamp(P.channel + delta, 1, 7);
                    else P.gain = Mathf.Clamp(P.gain + delta, 1, 7);
                    P.solved = P.channel == clearChannel && P.gain == clearGain;
                    status.text = P.channel != clearChannel ? "Geser kanal " + (P.channel < clearChannel ? "naik." : "turun.") :
                        "Kanal tepat. " + (P.gain > clearGain ? "Turunkan penguatan." : "Naikkan penguatan.");
                    if (P.solved && testVoice)
                    {
                        Desk.film.mainCast.source.clip = testVoice;
                        Desk.film.mainCast.source.Play();
                        listening = true;
                    }
                    break;
                case 3:
                    if (id == (P.located == 0 ? 2 : 1))
                    {
                        P.located++;
                        P.solved = P.located == 2;
                        status.text = "Nisa tercatat. Sekarang cari kabar Pak Jati.";
                    }
                    else status.text = P.located == 0 ? "Cari tempat Nisa bersama Bu Lilis." : "Tandai tujuan Pak Jati dalam laporan Rani.";
                    break;
                case 4:
                    P.turns[id] = (P.turns[id] + 1) % 4;
                    P.solved = Enumerable.Range(0, tiles.Length).All(Connected);
                    status.text = Connected(id) ? "Bagian ini sudah tersambung." : "Putar lagi sampai ujung jalan bertemu.";
                    break;
            }
            Draw();
            Save();
            if (P.solved) Focus(leave);
            else if (!Current.buttons[id].interactable)
                Focus(Current.buttons.First(b => b.interactable));
        }

        bool Connected(int i) => P.turns[i] % (i == 0 || i == 4 ? 2 : 4) == 0;

        void Help()
        {
            if (!Active || P.solved || Desk.film.Paused) return;
            switch (index)
            {
                case 0: Act(P.camera == 1 ? 3 : 1); break;
                case 1:
                    int item = Enumerable.Range(0, 3).First(i => (P.matched & (1 << i)) == 0);
                    Act(item);
                    Act(3 + ticketForCrate[item]);
                    break;
                case 2:
                    if (P.channel != clearChannel) Act(P.channel < clearChannel ? 1 : 0);
                    else Act(P.gain < clearGain ? 3 : 2);
                    break;
                case 3: Act(P.located == 0 ? 2 : 1); break;
                case 4:
                    int tile = Enumerable.Range(0, tiles.Length).First(i => !Connected(i));
                    P.turns[tile] = 3;
                    Act(tile);
                    break;
            }
        }

        void Draw()
        {
            var buttons = Current.buttons;
            foreach (var b in buttons) b.interactable = !P.solved;
            help.interactable = !P.solved;
            mainLabel.text = P.solved ? "Lanjut ke peta" : "Lewati ke peta";
            switch (index)
            {
                case 0:
                    screen.texture = stills[P.camera];
                    buttons[3].gameObject.SetActive(P.camera == 1);
                    buttons[3].image.color = P.solved ? new Color(.28f,.95f,.55f,.38f) : Color.clear;
                    cameraName.text = "CAM 0" + (P.camera + 1) + "    /    " + feeds[P.camera];
                    for (int i = 0; i < 3; i++)
                        buttons[i].image.color = i == P.camera ? dispatch.gold : dispatch.paper;
                    clue.text = new[] { "Peti dan pintu gulung. Ini area penerimaan barang.", "Pintu masuk ada di kiri papan. Ke mana panahnya menunjuk?", "Pot berjejer di depan kios Pak Jati." }[P.camera];
                    break;
                case 1:
                    for (int i = 0; i < 3; i++)
                    {
                        crateCodes[i].text = ticketCodes[ticketForCrate[i]].text = labels[i];
                        bool done = (P.matched & (1 << i)) != 0;
                        var ticket = buttons[3 + ticketForCrate[i]];
                        buttons[i].interactable = ticket.interactable = !done;
                        buttons[i].image.color = done ? dispatch.mint : crate == i ? dispatch.gold : dispatch.paper;
                        ticket.image.color = done ? dispatch.mint : dispatch.paper;
                    }
                    clue.text = Desk.Choices[3] == 'A' ? "Ari mengenali rutenya. Bandingkan nomor di bawah cap ayam." :
                        "Rani menemukan catatan penerimaan. Setiap peti punya satu nomor.";
                    break;
                case 2:
                    channel.text = P.channel.ToString();
                    gain.text = P.gain.ToString();
                    int distance = Mathf.Abs(clearChannel - P.channel) + Mathf.Abs(clearGain - P.gain);
                    signal.text = "Kejernihan   " + Mathf.Max(0, 100 - 10 * distance) + "%";
                    clue.text = P.channel != clearChannel ? "Ari mendengar “pasar … papan …”. Cari kanal dengan suara paling jelas." :
                        "Kanal sudah pas. Cari tingkat penguatan yang membuat kata terakhir terdengar.";
                    break;
                case 3:
                    int person = Mathf.Min(1, P.located);
                    caller.text = person == 0 ? "Nisa" : "Pak Jati";
                    face.texture = portraits[person];
                    transcript.text = person == 0 ? "“Aku sudah di lapangan sama Bu Lilis.”" : "Rani melapor, “Pak Jati sedang menuju pintu selatan.”";
                    clue.text = Desk.Choices[8] == 'A' ? "Waktu latihan, warga mengenali penunjuk arah ke lapangan." : "Waktu latihan, Nisa dan Pak Jati memakai bangku panjang sebagai patokan.";
                    buttons[2].image.color = P.located > 0 ? dispatch.mint : dispatch.paper;
                    buttons[1].image.color = P.solved ? dispatch.mint : dispatch.paper;
                    break;
                case 4:
                    for (int i = 0; i < tiles.Length; i++)
                    {
                        tiles[i].localRotation = Quaternion.Euler(0, 0, -90 * P.turns[i]);
                        buttons[i].image.color = Connected(i) ? dispatch.mint : dispatch.paper;
                    }
                    clue.text = "Ikuti alur dari gerbang ke bunga. Potongan yang pas berubah hijau.";
                    break;
            }
            if (P.solved)
            {
                clue.text = Current.finding;
                status.text = "Temuan akan masuk buku laporan setelah kamu memilih tindakan.";
            }
        }

        void Update()
        {
            if (!Active || index != 2 || Desk.film.Paused) return;
            clock += Time.deltaTime * Desk.film.motion;
            float noise = (Mathf.Abs(P.channel - clearChannel) + Mathf.Abs(P.gain - clearGain)) * .104f;
            for (int i = 0; i < wave.Length; i++)
            {
                float amplitude = Mathf.Sin(i * .29f + clock * 4) + noise * Mathf.Cos(i * 4.8f + clock * 13);
                wave[i].localScale = new Vector3(1, .11f + Mathf.Abs(amplitude) * .66f, 1);
            }
        }
    }
}
