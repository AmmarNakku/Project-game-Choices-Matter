using UnityEngine;
using UnityEngine.UIElements;
using static PosJaga.MorningShift;

namespace PosJaga
{
    public sealed class OperatorDesk : MonoBehaviour
    {
        [SerializeField] UIDocument document;
        [SerializeField] StyleSheet sheet;
        [SerializeField] MarketTable table;
        [SerializeField] AudioSource radio;
        const string SaveKey = "PosJaga.S1.Bab1.v1";
        readonly MorningShift shift = new();
        VisualElement board, content, roster, steps;
        Label mapPin, location, channel;
        AudioClip incoming, confirm;
        int width, height;

        void Start()
        {
            incoming = Tone(660, 880);
            confirm = Tone(523, 659);
            var root = document.rootVisualElement;
            root.styleSheets.Add(sheet);
            board = Box(root, "board");
            var header = Box(board, "brand");
            Text(header, "POS JAGA KOTA", "small");
            Text(header, "Pasar Pagi", "market");
            var indicator = Box(board, "shift");
            Text(indicator, "BAB 1", "chapter");
            Text(indicator, "Giliran Jaga Pertama", "shiftTitle");
            mapPin = Text(board, "", "pin");
            roster = Box(board, "roster");
            var paper = Box(board, "paper");
            var band = Box(paper, "band");
            var wave = Box(band, "wave");
            foreach (int size in new[] { 8, 17, 28, 14, 21, 9 })
                Box(wave, "bar").style.height = size;
            channel = Text(band, "", "channel");
            steps = Box(band, "steps");
            content = Box(paper, "content");
            location = Text(paper, "", "footer");
            Resize();
            Show();
        }

        static VisualElement Box(VisualElement parent, string style)
        {
            var element = new VisualElement();
            element.AddToClassList(style);
            parent.Add(element);
            return element;
        }

        static Label Text(VisualElement parent, string value, string style)
        {
            var label = new Label(value);
            label.AddToClassList(style);
            parent.Add(label);
            return label;
        }

