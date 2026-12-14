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

