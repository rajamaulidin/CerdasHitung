# Rencana Desain UI/UX — Cerdas Hitung (Flat Cute & Alam Interaktif)

**Target Layar:** Landscape 16:9 (`1920×1080` reference), adaptif hingga `21:9` dengan `SafeAreaFitter`.  
**Gaya Visual:** *Flat Cute Vector Cartoon* mengikuti referensi visual (bentuk membulat halus, warna solid cerah tanpa garis tepi tebal, ekspresi wajah imut dengan pipi merona).

---

## 1. Layout Halaman Kuis (`Gameplay`) — Sesuai Referensi Gambar

Berbeda dengan kuis biasa yang simetris di tengah, layar `Gameplay` dibagi menjadi **2 zona utama**:

```text
+-------------------------------------------------------------------------+
| [◀]  [❤ ❤ ❤]       + Tambah • Mudah        [Soal 3/10]  [⏱ 16s]       |
| ==================[ Bar Waktu Pelangi ]================================ |
+------------------------------------+------------------------------------+
|                                    |                                    |
|   ZONA KIRI-TENGAH (~58%)          |   ZONA KANAN (~42%)                |
|                                    |                                    |
|   Balok Soal Warna-Warni:          |      Karakter Alam Interaktif:     |
|   [ 12 ] [ + ] [ 8 ] [ = ] [ ? ]   |      - Gunung Merapi (meletus!)    |
|                                    |      - Pohon (tersambar petir!)    |
|   Pilihan Jawaban (2x2 Besar):     |      - Tornado (berputar!)         |
|   +------------+  +------------+   |      - Bukit Gempa (retak+goyang!) |
|   |   A.  19   |  |   B.  20   |   |                                    |
|   +------------+  +------------+   |      😊 Tersenyum saat Benar       |
|   +------------+  +------------+   |      😠/⚡/🌪️ Bereaksi saat Salah   |
|   |   C.  21   |  |   D.  18   |   |                                    |
|   +------------+  +------------+   |                                    |
+------------------------------------+------------------------------------+
```

- **Kenapa Asimetris Kiri–Kanan?**
  1. Mata anak langsung fokus ke **deretan ubin soal warna-warni** di kiri-tengah (seperti ubin huruf `E L A D O` di gambar referensi), sehingga soal terasa seperti permainan balok, bukan soal ujian kertas yang kaku.
  2. **Karakter alam di kanan** punya panggung luas untuk bergerak tanpa menutupi soal ataupun tombol jawaban.
  3. Di HP Landscape, jempol kiri/kanan tetap nyaman menjangkau tombol jawaban besar.

---

## 2. Desain 4 Karakter Alam & Animasi Reaksi

Setiap tema punya palet latar & tanah yang serasi (sama seperti latar padang rumput hijau vs latar tanah vulkanik hangat di gambar referensi):

1. **Tema 1 — Gunung Merapi (`Volcano`):**
   - Latar langit oranye krem hangat + tanah cokelat vulkanik.
   - *Idle / Benar:* Gunung cokelat bermahkota lava oranye lucu tersenyum manis, pipi merah muda.
   - *Salah (Nyawa -1):* Gunung mengembung lalu **meletus**, lava menyembur keluar dari puncak + percikan api oranye berterbangan + wajah berubah cemberut lucu (`>:)`).
2. **Tema 2 — Pohon & Petir (`StormTree`):**
   - Latar langit biru cerah + bukit hijau berbunga.
   - *Idle / Benar:* Pohon hijau tinggi lucu (seperti di referensi atas!) melambaikan tangan & tersenyum ceria.
   - *Salah (Nyawa -1):* Awan mendung muncul di atasnya, **kilat petir kuning menyambar** pucuk pohon, pohon bergetar dengan ekspresi kaget & daun-daun hijau berhamburan.
3. **Tema 3 — Awan Tornado (`Tornado`):**
   - Latar langit biru-ungu lembut + padang rumput.
   - *Idle / Benar:* Awan lucu tersenyum tenang dengan pelangi kecil di belakangnya.
   - *Salah (Nyawa -1):* Awan berubah menjadi **corong tornado berputar cepat** di sisi kanan, menerbangkan daun & debu melingkar.
4. **Tema 4 — Bukit Gempa (`Earthquake`):**
   - Latar langit kuning pastel + perbukitan hijau/batu.
   - *Idle / Benar:* Bukit lucu berbunga tersenyum damai.
   - *Salah (Nyawa -1):* Seluruh layar mengalami **getaran gempa (*screen shake*)**, muncul garis retakan di bukit kanan & batu-batu kecil terpental ke atas.

*(Catatan UX: Seluruh 4 karakter dapat bergantian per soal atau sesuai urutan progres soal 1–10 agar anak selalu menantikan reaksi animasi berikutnya!)*

---

## 3. Halaman Lainnya (`MainMenu`, `SelectQuiz`, `Result`, `Settings` & `Pause`)

- **`MainMenu`:** Latar bukit hijau & langit biru ceria bergaya flat-cute dengan karakter Pohon & Gunung tersenyum di kiri-kanan, judul game warna-warni pelangi, tombol hijau besar **MULAI BERMAIN**, pill Total Bintang, dan tombol Pengaturan.
- **`SelectQuiz`:** Fokus murni pada **5 kartu operasi warna pelangi** (`+` Merah, `-` Oranye, `×` Hijau, `÷` Biru, `Campuran` Ungu) + 3 tombol kesulitan (`Mudah`, `Sedang`, `Sulit`) + tombol **MULAI KUIS!**.
- **`ResultPopup`:** Menampilkan 3 bintang, ekspresi senang dari karakter alam (atau ekspresi penyemangat jika kalah), skor, jawaban benar, dan combo max.
- **`SettingsPopup` & `PausePopup`:** Pengaturan BGM/SFX, toggle **Mode Santai (tanpa timer)**, reset progres 2 langkah, dan pause yang langsung menghentikan timer.