        static AudioClip Tone(int first, int second)
        {
            const int rate = 24000;
            float[] data = new float[6000];
            for (int i = 0; i < data.Length; i++)
            {
                float time = (i % 3000) / (float)rate;
                float envelope = Mathf.Sin(time * Mathf.PI * 8);
                int hz = i < 3000 ? first : second;
                data[i] = .12f * envelope * Mathf.Sin(Mathf.PI * 2 * hz * time);
            }
            var clip = AudioClip.Create("Panggilan radio", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        void OnDestroy()
        {
            Destroy(incoming);
            Destroy(confirm);
        }

        void Update()
        {
            if (width != Screen.width || height != Screen.height)
                Resize();
        }

        void Resize()
        {
            width = Screen.width;
            height = Screen.height;
            float scale = Mathf.Min(width / 1440f, height / 840f);
            if (scale <= 0) return;
            board.style.scale = new Scale(new Vector3(scale, scale, 1));
            board.style.left = (width - 1440) * .5f;
            board.style.top = (height - 840) * .5f;
            table.Frame(scale);
            PlacePin();
        }

        void PlacePin()
        {
            Vector3 point;
            string caption;
            if (shift.Screen == Phase.Log)
            {
                point = table.MapPoint(-2.6f, 1.2f);
                caption = "Tiga peti";
            }
            else if (shift.ReportNumber == 1)
            {
                point = table.MapPoint(4.9f, .24f);
                caption = "Gerbang timur";
            }
            else if (shift.ReportNumber == 2)
            {
                point = table.MapPoint(shift.Rerouted ? -2.6f : 0, shift.Rerouted ? 1 : 0);
                caption = shift.Rerouted ? "Bongkar muat" : "Lorong tengah";
            }
            else
            {
                point = table.MapPoint(0, .62f);
                caption = shift.ReportNumber == 3 ? "Siaran pasar" : "Pasar Pagi";
            }
            float scale = Mathf.Min(width / 1440f, height / 840f);
            if (scale <= 0) return;
            mapPin.style.left = Mathf.Clamp(720 + (point.x - width / 2f) / scale - 91, 30, 678);
            mapPin.style.top = 420 - (point.y - height / 2f) / scale - 58;
            mapPin.text = caption;
            mapPin.style.display = shift.Screen == Phase.Welcome ? DisplayStyle.None : DisplayStyle.Flex;
        }

        void Show()
        {
            content.Clear();
            roster.Clear();
            steps.Clear();
            table.Present(shift);
            PlacePin();
            foreach (string person in new[] { "Rani", "Damar", "Pak Seno" })
            {
                var member = Box(roster, "member");
                var portrait = Text(member, person == "Pak Seno" ? "S" : person.Substring(0, 1), "initial");
                portrait.AddToClassList(person == "Pak Seno" ? "Seno" : person);
                var details = Box(member, "details");
                Text(details, person, "name");
                Station assignment = shift.Assignment(person);
                string duty = assignment switch
                {
                    Station.Gate => "Gerbang timur",
                    Station.Aisle => "Lorong tengah",
                    _ => "Siap"
                };
                Text(details, duty, assignment == Station.Standby ? "ready" : "busy");
            }
            for (int i = 0; i < 3; i++)
            {
                var step = Box(steps, "step");
                step.EnableInClassList("complete", i < shift.Decisions.Length);
                step.EnableInClassList("active", i == shift.ReportNumber - 1 && shift.Screen == Phase.Report);
            }

            switch (shift.Screen)
            {
                case Phase.Welcome: Welcome(); break;
                case Phase.Report: Report(); break;
                case Phase.Result: Result(); break;
                case Phase.Log: Log(); break;
            }
            content.Q<Button>().Focus();
        }

        void Heading(string band, string title, string footer)
        {
            channel.text = band;
            Text(content, title, "title");
            location.text = footer;
        }

        void Line(string speaker, string words)
        {
            Text(content, speaker, "speaker");
            Text(content, "“" + words + "”", "quote");
        }

        void Action(string title, System.Action callback, string style = "primary")
        {
            var button = new Button(callback) { text = title, name = style };
            button.AddToClassList(style);
            content.Add(button);
        }

        void Next()
        {
            shift.Advance();
            radio.PlayOneShot(shift.Screen == Phase.Report ? incoming : confirm);
            Show();
        }

        void Welcome()
        {
            Heading("DI POS   /   PAGI", "Dua gelas teh,\nsatu kursi", "Kota Sela    /    Pos Pasar Pagi");
            Line("Bu Lilis", "Teh satu buat yang baru. Satu lagi buat yang nanti ngajarin yang baru.");
            Line("Pak Seno", "Terima kasih. Saya kira Bu Lilis sudah lupa saya masih kerja di sini.");
            Line("Bu Lilis", "Kalau lupa, tehnya saya bawa satu.");
            Box(content, "gap");
            Action("Angkat radio", Next);
            string saved = PlayerPrefs.GetString(SaveKey);
            if (IsComplete(saved))
                Action("Baca catatan terakhir", () => { shift.Review(saved); Show(); }, "review");
        }

        void Option(char id, string title, string description)
        {
            var button = new Button(() =>
            {
                shift.Choose(id);
                if (shift.Decisions.Length == 3)
                {
                    PlayerPrefs.SetString(SaveKey, shift.Decisions);
                    PlayerPrefs.Save();
                }
                radio.PlayOneShot(confirm);
                Show();
            }) { name = id.ToString() };
            button.AddToClassList("option");
            content.Add(button);
            Text(button, id.ToString(), "letter");
            var body = Box(button, "optionBody");
            Text(body, title, "optionTitle");
            Text(body, description, "description");
        }

        void Report()
        {
            string number = "LAPORAN MASUK   /   0" + shift.ReportNumber;
            switch (shift.ReportNumber)
            {
                case 1:
                    Heading(number, "Papan salah arah", "Radio pasar    /    Gerbang timur");
                    Line("Bu Lilis", "Pos, papan di gerbang timur muter lagi. Tadi satu keluarga hampir ikut antre bongkar sayur.");
                    Text(content, "Panah masuk mengarah ke gudang. Siapa yang kamu kirim?", "body");
                    Box(content, "gap");
                    Option('A', "Kirim Rani", "Pasang papan cadangan dan antar pengunjung ke pintu masuk.");
                    Option('B', "Kirim Damar", "Perbaiki dudukan papan utama. Bu Lilis akan memandu pengunjung.");
                    break;
                case 2:
                    Heading(number, "Lorong mulai padat", "Telepon    /    Lorong tengah");
                    Line("Ari", "Pos, saya punya tiga troli yang mau masuk dan satu lorong yang kayaknya punya rencana sendiri.");
                    Text(content, "Pak Jati dan Nisa menunggu sambil membawa bunga. " + shift.GateOfficer + " masih di gerbang timur.", "body");
                    Box(content, "gap");
                    Option('A', "Kirim " + shift.AisleOfficer, "Atur antrean bersama Bu Lilis agar troli dan pembeli lewat bergantian.");
                    Option('B', "Hubungi Bu Lilis dan Ari", "Alihkan kiriman lewat akses bongkar muat di belakang pasar.");
                    break;
                case 3:
                    Heading(number, "Siaran pertamamu", "Pengeras suara    /    Seluruh pasar");
                    Line("Bu Lilis", "Lorong sudah lancar. Bisa bantu beri arahan buat yang baru datang?");
                    Text(content, "Pilih pesan untuk disiarkan.", "body");
                    Box(content, "gap");
                    Option('A', "Sapa pengunjung", "Selamat pagi. Pintu masuk pasar ada di gerbang timur. Lorong tengah sudah bisa dilewati. Silakan ikuti papan petunjuk.");
                    Option('B', "Beri arahan kepada kurir", "Untuk pengantar barang, silakan hubungi pengelola di gerbang timur sebelum masuk. Bu Lilis akan menunjukkan tempat bongkar muat.");
                    break;
            }
        }

        void Result()
        {
            int number = shift.ReportNumber;
            string status = "KABAR LAPANGAN   /   0" + number;
            switch (number)
            {
                case 1:
                    Heading(status, "Pintu ditemukan", "Gerbang timur    /    " + shift.GateOfficer + " masih bertugas");
                    Line(shift.GateOfficer, shift.GateOfficer == "Rani"
                        ? "Sudah ketemu pintunya. Anak mereka kecewa sedikit. Katanya dia sudah siap bantu angkat kol."
                        : "Panahnya sudah benar. Bu Lilis bilang kali ini yang miring cuma tulisan saya.");
                    break;
                case 2:
                    Heading(status, "Lorong kembali lancar", "Pasar Pagi    /    Arus kembali normal");
                    if (shift.Rerouted)
                    {
                        Line("Ari", "Troli pertama sudah masuk belakang. Yang kedua ikut saya. Yang ketiga lagi debat sama roda.");
                        Line("Bu Lilis", "Angkat sedikit bagian depannya.");
                        Line("Ari", "Sudah sepakat, Bu. Rodanya ikut.");
                    }
                    else if (shift.AisleOfficer == "Rani")
                    {
                        Line("Rani", "Pak Jati, tunggu di samping kios bunga, ya. Setelah troli hijau, giliran Bapak sama Nisa.");
                        Line("Nisa", "Aku boleh bilang ‘giliran berikutnya’?");
                        Line("Rani", "Boleh. Pelan dulu. Kakekmu sudah dengar dari sini.");
                    }
                    else
                    {
                        Line("Pak Seno", "Bu Lilis, bisa pinjam dua bangku buat tempat tunggu?");
                        Line("Bu Lilis", "Yang merah jangan diduduki. Itu punya penjual bubur.");
                        Line("Pak Seno", "Pos, lorong mulai lancar. Bangku merah juga masih utuh.");
                    }
                    break;
                case 3:
                    Heading(status, "Pesan tersampaikan", "Radio pasar    /    Akhir giliran");
                    if (shift.Visitors)
                        Line("Nisa", "Tadi suaranya kedengaran sampai kios Kakek!");
                    else
                        Line("Ari", "Kalau pesannya begini, saya bisa terusin ke teman-teman kurir.");
                    Line("Damar", "Dari belakang gudang cuma terdengar beberapa kata. Besok kita cek jangkauannya, ya.");
                    break;
            }
            Text(content, shift.Summary(number), "note");
            Box(content, "gap");
            Action(number < 3 ? "Terima laporan berikutnya" : "Tutup giliran", Next);
        }

        void Log()
        {
            Heading("BAB 1   /   SELESAI", "Catatan giliran", "Berikutnya    /    Tiga Peti yang Hilang");
            foreach (int index in new[] { 1, 2, 3 })
                Text(content, "0" + index + "   " + shift.Summary(index), "entry");
            Line("Ari", "Tiga peti buat besok pagi. Saya tulis titip di gudang, ya.");
            Line("Nisa", "Besok giliran aku pegang mikrofon!");
            Text(content, "Dua gudang di peta. Satu tanda terima.\nBesok, cek juga suara di belakang pasar.", "note");
            Box(content, "gap");
            Action("Mainkan lagi", Next);
        }
    }
}
