# Design Document: Cerdas Hitung (Petualangan Alam)

**Genre:** Game Edukasi Quiz Matematika 2D (SD)  
**Platform Target:** Desktop (Windows — fase pengembangan & uji coba) → Mobile Android (Google Play Store)  
**Orientasi Layar:** Landscape (16:9, responsive safe-area untuk layar HP berponi/rasio lebar)  
**Bahasa:** Full Bahasa Indonesia  
**Gaya Visual:** 2D Flat Cute Vector Cartoon (tanpa outline tebal, warna solid cerah pelangi, karakter imut berwajah ekspresif)  
**Monetisasi & Penyimpanan:** Gratis tanpa iklan (v1.0), penyimpanan progres lokal offline (`PlayerPrefs` / JSON)  
**Lokasi Proyek:** `c:\KULIAH\ProgramIseng\CerdasHitung` *(sebelumnya `CerdasHitungNusantara` — dikonfirmasi ulang jika ingin tetap/ganti)*

---

## 1. Konsep Visual & Karakter Alam Interaktif

- **Fokus Inti Gameplay:** Anak-anak memilih langsung jenis latihan matematika (`Tambah`, `Kurang`, `Kali`, `Bagi`, `Campuran`) dan tingkat kesulitan (`Mudah`, `Sedang`, `Sulit`).
- **Tanpa Tema Budaya:** Seluruh elemen rumah adat/budaya Nusantara dihapus dan digantikan oleh **dunia alam kartun flat-cute yang ceria & ekspresif**.
- **Layout Kuis Kiri–Kanan (Asimetris):**
  - **Kiri–Tengah:** Balok soal matematika warna-warni (`[ 12 ] [ + ] [ 8 ] [ = ] [ ? ]`) dan **4 tombol pilihan ganda besar** di bawahnya.
  - **Kanan:** **Karakter Alam Interaktif** berukuran besar yang merespons setiap jawaban pemain secara *real-time*:

| Karakter Alam | Saat Jawaban Benar 😊 | Saat Jawaban Salah / Waktu Habis 💥 (Nyawa -1) |
|---|---|---|
| **Gunung Merapi** | Tersenyum imut dengan pipi merona & bunga/bintang bermunculan | Meletus menyemburkan lava oranye & percikan api ke atas sambil berekspresi garang lucu |
| **Pohon & Petir** | Langit cerah, pohon tersenyum ceria sambil melambaikan tangan | Awan gelap datang & petir kuning menyambar pohon, daun berterbangan & pohon kaget |
| **Awan Tornado** | Angin tenang berubah menjadi awan pelangi imut yang tersenyum | Pusaran tornado berputar kencang di sisi kanan sambil menerbangkan daun/debu |
| **Bukit Gempa** | Bukit hijau berbunga tersenyum damai | Tanah berguncang (*screen shake*), muncul retakan, dan batu-batu kecil memantul |

---

## 2. Core Gameplay Loop

1. **Menu Utama (`MainMenu`)**
   - Judul game warna-warni ceria, ilustrasi karakter alam tersenyum (Gunung & Pohon), tombol besar **Mulai Bermain**, tombol **Pengaturan**, dan total bintang terkumpul.
2. **Pilih Kuis & Kesulitan (`SelectQuiz`)**
   - 5 kartu operasi warna-warni (`+` Merah, `-` Oranye, `×` Hijau, `÷` Biru, `Campuran` Ungu) + pilihan tingkat kesulitan (`Mudah`, `Sedang`, `Sulit`).
3. **Layar Kuis (`Gameplay`)**
   - **10 soal per stage** dengan **3 Nyawa (Hati)** dan **Timer 20 detik** (plus toggle **Mode Santai** tanpa timer).
   - Tiap soal atau pergantian kondisi dapat menampilkan salah satu dari 4 karakter alam di sisi kanan layar.
   - Menjawab **Benar** → karakter alam tersenyum senang, skor & combo naik, lanjut soal berikutnya.
   - Menjawab **Salah / Waktu Habis** → karakter alam memicu animasi reaksi (Merapi meletus / Petir menyambar pohon / Tornado berputar / Gempa mengguncang layar), 1 hati nyawa berkurang, dan jawaban benar disorot hijau sebentar agar anak belajar.
4. **Layar Hasil (`Result`)**
   - Menang (10 soal selesai, nyawa > 0) → hitung **Bintang 1–3**, tampilkan karakter tersenyum & statistik skor/combo.
   - Kalah (3 nyawa habis) → pesan penyemangat ("Ayo Coba Lagi!") + tombol Ulangi & Pilih Kuis Lain.

---

## 3. Arsitektur Teknis & Cross-Platform (Desktop → Android)

- **Engine & Pipeline:** Unity 6 LTS, template **Universal 2D (URP)**.
- **UI & Animasi:** Unity uGUI + TextMeshPro (`CanvasScaler` `1920×1080`, `SafeAreaFitter`) + animasi prosedural/Animator ringan (scale bounce, shake kamera, partikel lava/petir/daun/debu).
- **Arsitektur Kode (`Assets/Scripts/`):**
  - `Core/`: `GameManager`, `AudioManager`, `SaveDataService`.
  - `Quiz/`: `MathQuestionGenerator` (pure C# + EditMode Unit Tests), `QuizSession`, `DifficultyConfig`.
  - `Visuals/`: `NatureCompanionController` (mengontrol 4 karakter alam: state `Idle`, `Happy`, `DisasterReact`), `OperationColorTheme`, `ScreenShakeEffect`.
  - `UI/`: `MainMenuController`, `QuizSelectController`, `GameplayUIController`, `ResultPopupController`, `SafeAreaFitter`.
