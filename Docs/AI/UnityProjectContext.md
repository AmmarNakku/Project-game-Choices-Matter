# Choices Matter

Konteks per 14 Desember 2026 dari revisi awal a98d85e di `D:/Unity/Game cozy/choices matter/Choices Matter`.

- `ProjectSettings/ProjectVersion.txt` menentukan Unity 6000.3.14f1. GraphicsSettings dan QualitySettings mengarah ke Universal Render Pipeline. Input System aktif di ProjectSettings.
- `Packages/manifest.json` dan `packages-lock.json` mencakup URP 17.3, Input System 1.19, dan Unity Test Framework 1.6. Proyek awal memuat SampleScene, profil rendering di Assets/Settings dan skrip tutorial di Assets/TutorialInfo. Skrip runtime memakai Assembly-CSharp.
- Buka `Assets/Scenes/Season1.unity` dan tekan Play. Scene ini memakai Canvas uGUI dan menjadi scene pertama di Build Settings. `Bab1.unity` memuat prototipe awal berbasis UI Toolkit. Acuan alur ada di `../../Pos Jaga Kota - Season 1.md`.
- Edit naskah di Hierarchy melalui grup Cerita, pilih bab dan laporan, lalu ubah Story Beat di Inspector. Pertahankan urutan bab, urutan keputusan, dan kode B1-P1 sampai B5-P3 karena penugasan dan simpanan mengikuti urutan ini. Kolom Memories mengacu pada kode pilihan terdahulu. Tanda `{lorong}`, `{gudang}`, dan `{kiriman}` otomatis menampilkan nama petugas yang tersedia.
- Ubah posisi petugas saat bertugas lewat Diorama → Pasar Pagi → Titik tugas. Letak awal petugas dan warga bisa diubah langsung di objek karakter. Tata letak panel dan tombol ada di Meja operator - UI → Tampilan. Teks cerita berasal dari Story Beat saat Play.
- Validasi lokal memakai Editor dan log Unity. Saat pemeriksaan awal, alat MCP Unity dan suite tes khusus permainan belum tersedia. Target distribusi belum ditentukan.

## Penyuntingan adegan sinematik

- Buka Season1. Pada objek laporan, komponen Story Beat menyimpan dialog dan hasil. Pisahkan paragraf dengan satu baris kosong. Awali ucapan dengan nama karakter dan empat spasi, misalnya “Rani    Saya di gerbang.” Nama Pos mengarah ke karakter pemain.
- Komponen Shot List menyimpan kamera pembuka dan kamera hasil A/B. Geser objek di grup Kamera - titik pengambilan atau anak Kamera pada karakter. Atur durasi pembuka dan kecepatan baca per laporan. Komponen Season Film pada Operator mengatur kamera bahu dan kecepatan global.
- Ruang Operator dan Lorong Pasar memuat pemeran jarak dekat. Timeline - Napas operator memakai Assets/Film/Operator.playable. Gerakan wajah mengikuti Film Actor. Diorama memuat lokasi dan penugasan petugas.
- Di Meja operator - UI → Tampilan, edit Subtitle dan Keputusan. Aktifkan grup Keputusan sementara untuk menyunting tata letak tombol. Saat Play, tombol Lanjut mempercepat satu bagian dialog. Jeda menghentikan pergantian dialog. Pemain dapat memilih Mulai ulang untuk mengulang musim dari awal.

## Navigasi dan interaksi warga

- Di Season1, buka Kota Sela - Distrik Pasar → 07 Aktivitas Kota → City Activity. Atur Greeting Distance dan Greeting Chance untuk sapaan spontan. Warga memilih pasangan yang dapat dijangkau langsung, kemudian bergiliran mengangkat tangan dan mengangguk. Pemeriksaan di gudang memprioritaskan pasangan dari tim pengiriman.
- Di Routes, Bab mengatur jadwal. Stops memuat titik tujuan yang dipilih secara acak. Daftar kosong cocok untuk warga yang tetap di tempat. Tujuan dipakai untuk evakuasi atau ujung rute kendaraan. Nav Mesh Agent pada model warga diaktifkan saat gilirannya tiba.
- Geser titik di 08 Navigasi warga → Tujuan warga untuk mengubah tujuan. Jika memindahkan properti, sesuaikan juga volume di Batas, lalu tekan Bake pada Nav Mesh Surface di 08 Navigasi warga. Simpan scene dan aset hasil bake. Jalur kendaraan tetap terpisah.
- Drill dan Drill End membatasi waktu menyimak pengumuman. Loudspeaker menjadi arah pandang. Inspection mengatur pemeriksaan peti. Meeting memulai adegan warga di lapangan. Perpindahan ke lapangan memakai pergantian adegan dan tidak menunggu simulasi tiba.
- Saat menguji, cek gerak di panorama, Jeda dan Putar, gestur di gudang, warga menyimak latihan, jalur selatan tanpa kendaraan, dan sapaan di pasar saat dibuka kembali.


