# Cerdas Hitung — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use `superpowers:executing-plans` (or `superpowers:subagent-driven-development`) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Membangun game kuis matematika SD 2D (*Cerdas Hitung*) di Unity bergaya *Flat Cute Cartoon* warna-warni untuk Desktop (16:9) → Android Play Store (`.aab`), dengan layout kuis asimetris kiri-kanan dan 4 karakter alam reaktif (Gunung Merapi meletus, Pohon tersambar petir, Tornado berputar, Bukit Gempa retak+goyang saat salah; tersenyum ceria saat benar).

**Architecture:** Logika inti kuis (`MathQuestionGenerator`, `QuizSession`, `SaveDataService`) dipisahkan sebagai Pure C# di `Assets/Scripts/` dan diuji dengan Unity Test Framework (EditMode). UI menggunakan Unity uGUI + TextMeshPro (`CanvasScaler` `1920×1080` + `SafeAreaFitter`). Sistem visual karakter kanan dikendalikan oleh `NatureCompanionController` dengan state `Idle`, `HappySmile`, dan `DisasterReact` + `ScreenShakeEffect` + partikel 2D.

**Tech Stack:** Unity 6 LTS (`com.unity.template.universal-2d`), `com.unity.pipeline`, Unity Input System, TextMeshPro (uGUI), Unity Test Framework, Android Build Support, Git.

