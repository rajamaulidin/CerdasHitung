# Panduan Rilis ke Google Play Store — Cerdas Hitung

Panduan ini disiapkan untuk tahap rilis Android setelah pengujian Desktop & Android lokal selesai.

## 1. Persiapan Keystore Rilis (Sekali Seumur Hidup)
> **PENTING:** Jangan pernah memasukkan file `.keystore` atau password ke repository Git/GitHub! Simpan cadangannya di tempat aman (Google Drive terenkripsi / password manager).

Buat keystore lewat Unity Editor:
1. Buka **File → Build Profiles → Android → Player Settings → Publishing Settings**.
2. Centang **Custom Keystore** → klik **Keystore Manager → Create New → Anywhere** (simpan di luar folder Git, misal `C:\Users\Asus\Keystores\cerdas-hitung.keystore`).
3. Isi password & buat alias (`cerdashitung`), catat baik-baik.

## 2. Build Android App Bundle (`.aab`) untuk Play Store
Google Play Store mewajibkan format **`.aab`** (bukan `.apk`).

Lewat Unity CLI:
```powershell
unity build "C:\KULIAH\ProgramIseng\CerdasHitung" `
  --target Android `
  --android-export-type aab `
  --output "C:\KULIAH\ProgramIseng\CerdasHitung\Build\Android\CerdasHitung.aab"
```
*(Untuk tes langsung di HP Android lewat kabel USB sebelum rilis, gunakan `--android-export-type apk`.)*

Pengaturan Android yang sudah dikonfigurasi di proyek ini:
- **Package Name:** `com.programiseng.cerdashitung`
- **Orientasi:** Terkunci **Landscape** (`LandscapeLeft` & `LandscapeRight`)
- **Scripting Backend:** **IL2CPP** + **ARM64** (wajib untuk Google Play)
- **Minimum API Level:** Android 7.0 (API 24)

## 3. Daftar & Upload di Google Play Console
1. Daftar akun **Google Play Console** (biaya registrasi \$25 sekali bayar).
2. Buat aplikasi baru:
   - Nama: **Cerdas Hitung**
   - Bahasa default: **Indonesia**
   - Kategori: **Game → Edukasi**
3. Siapkan materi toko:
   - **Ikon Aplikasi:** 512 × 512 px (PNG)
   - **Feature Graphic:** 1024 × 500 px
   - **Screenshot Landscape:** minimal 2–4 gambar layar `MainMenu`, `SelectQuiz`, dan `Gameplay` (1920 × 1080 px).
   - **Privacy Policy URL:** Karena game v1.0 ini offline tanpa iklan dan tanpa pengumpulan data pribadi, buat halaman Privacy Policy sederhana (misal di GitHub Pages) yang menyatakan hal tersebut.
   - **Target Audience & Content Rating:** Tandai cocok untuk anak-anak / semua umur (keluarga).
4. **Closed Testing (Akun Personal Baru):**
   - Upload `.aab` ke jalur **Closed Testing**, undang minimal 12 tester untuk aktif selama 14 hari berturut-turut sebelum mengajukan akses ke **Production**.