## Suara dan hubungan sosial

Di Season1, pilih Kota Sela - Distrik Pasar → 09 Percakapan warga. Komponen Social Voices mengatur tujuh sisipan dialog. Di Exchanges, ganti First dan Second bersama klip Call dan Reply yang sesuai. Klip ada di Assets/Film/Suara. Di Scenes pilih Story Beat, titik kamera, posisi, pasangan, dan topik. Choice memakai nomor keputusan dari 1 sampai 14. Shared Chapter menentukan bab yang harus pernah dialami bersama. Unfamiliar dipakai bila tidak ada riwayat tersebut, termasuk simpanan lama.

Setiap warga punya Identity unik di City Activity → Routes. Pertahankan ID saat mengganti nama objek. Pasangan mengingat jumlah pertemuan, bab bersama, dan topik terakhir. Pertemuan berikutnya lebih mungkin menghasilkan sapaan. Sapaan bersuara di latar dibatasi ke kamera jalan yang cukup lama dan pasangan yang terlihat di layar. Saat latihan dan evakuasi tidak ada sapaan spontan. Percakapan di lapangan berlangsung sesudah semua tiba.

Memori sosial disimpan lewat PlayerPrefs pada PosJaga.S1.Social.v1. Memulai ulang musim setelah konfirmasi juga membersihkan memori. Jangan mengubah ID pada simpanan aktif bila ingin mempertahankan relasi.

### Sumber suara prototipe

Klip sintetis bahasa Indonesia dibuat lokal dengan Piper dan model id_ID-news_tts-medium dari rhasspy/piper-voices. Dua karakter dasar memakai penyesuaian nada dan tempo, dengan variasi tambahan pada Sari dan Yudi. Suara merupakan contoh prototipe. Kartu model mencantumkan data latih Indonesian Speech Database for TTS dari S. Sakti dkk. dengan lisensi CC BY-NC-SA 4.0. Gunakan rekaman atau model yang hak komersialnya sudah jelas sebelum rilis komersial.