**Spec:** [design_doc.md](file:///C:/Users/Asus/.gemini/antigravity/brain/c9c0a654-d176-4a28-8b41-c6a012f710ac/design_doc.md) & [ui_ux_design.md](file:///C:/Users/Asus/.gemini/antigravity/brain/c9c0a654-d176-4a28-8b41-c6a012f710ac/ui_ux_design.md)

## Global Constraints
- **Orientasi:** Landscape (16:9 / `1920x1080` reference, `SafeAreaFitter` aktif).
- **Bahasa:** Full Bahasa Indonesia di seluruh UI, teks soal, tombol, dan pesan hasil.
- **Visual:** 2D Flat Cute Cartoon warna-warni ceria (tanpa tema budaya/rumah adat), ubin soal warna-warni di kiri-tengah (~58%), karakter alam interaktif di kanan (~42%).
- **Reaksi Alam:** 4 tema karakter (Gunung Merapi, Pohon & Petir, Tornado, Bukit Gempa) — tersenyum saat jawaban benar, memicu animasi bencana mini + nyawa -1 saat salah/waktu habis.
- **Pilihan Kuis:** 5 operasi (`Tambah`, `Kurang`, `Kali`, `Bagi`, `Campuran`) × 3 tingkat kesulitan (`Mudah`, `Sedang`, `Sulit`).
- **Gameplay:** 10 soal per stage, 4 pilihan ganda, 3 nyawa, timer 20 detik (plus Mode Santai tanpa timer), bintang 1–3, save offline (`PlayerPrefs`/JSON).
- **Git Hygiene:** `.gitignore` Unity resmi wajib terpasang sebelum commit pertama (`Library/`, `Temp/`, `obj/`, `Build/` tidak boleh masuk Git).

## Review Focus
1. **Pembagian dengan sisa / pecahan:** Generator soal pembagian (`÷`) di level SD wajib selalu menghasilkan bilangan bulat positif (bukan desimal/pecahan, dan pembagi tidak pernah `0`).
2. **Opsi jawaban kembar:** 4 pilihan ganda (`A, B, C, D`) tidak boleh pernah memiliki nilai angka yang duplikat atau bernilai negatif pada level Mudah.
3. **Timer habis bersamaan dengan klik jawaban:** Harus ada state lock per soal agar klik di detik ke-0 tidak memicu pengurangan nyawa ganda atau double-submit.
4. **Orientasi & Notch HP:** Saat layar memiliki `Screen.safeArea` lebih sempit dari `Screen.width/height` (misal HP berponi), tombol jawaban, karakter kanan, dan HUD nyawa/timer tidak boleh terpotong.
5. **Save data rusak / pertama kali main:** Jika JSON save korup atau belum ada, game harus fallback aman ke progres default (0 bintang) tanpa crash.

---

### Task 1: Setup Unity CLI, Autentikasi, Lisensi, Editor & Project Baru
- [ ] **Step 1:** Verifikasi `unity` CLI, login, lisensi Personal, dan instalasi Unity Editor `6000.3.29f1` + modul `android` (SDK/NDK/OpenJDK).
- [ ] **Step 2:** Terima Software Terms (`unity terms accept`), buat project di `c:\KULIAH\ProgramIseng\CerdasHitung`, pasang `com.unity.pipeline`, dan inisialisasi Git + `Unity.gitignore` + commit restore point awal.

### Task 2: Domain Data & Generator Soal Matematika (TDD - Pure C# + EditMode Tests)
**Files:**
- Create: `Assets/Scripts/Quiz/QuizTypes.cs`
- Create: `Assets/Scripts/Quiz/MathQuestionGenerator.cs`
- Test: `Assets/Tests/EditMode/MathQuestionGeneratorTests.cs`

- [ ] **Step 1–4:** TDD penuh (range kesulitan, pembagian bulat non-zero, pengurangan Mudah non-negatif, Campuran valid, 4 opsi unik). Commit.

### Task 3: Quiz Session State Machine & Save Service (TDD - Pure C# + EditMode Tests)
**Files:**
- Create: `Assets/Scripts/Quiz/QuizSession.cs`
- Create: `Assets/Scripts/Core/SaveDataService.cs`
- Test: `Assets/Tests/EditMode/QuizSessionTests.cs`
- Test: `Assets/Tests/EditMode/SaveDataServiceTests.cs`

- [ ] **Step 1–4:** TDD penuh (10 soal, 3 nyawa, combo, bintang 1–3, anti-double-submit, Mode Santai, corrupt JSON fallback). Commit.

### Task 4: Aset Flat Cute & Sistem Animasi 4 Karakter Alam
**Files:**
- Create: `Assets/Scripts/Visuals/NatureThemeData.cs` (`ScriptableObject`)
- Create: `Assets/Scripts/Visuals/NatureCompanionController.cs`
- Create: `Assets/Scripts/Visuals/ScreenShakeEffect.cs`
- Create: `Assets/Art/...` (Sprite 2D flat-cute: Gunung Merapi + lava, Pohon + awan petir + daun, Tornado + debu, Bukit Gempa + retakan + batu, ekspresi wajah idle/happy/angry, ubin warna-warni)

- [ ] **Step 1:** Buat sprite & prefab 4 karakter alam lengkap dengan partikel & animasi `Idle`, `HappySmile`, dan `DisasterReact`.
- [ ] **Step 2:** Verifikasi di Editor lewat `unity command` tanpa reference null. Commit.

### Task 5: Audio Manager & Efek Suara / BGM
**Files:**
- Create: `Assets/Scripts/Core/AudioManager.cs`
- Create: `Assets/Audio/...` (SFX klik, benar ceria, letusan/petir/gempa/angin saat salah, menang, kalah; BGM ceria)

- [ ] **Step 1–2:** Implementasi `AudioManager` + integrasi volume ke `SaveDataService`. Commit.

### Task 6: Scene & UI Responsive (`MainMenu`, `SelectQuiz`, `Gameplay`, `Result`)
**Files:**
- Create: `Assets/Scripts/UI/SafeAreaFitter.cs`
- Create: `Assets/Scripts/UI/MainMenuController.cs`
- Create: `Assets/Scripts/UI/QuizSelectController.cs`
- Create: `Assets/Scripts/UI/GameplayUIController.cs`
- Create: `Assets/Scripts/UI/ResultPopupController.cs`
- Create: `Assets/Scenes/MainMenu.unity`, `SelectQuiz.unity`, `Gameplay.unity`

- [ ] **Step 1–3:** Import TextMeshPro Essentials, bangun layout kiri-kanan asimetris + ubin soal warna-warni + karakter kanan reaktif + SafeAreaFitter, verifikasi PlayMode via `unity command` nol console error. Commit.

### Task 7: Polish & Persiapan Build Desktop + Android
- [ ] **Step 1–3:** Polish feel/partikel (`craft-game-floors`), setup Build Profiles Windows & Android (Landscape, IL2CPP, ARM64), full test + build uji coba + panduan Google Play Console. Commit final.