- [Kartu model](https://huggingface.co/rhasspy/piper-voices/blob/main/id/id_ID/news_tts/medium/MODEL_CARD)
- [Sumber data](https://github.com/s-sakti/data_indsp_news_tts)
- [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)


## Dialog utama dan ekspresi

Buka Season1 → 10 Dialog utama - Season 1 → Main Cast → Lines. Tiap entri memuat nama pemeran, teks ucapan, Mood dan AudioClip. Sembilan pemeran tampil di layar. Penjaga gudang berbicara dari luar layar. Season Film menghentikan klip ketika pemain memilih Lanjut dan menjeda klip melalui Jeda.

- Teks dalam tanda kutip “…” pada Story Beat harus cocok dengan Text tanpa tanda kutip di Main Cast. Untuk mengubah kalimat, edit kedua tempat dan ganti klipnya. Pakai teks unik untuk tiap entri. Untuk pengumuman hasil pilihan, samakan Text dengan seluruh Action milik opsi A atau B dan pilih Pos sebagai Actor.
- Pilih Hangat, Gembira, Lega, Cemas, Penasaran atau Tegas untuk mengubah alis, mata dan gestur. Film Actor menggerakkan bibir berdasarkan tingkat energi dan perubahan sinyal audio pada posisi pemutaran. Fitur ini tidak bergantung pada berkas penanda fonem. Gunakan klip mono, Preload Audio Data dan Decompress On Load supaya sampel dapat dibaca di Unity.
- Assets/Film/Dialog memuat 92 WAV. Angka sesudah B menandai bab, lalu urutan klip dan nama peran. Pertahankan file .meta saat mengganti WAV. Pos mengucapkan delapan pengumuman pilihan, sesudah pemain memutuskan. Deskripsi tindakan dan narasi tetap berupa teks.
- Suara prototipe dibuat dari model Piper id_ID-news_tts-medium yang sama dengan bagian Suara dan hubungan sosial di atas. Praat digunakan untuk membedakan formant, nada, rentang intonasi dan tempo sepuluh peran. Data latih yang tercantum pada kartu model menggunakan CC BY-NC-SA 4.0. Untuk rilis komersial gunakan rekaman atau model dengan hak komersial yang jelas.


## Menu utama dan sistem permainan

Buka Assets/Scenes/Season1.unity dan tekan Play. Di Meja operator - UI → 00 Menu utama dan sistem terdapat komponen Season Menu, panel Beranda, Layar informasi dan jeda serta Kamera Album. Kamera menu ada di Kota Sela - Distrik Pasar. Aset menu, ikon, klik, font dan lisensi tersimpan di Assets/Menu. Untuk menyunting HUD saat di luar Play Mode, sembunyikan Beranda dan ubah sementara Alpha pada Canvas Group milik Tampilan ke 1. Kembalikan sebelum menyimpan.

- Berkas cerita menyediakan tiga slot. Slot pertama memakai kunci PlayerPrefs lama PosJaga.S1.v1 dan PosJaga.S1.Social.v1. Dua slot berikutnya memakai akhiran .1 dan .2. Mulai cerita baru pada slot terisi meminta konfirmasi. Lanjutkan memulai kembali laporan atau hasil keputusan terakhir dari awal bagian itu.
- Pilih bab membuka bab yang sudah dicapai slot aktif. Putar ulang memakai pilihan sebelum bab tersebut, memisahkan memori sementara dan kembali ke beranda saat bab berakhir. Album menampilkan keputusan yang sudah dibuat, ringkasan, dan rekonstruksi adegan dari kamera hasil pilihan A atau B.
- Esc atau Jeda membuka menu dalam permainan. Riwayat dialog dimulai ulang tiap sesi. Lewati ke pilihan berikutnya berhenti sebelum pemain menentukan aksi. Dari layar akhir pilih Menu utama.
- Pengaturan berlaku lintas slot. Sesuaikan volume musik, suara dan efek, laju teks, ukuran dialog, gerak kamera serta konfirmasi pilihan. Pilihan awal meminta konfirmasi di Bab 4. Laju cepat tidak memotong suara. Ukuran dialog dapat mengecil agar teks panjang tetap muat. Tombol Keluar menghentikan Play Mode di Editor dan keluar dari permainan pada build desktop.


## Meja operator Season 1

- Buka Assets/Scenes/Season1.unity. Di Hierarchy, buka Meja operator - UI > Tampilan > Pusat operasi. Objek ini disembunyikan sampai cerita menunggu pilihan. Untuk pratinjau di Scene View, aktifkan sementara Pusat operasi dan satu panel anak, lalu kembalikan status aktif sebelum menyimpan.
- SeasonDispatch memuat Reports untuk 14 keputusan, Places untuk sembilan penanda pasar dan People untuk keahlian serta potret. Saat mengganti karakter, ganti juga tekstur Photo di People. Pertahankan key StoryBeat dan ID lokasi. Teks aksi, ingatan dan hasil tetap mengikuti StoryBeat. Urutan A/B menentukan hasil di save.
- Uji cepat melalui Jeda > Lewati ke pilihan berikutnya. Klik Radio, kembali ke meja, buka Monitor atau Mikrofon untuk siaran, klik lokasi, pilih kartu dan tekan tombol penugasan atau siaran. Buku laporan dibuka dari peta. Keputusan disimpan saat dikonfirmasi sebelum penanda bergerak. Putar ulang bab memakai riwayat sementara.

## Ruang operator interaktif
- Di Ruang Operator > Meja dan monitor > Peralatan interaktif terdapat Kamera meja, delapan titik benda dan Kamera untuk tiap sorotan. Radio, monitor dan cangkir asli tetap berada di Meja dan monitor. Saat memindahkannya, geser juga titik terkait. Kamera menghadap sesuai rotasi Transform.
- Meja operator - UI > Tampilan > Pusat operasi > Interaksi meja memuat OperatorRoom. Atur durasi lewat Seconds. Titik interaksi memakai tombol UI yang mengikuti proyeksi benda 3D. Untuk mengganti foto fisik, ubah juga tekstur Gambar di tiga bingkai Foto tim.
- Telepon memutar ulang cuplikan laporan bila tersedia. Foto tim meringkas rekan pada laporan sebelumnya. Kalender mengikuti bab, Buku membaca keputusan slot aktif, Kopi memberi waktu istirahat. Tidak ada perubahan format simpanan.

## Hubungan operator dan kesiapan tim
- Foto tim membuka Kabar tim di Meja operator - UI > Tampilan > Pusat operasi > Interaksi meja. Pilih foto untuk membaca kenangan terakhir, lalu Tanya kesiapan untuk membaca balasan. Percakapan ini berupa teks. Membuka panel berulang tidak menciptakan tugas baru.
- TeamRoster pada Pusat operasi mengatur balasan, beban, pemulihan dan waktu persiapan. SeasonDispatch > Reports menyimpan rekan pendukung dan kenangan per pilihan. Pada siaran, kolom Helper menunjuk orang yang terlibat lewat pesan. Jaga urutan keputusan serta kecocokan nama dengan People dan Members.
- Data dihitung ulang dari keputusan slot saat laporan masuk. Hubungan baru beralih menjadi Mulai akrab setelah satu kerja sama, lalu Saling percaya pada tiga. Koordinasi awal 0,65 detik berkurang separuh kemudian nol. Tenaga awal 4, tugas utama menghabiskan 2, mendampingi 1, tidak ikut tugas lapangan memulihkan 1. Siaran tidak mengubah tenaga. Pergantian bab memulihkan 1. Sisa tenaga 2–3 menambah 0,42 detik persiapan dan 0–1 menambah 1,2 detik. Semua opsi tetap terbuka. Bab 4 menghitung persiapan dua petugas secara terpisah.
- Uji dengan memilih Rani atau Damar untuk papan gerbang, kemudian Ari untuk troli. Bandingkan Foto tim dan pratinjau kartu Rani pada awal Bab 2. Fitur memakai save lama, tanpa kunci baru. Putar ulang hanya membaca keputusan hingga bab yang dipilih.

## Waktu santai dan jejak keputusan
- Pada scene Season1, cari t:ShiftBreak di Hierarchy. Chapters mengatur pemicu, kamera, kejadian kecil, dan dua kegiatan per bab. Masukkan nama Friend yang cocok dengan People dan Members. Setiap kegiatan menyediakan dua jawaban, balasan dan kenangan. Dialog tambahan menggunakan teks dan kamera karakter yang ada.
- Meja operator - UI > Tampilan > Waktu santai memuat tombol, potret dan teks. Objek Jejak Bab 1 sampai 5 berada di gerbang, gudang, lapangan dan kios bunga. Pasangan A/B mengikuti nomor keputusan (mulai dari 1) dalam Landmarks. Bantal dan bunga di Ruang Operator mengikuti jawaban santai.
- Jeda muncul setelah hasil B1-P3, B2-P3, B3-P3, setelah Semua sudah tiba di Bab 4, dan setelah B5-P2. Biarkan adegan hasil berjalan. Lewati ke pilihan berikutnya dari menu jeda dapat melompati jeda beserta kejadian pendek. Lewati jeda di panel tidak memberi bonus. Setiap obrolan yang dituntaskan memberi satu tingkat kerja sama saat perhitungan tim berikutnya.
- PlayerPrefs PosJaga.Breaks.v1.<slot> menyimpan riwayat tambahan, terpisah dari 14 keputusan lama. Jawaban A/B untuk kegiatan pertama dan C/D untuk kedua, tanda titik untuk belum dimainkan, tanda hubung untuk dilewati. Permainan lama dimulai tanpa kenangan tambahan. Putar ulang hanya membawa kenangan bab sebelumnya dan tidak mengganti simpanan utama.

## Investigasi pasar
- Setelah menerima radio, buka Monitor pada B1-P1 (foto CCTV), B2-P2 (nomor peti), B3-P1 (kanal dan penguatan), B4-P2 (dua laporan warga), atau B5-P1 (ubin jalan). Bantu satu langkah bisa diulang. Lewati ke peta membuka pengiriman tanpa menambah temuan. Kedua pilihan cerita tetap tersedia.
- Temuan yang selesai muncul di peta sebelum kartu dipilih, kemudian masuk Buku laporan bersama hasil keputusan. Progres per slot memakai PosJaga.Investigation.v1.<slot>. Setelah melanjutkan save, buka kembali radio dan monitor. Putar ulang bab membuka investigasi baru tanpa mengganti slot utama.
- Lihat Meja operator - UI > Tampilan > Pusat operasi > Investigasi pasar > Meja kerja. Pilih komponen MarketInvestigation di Pusat operasi untuk mengubah isi Cases, gambar CCTV, label, nomor peti, target kanal dan klip tes. Pertahankan urutan lima kasus serta tombol sesuai mekaniknya. Ticket For Crate berupa permutasi 0, 1 dan 2. Nomor peti merupakan properti fiksi. Gambar di Assets/Dispatch/Clues adalah cuplikan scene Unity. Setelah mengubah gerbang, sesuaikan foto dan area klik Tiang G-1.
