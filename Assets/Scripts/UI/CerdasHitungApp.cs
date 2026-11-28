using System;
using System.Collections;
using CerdasHitung.Core;
using CerdasHitung.Quiz;
using CerdasHitung.Visuals;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CerdasHitung.UI
{
    public enum AppScreen
    {
        MainMenu,
        SelectQuiz,
        Gameplay
    }

    /// <summary>
    /// Root controller for Cerdas Hitung: manages screen transitions, quiz loop,
    /// reactive 4-nature character responses, audio, settings, and local save persistence.
    /// </summary>
    public sealed class CerdasHitungApp : MonoBehaviour
    {
        private SaveDataService _save;
        private AudioManager _audio;
        private QuizSession _session;

        private Canvas _canvas;
        private RectTransform _safeRoot;
        private Image _fadeOverlay;
        private ScreenShakeEffect _shakeEffect;

        // Shared Scenery Backdrop
        private Image _skyBg;
        private Image _backHill;
        private Image _groundTop;
        private Image _groundBot;

        // Screens
        private RectTransform _menuPanel;
        private TextMeshProUGUI _menuStarsText;
        private TextMeshProUGUI _menuModeText;

        private RectTransform _selectPanel;
        private readonly Button[] _opButtons = new Button[5];
        private readonly Image[] _opImages = new Image[5];
        private readonly TextMeshProUGUI[] _opStarsText = new TextMeshProUGUI[5];
        private readonly Button[] _diffButtons = new Button[3];
        private readonly Image[] _diffImages = new Image[3];
        private Image _startQuizBtnImg;
        private TextMeshProUGUI _selectStarsText;

        private RectTransform _playPanel;
        private readonly Image[] _heartImages = new Image[3];
        private TextMeshProUGUI _hudQuestionBadge;
        private TextMeshProUGUI _hudModeBadge;
        private TextMeshProUGUI _hudTimerText;
        private Image _timerFillImage;
        private TextMeshProUGUI _reactionPillText;
        private GameObject _comboBadgeObj;
        private TextMeshProUGUI _comboBadgeText;
        private readonly Image[] _questionTileBgs = new Image[5];
        private readonly TextMeshProUGUI[] _questionTileTexts = new TextMeshProUGUI[5];
        private readonly Button[] _optionButtons = new Button[4];
        private readonly Image[] _optionImages = new Image[4];
        private readonly TextMeshProUGUI[] _optionTexts = new TextMeshProUGUI[4];
        private TextMeshProUGUI _feedbackText;
        private NatureCompanionView _companionView;

        // Popups
        private RectTransform _resultPopup;
        private readonly Image[] _resultStars = new Image[3];
        private TextMeshProUGUI _resultTitle;
        private TextMeshProUGUI _resultSubtitle;
        private TextMeshProUGUI _resultScore;
        private TextMeshProUGUI _resultCorrect;
        private TextMeshProUGUI _resultCombo;

        private RectTransform _settingsPopup;
        private Slider _bgmSlider;
        private Slider _sfxSlider;
        private Toggle _relaxedToggle;
        private TextMeshProUGUI _relaxedStatusText;
        private TextMeshProUGUI _resetBtnText;
        private bool _confirmingReset;

        private RectTransform _pausePopup;

        private AppScreen _currentScreen = AppScreen.MainMenu;
        private MathOperation _selectedOp = MathOperation.Add;
        private DifficultyLevel _selectedDiff = DifficultyLevel.Easy;
        private NatureThemeKind _currentTheme = NatureThemeKind.Volcano;
        private bool _isTransitioning;
        private Coroutine _advanceCoroutine;

        public AppScreen CurrentScreen => _currentScreen;
        public QuizSession ActiveSession => _session;

        private static readonly MathOperation[] Operations =
        {
            MathOperation.Add,
            MathOperation.Subtract,
            MathOperation.Multiply,
            MathOperation.Divide,
            MathOperation.Mixed
        };

        private static readonly string[] OpSymbols = { "+", "−", "×", "÷", "±×÷" };
        private static readonly string[] OpNames = { "Tambah", "Kurang", "Kali", "Bagi", "Campuran" };

        private static readonly DifficultyLevel[] Difficulties =
        {
            DifficultyLevel.Easy,
            DifficultyLevel.Medium,
            DifficultyLevel.Hard
        };

        private static readonly string[] DiffLabels =
        {
            "Mudah (1–10)",
            "Sedang (Puluhan)",
            "Sulit (Tantangan)"
        };

        private void Awake()
        {
            if (FindFirstObjectByType<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }
            _save = new SaveDataService();
            _save.Load();
            _audio = AudioManager.EnsureInstance(_save);

            BuildUiHierarchy();
            ApplyMainMenuScenery();
            RefreshMenuLabels();
            ShowScreenImmediate(AppScreen.MainMenu);
        }

        private void Update()
        {
            HandleKeyboardShortcuts();

            if (_currentScreen != AppScreen.Gameplay || _session == null || _session.State != QuizState.Playing)
            {
                return;
            }

            if (_session.IsRelaxedMode || _session.IsQuestionLocked)
            {
                return;
            }

            AnswerResult tickResult = _session.Tick(Time.deltaTime);
            UpdateTimerHud();
            if (tickResult.WasProcessed)
            {
                OnAnswerResolved(tickResult, -1);
            }
        }

        private void HandleKeyboardShortcuts()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.escapeKey.wasPressedThisFrame)
            {
                if (_settingsPopup.gameObject.activeSelf)
                {
                    CloseSettings();
                }
                else if (_currentScreen == AppScreen.Gameplay && !_resultPopup.gameObject.activeSelf)
                {
                    TogglePause(!_pausePopup.gameObject.activeSelf);
                }
            }

            if (_currentScreen == AppScreen.Gameplay && _session != null && _session.State == QuizState.Playing && !_session.IsQuestionLocked)
            {
                if (kb.digit1Key.wasPressedThisFrame) SubmitOptionByIndex(0);
                else if (kb.digit2Key.wasPressedThisFrame) SubmitOptionByIndex(1);
                else if (kb.digit3Key.wasPressedThisFrame) SubmitOptionByIndex(2);
                else if (kb.digit4Key.wasPressedThisFrame) SubmitOptionByIndex(3);
            }
        }

        public void OpenSelectQuiz()
        {
            if (_isTransitioning) return;
            _audio.PlayClick();
            RefreshSelectScreen();
            StartCoroutine(TransitionToScreen(AppScreen.SelectQuiz));
        }

        public void BackToMainMenu()
        {
            if (_isTransitioning) return;
            _audio.PlayClick();
            RefreshMenuLabels();
            StartCoroutine(TransitionToScreen(AppScreen.MainMenu, ApplyMainMenuScenery));
        }

        public void StartNewQuiz()
        {
            if (_isTransitioning) return;
            _audio.PlayClick();
            if (_advanceCoroutine != null)
            {
                StopCoroutine(_advanceCoroutine);
                _advanceCoroutine = null;
            }

            _resultPopup.gameObject.SetActive(false);
            _pausePopup.gameObject.SetActive(false);
            _audio.SetPauseDucking(false);

            bool relaxed = _save.Load().relaxedMode;
            _session = new QuizSession(_selectedOp, _selectedDiff, relaxed);
            _session.Start();

            StartCoroutine(TransitionToScreen(AppScreen.Gameplay, RefreshGameplayQuestion));
        }

        public void SubmitOptionByIndex(int index)
        {
            if (_session == null || _session.CurrentQuestion == null || index < 0 || index >= _session.CurrentQuestion.Options.Count)
            {
                return;
            }
            int chosen = _session.CurrentQuestion.Options[index];
            AnswerResult res = _session.SubmitAnswer(chosen);
            if (res.WasProcessed)
            {
                OnAnswerResolved(res, index);
            }
        }

        private void OnAnswerResolved(AnswerResult res, int chosenIndex)
        {
            int correct = res.CorrectAnswer;
            _questionTileTexts[4].text = correct.ToString();
            _questionTileBgs[4].color = res.IsCorrect ? NaturePalette.CorrectGreen : NaturePalette.WrongRed;

            if (res.IsCorrect)
            {
                _audio.PlayCorrect(_session.Combo);
                _companionView.PlayHappySmile();
                _reactionPillText.text = GetHappyCaption(_currentTheme);
                _feedbackText.text = "Hebat! Jawaban kamu benar!";
                _feedbackText.color = NaturePalette.CorrectGreen;
                if (chosenIndex >= 0)
                {
                    StartCoroutine(Ease.PunchScale(_optionButtons[chosenIndex].transform, Vector3.one, 1.08f, 0.25f));
                }
            }
            else
            {
                _audio.PlayDisaster(MapThemeToSound(_currentTheme));
                _companionView.PlayDisasterReact();
                _reactionPillText.text = GetDisasterCaption(_currentTheme);
                _feedbackText.text = res.TimedOut
                    ? $"Waktu habis! Jawaban yang benar adalah {correct}"
                    : $"Jawaban yang benar adalah {correct}";
                _feedbackText.color = NaturePalette.WrongRed;

                for (int i = 0; i < _session.CurrentQuestion.Options.Count; i++)
                {
                    if (_session.CurrentQuestion.Options[i] == correct)
                    {
                        _optionImages[i].color = NaturePalette.CorrectGreen;
                    }
                    else if (i == chosenIndex)
                    {
                        _optionImages[i].color = NaturePalette.WrongRed;
                    }
                }
            }

            UpdateGameplayHud();
            _advanceCoroutine = StartCoroutine(WaitAndAdvance());
        }

        private IEnumerator WaitAndAdvance()
        {
            yield return new WaitForSecondsRealtime(1.1f);
            _session.AdvanceOrFinish();

            if (_session.State == QuizState.Won || _session.State == QuizState.Lost)
            {
                ShowResultPopup();
            }
            else
            {
                RefreshGameplayQuestion();
            }
        }

        private void ShowResultPopup()
        {
            bool won = _session.State == QuizState.Won;
            int stars = _session.CalculateStars();
            if (won)
            {
                _save.RecordStageResult(_selectedOp, _selectedDiff, stars, _session.Score);
                _audio.PlayVictory();
            }
            else
            {
                _audio.PlayEncourageLose();
            }

            for (int i = 0; i < 3; i++)
            {
                _resultStars[i].color = i < stars ? NaturePalette.GoldStar : NaturePalette.HeartEmpty;
            }

            _resultTitle.text = stars == 3 ? "Luar Biasa!" : won ? "Hebat! Terus Berlatih!" : "Ayo Coba Lagi!";
            _resultSubtitle.text = $"Latihan {OpNames[(int)_selectedOp]} ({GetDifficultyName(_selectedDiff)})";
            _resultScore.text = _session.Score.ToString();
            _resultCorrect.text = $"{_session.CorrectCount}/{_session.TotalQuestions}";
            _resultCombo.text = $"{_session.MaxCombo}x";

            _resultPopup.gameObject.SetActive(true);
            StartCoroutine(Ease.PunchScale(_resultPopup.GetChild(0), Vector3.one, 1.06f, 0.3f));
        }

        public void TogglePause(bool show)
        {
            if (_session == null) return;
            _audio.PlayClick();
            _session.SetPaused(show);
            _audio.SetPauseDucking(show);
            _pausePopup.gameObject.SetActive(show);
        }

        public void OpenSettings()
        {
            _audio.PlayClick();
            SaveProgressData data = _save.Load();
            _bgmSlider.SetValueWithoutNotify(data.bgmVolume);
            _sfxSlider.SetValueWithoutNotify(data.sfxVolume);
            _relaxedToggle.SetIsOnWithoutNotify(data.relaxedMode);
            _relaxedStatusText.text = data.relaxedMode ? "Mode Santai: AKTIF" : "Mode Santai: NONAKTIF";
            _confirmingReset = false;
            _resetBtnText.text = "Reset Progres";
            _settingsPopup.gameObject.SetActive(true);
        }

        public void CloseSettings()
        {
            _audio.PlayClick();
            _settingsPopup.gameObject.SetActive(false);
            RefreshMenuLabels();
        }

        private void ToggleRelaxedQuick()
        {
            _audio.PlayClick();
            bool next = !_save.Load().relaxedMode;
            _save.SetRelaxedMode(next);
            RefreshMenuLabels();
        }

        private void OnResetClicked()
        {
            _audio.PlayClick();
            if (!_confirmingReset)
            {
                _confirmingReset = true;
                _resetBtnText.text = "Yakin Hapus? Klik Lagi";
                return;
            }
            _save.ResetProgress();
            _confirmingReset = false;
            _resetBtnText.text = "Progres Terhapus!";
            RefreshMenuLabels();
            RefreshSelectScreen();
        }

        private void RefreshMenuLabels()
        {
            SaveProgressData data = _save.Load();
            _menuStarsText.text = $"Bintang: {_save.GetTotalStars()} / 45";
            _menuModeText.text = data.relaxedMode
                ? "Mode Waktu: Santai (Tanpa Timer) — klik untuk ubah"
                : "Mode Waktu: Standar (20 detik/soal) — klik untuk ubah";
        }

        private void RefreshSelectScreen()
        {
            _selectStarsText.text = $"Bintang: {_save.GetTotalStars()} / 45";

            for (int i = 0; i < 5; i++)
            {
                MathOperation op = Operations[i];
                bool active = op == _selectedOp;
                _opButtons[i].transform.localScale = active ? Vector3.one * 1.07f : Vector3.one * 0.96f;
                int opStars = _save.GetBestStars(op, DifficultyLevel.Easy)
                            + _save.GetBestStars(op, DifficultyLevel.Medium)
                            + _save.GetBestStars(op, DifficultyLevel.Hard);
                _opStarsText[i].text = $"Bintang {opStars}/9";
            }

            Color[] diffColors = { NaturePalette.EasyGreen, NaturePalette.MediumAmber, NaturePalette.HardRed };
            for (int i = 0; i < 3; i++)
            {
                bool active = Difficulties[i] == _selectedDiff;
                _diffImages[i].color = active ? diffColors[i] : NaturePalette.HeartEmpty;
                _diffButtons[i].GetComponentInChildren<TextMeshProUGUI>().color = active ? NaturePalette.White : NaturePalette.InkDark;
            }

            _startQuizBtnImg.color = NaturePalette.GetOperationColor(_selectedOp);
        }

        private void RefreshGameplayQuestion()
        {
            MathQuestion q = _session.CurrentQuestion;
            _currentTheme = (NatureThemeKind)((_session.CurrentQuestionIndex - 1) % 4);
            _companionView.SetTheme(_currentTheme);
            _reactionPillText.text = GetIdleCaption(_currentTheme);
            _feedbackText.text = string.Empty;

            Color opColor = NaturePalette.GetOperationColor(_selectedOp);
            _hudModeBadge.text = $"{OpSymbols[(int)_selectedOp]} {OpNames[(int)_selectedOp]} • {GetDifficultyName(_selectedDiff)}";
            _hudModeBadge.transform.parent.GetComponent<Image>().color = opColor;

            Color[] tileColors =
            {
                NaturePalette.OpMul,
                NaturePalette.OpSub,
                NaturePalette.OpDiv,
                NaturePalette.OpMix,
                NaturePalette.OpDiv
            };
            string[] tokens =
            {
                q.LeftOperand.ToString(),
                q.OperatorSymbol,
                q.RightOperand.ToString(),
                "=",
                "?"
            };

            for (int i = 0; i < 5; i++)
            {
                _questionTileBgs[i].color = tileColors[i];
                _questionTileTexts[i].text = tokens[i];
            }

            Color[] optColors = { NaturePalette.OpMul, NaturePalette.OpDiv, NaturePalette.OpSub, NaturePalette.OpMix };
            string[] labels = { "A", "B", "C", "D" };
            for (int i = 0; i < 4; i++)
            {
                _optionImages[i].color = optColors[i];
                _optionTexts[i].text = $"{labels[i]}.   {q.Options[i]}";
            }

            UpdateGameplayHud();
        }

        private void UpdateGameplayHud()
        {
            _hudQuestionBadge.text = $"Soal {_session.CurrentQuestionIndex}/{_session.TotalQuestions}";
            for (int i = 0; i < 3; i++)
            {
                _heartImages[i].color = i < _session.Lives ? NaturePalette.HeartRed : NaturePalette.HeartEmpty;
            }

            bool showCombo = _session.Combo >= 2;
            _comboBadgeObj.SetActive(showCombo);
            if (showCombo)
            {
                _comboBadgeText.text = $"Combo x{_session.Combo}!";
            }

            UpdateTimerHud();
        }

        private void UpdateTimerHud()
        {
            if (_session.IsRelaxedMode)
            {
                _hudTimerText.text = "Mode Santai";
                _timerFillImage.fillAmount = 1f;
            }
            else
            {
                int sec = Mathf.CeilToInt(_session.TimeRemaining);
                _hudTimerText.text = $"{sec}d";
                _timerFillImage.fillAmount = Mathf.Clamp01(_session.TimeRemaining / QuizSession.DefaultTimePerQuestion);
            }
        }

        private IEnumerator TransitionToScreen(AppScreen target, Action onHidden = null)
        {
            _isTransitioning = true;
            _fadeOverlay.gameObject.SetActive(true);
            yield return Ease.Tween(0.15f, a => _fadeOverlay.color = new Color(0.12f, 0.16f, 0.23f, a), Ease.OutCubic, true);

            onHidden?.Invoke();
            ShowScreenImmediate(target);

            yield return Ease.Tween(0.15f, a => _fadeOverlay.color = new Color(0.12f, 0.16f, 0.23f, 1f - a), Ease.OutCubic, true);
            _fadeOverlay.gameObject.SetActive(false);
            _isTransitioning = false;
        }

        private void ShowScreenImmediate(AppScreen screen)
        {
            _currentScreen = screen;
            _menuPanel.gameObject.SetActive(screen == AppScreen.MainMenu);
            _selectPanel.gameObject.SetActive(screen == AppScreen.SelectQuiz);
            _playPanel.gameObject.SetActive(screen == AppScreen.Gameplay);
            if (_companionView != null)
            {
                _companionView.gameObject.SetActive(screen == AppScreen.Gameplay);
            }
        }

        private void ApplyMainMenuScenery()
        {
            _skyBg.color = NaturePalette.TreeSky;
            _backHill.color = NaturePalette.TreeHill;
            _groundTop.color = NaturePalette.TreeGroundTop;
            _groundBot.color = NaturePalette.TreeGroundBot;
        }

        private void BuildUiHierarchy()
        {
            Sprite rounded = ProceduralSpriteFactory.GetRoundedRect(128, 26f);
            Sprite heart = ProceduralSpriteFactory.GetHeart(96);
            Sprite star = ProceduralSpriteFactory.GetStar(96);
            Sprite rainbow = ProceduralSpriteFactory.GetRainbowBar(256, 16);

            var canvasGo = new GameObject("MainCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            _canvas = canvasGo.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 10;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            // Full-bleed shakeable scenery root behind SafeArea
            RectTransform bgRoot = UiFactory.CreateStretchPanel("SceneryRoot", canvasGo.transform, Color.clear);
            _shakeEffect = bgRoot.gameObject.AddComponent<ScreenShakeEffect>();

            _skyBg = UiFactory.CreateStretchPanel("Sky", bgRoot, NaturePalette.TreeSky).GetComponent<Image>();

            RectTransform hillRt = UiFactory.CreatePanel("BackHill", bgRoot, NaturePalette.TreeHill, rounded);
            hillRt.anchorMin = new Vector2(-0.05f, 0f);
            hillRt.anchorMax = new Vector2(1.05f, 0.36f);
            hillRt.offsetMin = Vector2.zero;
            hillRt.offsetMax = Vector2.zero;
            _backHill = hillRt.GetComponent<Image>();

            RectTransform gTopRt = UiFactory.CreatePanel("GroundTop", bgRoot, NaturePalette.TreeGroundTop);
            gTopRt.anchorMin = new Vector2(0f, 0.08f);
            gTopRt.anchorMax = new Vector2(1f, 0.16f);
            gTopRt.offsetMin = Vector2.zero;
            gTopRt.offsetMax = Vector2.zero;
            _groundTop = gTopRt.GetComponent<Image>();

            RectTransform gBotRt = UiFactory.CreatePanel("GroundBot", bgRoot, NaturePalette.TreeGroundBot);
            gBotRt.anchorMin = Vector2.zero;
            gBotRt.anchorMax = new Vector2(1f, 0.085f);
            gBotRt.offsetMin = Vector2.zero;
            gBotRt.offsetMax = Vector2.zero;
            _groundBot = gBotRt.GetComponent<Image>();

            // SafeArea container for all interactive UI + right companion
            _safeRoot = UiFactory.CreateStretchPanel("SafeAreaRoot", bgRoot, Color.clear);
            _safeRoot.gameObject.AddComponent<SafeAreaFitter>();

            BuildMainMenu(rounded);
            BuildSelectQuiz(rounded);
            BuildGameplay(rounded, heart, rainbow);
            BuildResultPopup(rounded, star);
            BuildSettingsPopup(rounded);
            BuildPausePopup(rounded);

            _fadeOverlay = UiFactory.CreateStretchPanel("FadeOverlay", canvasGo.transform, Color.clear, null, true).GetComponent<Image>();
            _fadeOverlay.gameObject.SetActive(false);
        }

        private void BuildMainMenu(Sprite rounded)
        {
            _menuPanel = UiFactory.CreateStretchPanel("MainMenuPanel", _safeRoot, Color.clear);

            // Top bar
            RectTransform starPill = UiFactory.CreatePanel("StarPill", _menuPanel, NaturePalette.White, rounded);
            starPill.anchorMin = new Vector2(0f, 1f);
            starPill.anchorMax = new Vector2(0f, 1f);
            starPill.pivot = new Vector2(0f, 1f);
            starPill.anchoredPosition = new Vector2(44f, -34f);
            starPill.sizeDelta = new Vector2(280f, 64f);
            _menuStarsText = UiFactory.CreateText("Label", starPill, "Bintang: 0 / 45", 28f, NaturePalette.InkDark);
            _menuStarsText.rectTransform.anchorMin = Vector2.zero;
            _menuStarsText.rectTransform.anchorMax = Vector2.one;

            Button settingsBtn = UiFactory.CreateRoundedButton("SettingsBtn", _menuPanel, "Pengaturan", NaturePalette.White, NaturePalette.OpDivDark, NaturePalette.OpDiv, 26f, new Vector2(230f, 64f), out _, out _);
            var sRt = (RectTransform)settingsBtn.transform;
            sRt.anchorMin = new Vector2(1f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(1f, 1f);
            sRt.anchoredPosition = new Vector2(-44f, -34f);
            settingsBtn.onClick.AddListener(OpenSettings);

            // Center title card
            RectTransform titleCard = UiFactory.CreatePanel("TitleCard", _menuPanel, NaturePalette.CardSurface, rounded);
            titleCard.anchoredPosition = new Vector2(0f, 95f);
            titleCard.sizeDelta = new Vector2(920f, 260f);

            var badgeRt = UiFactory.CreatePanel("SubBadge", titleCard, NaturePalette.OpMix, rounded);
            badgeRt.anchoredPosition = new Vector2(0f, 125f);
            badgeRt.sizeDelta = new Vector2(420f, 48f);
            var badgeTxt = UiFactory.CreateText("Txt", badgeRt, "KUIS MATEMATIKA INTERAKTIF • SD", 20f, NaturePalette.White);
            badgeTxt.rectTransform.anchorMin = Vector2.zero;
            badgeTxt.rectTransform.anchorMax = Vector2.one;

            TextMeshProUGUI titleTxt = UiFactory.CreateText("GameTitle", titleCard, "CERDAS HITUNG", 78f, NaturePalette.OpSub);
            titleTxt.rectTransform.anchoredPosition = new Vector2(0f, 22f);
            titleTxt.rectTransform.sizeDelta = new Vector2(860f, 110f);

            TextMeshProUGUI subTxt = UiFactory.CreateText("Subtitle", titleCard, "Jawab soal matematika dengan tepat agar teman-teman alam tetap tersenyum!", 26f, NaturePalette.InkMuted, FontStyles.Normal);
            subTxt.rectTransform.anchoredPosition = new Vector2(0f, -62f);
            subTxt.rectTransform.sizeDelta = new Vector2(820f, 70f);

            // Play CTA
            Button playBtn = UiFactory.CreateRoundedButton("PlayBtn", _menuPanel, "▶  MULAI BERMAIN", NaturePalette.OpSub, NaturePalette.OpSubDark, NaturePalette.White, 38f, new Vector2(440f, 96f), out _, out _);
            ((RectTransform)playBtn.transform).anchoredPosition = new Vector2(0f, -135f);
            playBtn.onClick.AddListener(OpenSelectQuiz);

            // Quick Mode Pill
            Button modeBtn = UiFactory.CreateRoundedButton("ModeBtn", _menuPanel, "Mode Waktu", NaturePalette.White, NaturePalette.OpMixDark, NaturePalette.OpMix, 24f, new Vector2(680f, 58f), out _menuModeText, out _);
            var mRt = (RectTransform)modeBtn.transform;
            mRt.anchorMin = new Vector2(0.5f, 0f);
            mRt.anchorMax = new Vector2(0.5f, 0f);
            mRt.pivot = new Vector2(0.5f, 0f);
            mRt.anchoredPosition = new Vector2(0f, 38f);
            modeBtn.onClick.AddListener(ToggleRelaxedQuick);
        }

        private void BuildSelectQuiz(Sprite rounded)
        {
            _selectPanel = UiFactory.CreateStretchPanel("SelectQuizPanel", _safeRoot, Color.clear);

            // Top bar
            Button backBtn = UiFactory.CreateRoundedButton("BackBtn", _selectPanel, "◀ Kembali", NaturePalette.White, NaturePalette.OpAddDark, NaturePalette.OpAdd, 26f, new Vector2(210f, 64f), out _, out _);
            var bRt = (RectTransform)backBtn.transform;
            bRt.anchorMin = new Vector2(0f, 1f);
            bRt.anchorMax = new Vector2(0f, 1f);
            bRt.pivot = new Vector2(0f, 1f);
            bRt.anchoredPosition = new Vector2(44f, -34f);
            backBtn.onClick.AddListener(BackToMainMenu);

            RectTransform headerPill = UiFactory.CreatePanel("HeaderPill", _selectPanel, NaturePalette.White, rounded);
            headerPill.anchorMin = new Vector2(0.5f, 1f);
            headerPill.anchorMax = new Vector2(0.5f, 1f);
            headerPill.pivot = new Vector2(0.5f, 1f);
            headerPill.anchoredPosition = new Vector2(0f, -34f);
            headerPill.sizeDelta = new Vector2(520f, 64f);
            var hTxt = UiFactory.CreateText("Txt", headerPill, "PILIH LATIHAN HITUNG!", 32f, NaturePalette.InkDark);
            hTxt.rectTransform.anchorMin = Vector2.zero;
            hTxt.rectTransform.anchorMax = Vector2.one;

            RectTransform starPill = UiFactory.CreatePanel("SelectStars", _selectPanel, NaturePalette.White, rounded);
            starPill.anchorMin = new Vector2(1f, 1f);
            starPill.anchorMax = new Vector2(1f, 1f);
            starPill.pivot = new Vector2(1f, 1f);
            starPill.anchoredPosition = new Vector2(-44f, -34f);
            starPill.sizeDelta = new Vector2(260f, 64f);
            _selectStarsText = UiFactory.CreateText("Txt", starPill, "Bintang: 0 / 45", 26f, NaturePalette.InkDark);
            _selectStarsText.rectTransform.anchorMin = Vector2.zero;
            _selectStarsText.rectTransform.anchorMax = Vector2.one;

            // 5 Rainbow Operation Cards
            float spacing = 320f;
            float startX = -2f * spacing;
            for (int i = 0; i < 5; i++)
            {
                int idx = i;
                MathOperation op = Operations[i];
                Color bg = NaturePalette.GetOperationColor(op);
                Color dark = NaturePalette.GetOperationShadowColor(op);

                Button btn = UiFactory.CreateRoundedButton($"OpCard_{op}", _selectPanel, string.Empty, bg, dark, NaturePalette.White, 28f, new Vector2(280f, 340f), out _, out Image cardImg);
                ((RectTransform)btn.transform).anchoredPosition = new Vector2(startX + i * spacing, 30f);

                TextMeshProUGUI sym = UiFactory.CreateText("Symbol", btn.transform, OpSymbols[i], 86f, NaturePalette.White);
                sym.rectTransform.anchoredPosition = new Vector2(0f, 58f);
                sym.rectTransform.sizeDelta = new Vector2(240f, 110f);

                TextMeshProUGUI nm = UiFactory.CreateText("Name", btn.transform, OpNames[i], 36f, NaturePalette.White);
                nm.rectTransform.anchoredPosition = new Vector2(0f, -40f);
                nm.rectTransform.sizeDelta = new Vector2(240f, 52f);

                TextMeshProUGUI st = UiFactory.CreateText("Stars", btn.transform, "Bintang 0/9", 24f, NaturePalette.GoldStar);
                st.rectTransform.anchoredPosition = new Vector2(0f, -108f);
                st.rectTransform.sizeDelta = new Vector2(220f, 44f);

                btn.onClick.AddListener(() =>
                {
                    _audio.PlayClick();
                    _selectedOp = Operations[idx];
                    RefreshSelectScreen();
                });

                _opButtons[i] = btn;
                _opImages[i] = cardImg;
                _opStarsText[i] = st;
            }

            // Bottom Difficulty + Start Bar
            RectTransform bar = UiFactory.CreatePanel("BottomBar", _selectPanel, NaturePalette.CardSurface, rounded, true);
            bar.anchorMin = new Vector2(0.5f, 0f);
            bar.anchorMax = new Vector2(0.5f, 0f);
            bar.pivot = new Vector2(0.5f, 0f);
            bar.anchoredPosition = new Vector2(0f, 44f);
            bar.sizeDelta = new Vector2(1560f, 128f);

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                Button dBtn = UiFactory.CreateRoundedButton($"Diff_{Difficulties[i]}", bar, DiffLabels[i], NaturePalette.HeartEmpty, NaturePalette.InkMuted, NaturePalette.InkDark, 24f, new Vector2(290f, 76f), out _, out Image dImg);
                ((RectTransform)dBtn.transform).anchoredPosition = new Vector2(-560f + i * 315f, 0f);
                dBtn.onClick.AddListener(() =>
                {
                    _audio.PlayClick();
                    _selectedDiff = Difficulties[idx];
                    RefreshSelectScreen();
                });
                _diffButtons[i] = dBtn;
                _diffImages[i] = dImg;
            }

            Button startBtn = UiFactory.CreateRoundedButton("StartQuizBtn", bar, "▶  MULAI KUIS!", NaturePalette.OpAdd, NaturePalette.OpAddDark, NaturePalette.White, 32f, new Vector2(360f, 84f), out _, out _startQuizBtnImg);
            ((RectTransform)startBtn.transform).anchoredPosition = new Vector2(540f, 0f);
            startBtn.onClick.AddListener(StartNewQuiz);
        }

        private void BuildGameplay(Sprite rounded, Sprite heart, Sprite rainbow)
        {
            _playPanel = UiFactory.CreateStretchPanel("GameplayPanel", _safeRoot, Color.clear);

            // Top HUD
            Button pauseBtn = UiFactory.CreateRoundedButton("PauseBtn", _playPanel, "⏸", NaturePalette.White, NaturePalette.InkMuted, NaturePalette.InkDark, 30f, new Vector2(76f, 68f), out _, out _);
            var pRt = (RectTransform)pauseBtn.transform;
            pRt.anchorMin = new Vector2(0f, 1f);
            pRt.anchorMax = new Vector2(0f, 1f);
            pRt.pivot = new Vector2(0f, 1f);
            pRt.anchoredPosition = new Vector2(38f, -26f);
            pauseBtn.onClick.AddListener(() => TogglePause(true));

            RectTransform heartsPill = UiFactory.CreatePanel("HeartsPill", _playPanel, NaturePalette.White, rounded);
            heartsPill.anchorMin = new Vector2(0f, 1f);
            heartsPill.anchorMax = new Vector2(0f, 1f);
            heartsPill.pivot = new Vector2(0f, 1f);
            heartsPill.anchoredPosition = new Vector2(130f, -26f);
            heartsPill.sizeDelta = new Vector2(190f, 68f);
            for (int i = 0; i < 3; i++)
            {
                RectTransform h = UiFactory.CreatePanel($"Heart_{i}", heartsPill, NaturePalette.HeartRed, heart);
                h.anchoredPosition = new Vector2(-54f + i * 54f, 0f);
                h.sizeDelta = new Vector2(42f, 42f);
                _heartImages[i] = h.GetComponent<Image>();
            }

            RectTransform qBadge = UiFactory.CreatePanel("QBadge", _playPanel, NaturePalette.OpSub, rounded);
            qBadge.anchorMin = new Vector2(0f, 1f);
            qBadge.anchorMax = new Vector2(0f, 1f);
            qBadge.pivot = new Vector2(0f, 1f);
            qBadge.anchoredPosition = new Vector2(338f, -26f);
            qBadge.sizeDelta = new Vector2(210f, 68f);
            _hudQuestionBadge = UiFactory.CreateText("Txt", qBadge, "Soal 1/10", 28f, NaturePalette.White);
            _hudQuestionBadge.rectTransform.anchorMin = Vector2.zero;
            _hudQuestionBadge.rectTransform.anchorMax = Vector2.one;

            RectTransform modeBadge = UiFactory.CreatePanel("ModeBadge", _playPanel, NaturePalette.OpAdd, rounded);
            modeBadge.anchorMin = new Vector2(1f, 1f);
            modeBadge.anchorMax = new Vector2(1f, 1f);
            modeBadge.pivot = new Vector2(1f, 1f);
            modeBadge.anchoredPosition = new Vector2(-240f, -26f);
            modeBadge.sizeDelta = new Vector2(380f, 68f);
            _hudModeBadge = UiFactory.CreateText("Txt", modeBadge, "+ Tambah • Mudah", 26f, NaturePalette.White);
            _hudModeBadge.rectTransform.anchorMin = Vector2.zero;
            _hudModeBadge.rectTransform.anchorMax = Vector2.one;

            RectTransform timerPill = UiFactory.CreatePanel("TimerPill", _playPanel, NaturePalette.White, rounded);
            timerPill.anchorMin = new Vector2(1f, 1f);
            timerPill.anchorMax = new Vector2(1f, 1f);
            timerPill.pivot = new Vector2(1f, 1f);
            timerPill.anchoredPosition = new Vector2(-38f, -26f);
            timerPill.sizeDelta = new Vector2(180f, 68f);
            _hudTimerText = UiFactory.CreateText("Txt", timerPill, "20d", 28f, NaturePalette.InkDark);
            _hudTimerText.rectTransform.anchorMin = Vector2.zero;
            _hudTimerText.rectTransform.anchorMax = Vector2.one;

            // Rainbow Timer Bar
            RectTransform barBg = UiFactory.CreatePanel("TimerBarBg", _playPanel, new Color(1f, 1f, 1f, 0.7f), rounded);
            barBg.anchorMin = new Vector2(0f, 1f);
            barBg.anchorMax = new Vector2(1f, 1f);
            barBg.pivot = new Vector2(0.5f, 1f);
            barBg.offsetMin = new Vector2(38f, -124f);
            barBg.offsetMax = new Vector2(-38f, -104f);

            RectTransform barFill = UiFactory.CreateStretchPanel("TimerBarFill", barBg, NaturePalette.White, rainbow);
            _timerFillImage = barFill.GetComponent<Image>();
            _timerFillImage.type = Image.Type.Filled;
            _timerFillImage.fillMethod = Image.FillMethod.Horizontal;
            _timerFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;

            // LEFT-CENTER QUIZ ZONE (~58% width)
            RectTransform leftZone = UiFactory.CreatePanel("LeftQuizZone", _playPanel, Color.clear);
            leftZone.anchorMin = new Vector2(0f, 0f);
            leftZone.anchorMax = new Vector2(0.58f, 0.84f);
            leftZone.offsetMin = new Vector2(44f, 44f);
            leftZone.offsetMax = new Vector2(-12f, -12f);

            // Reaction Pill + Combo Badge
            RectTransform reactPill = UiFactory.CreatePanel("ReactionPill", leftZone, NaturePalette.White, rounded);
            reactPill.anchorMin = new Vector2(0f, 0.5f);
            reactPill.anchorMax = new Vector2(0f, 0.5f);
            reactPill.pivot = new Vector2(0f, 0.5f);
            reactPill.anchoredPosition = new Vector2(16f, 230f);
            reactPill.sizeDelta = new Vector2(620f, 58f);
            _reactionPillText = UiFactory.CreateText("Txt", reactPill, "Gunung Merapi memperhatikanmu!", 24f, NaturePalette.InkDark, FontStyles.Bold, TextAlignmentOptions.Left);
            _reactionPillText.rectTransform.anchorMin = Vector2.zero;
            _reactionPillText.rectTransform.anchorMax = Vector2.one;
            _reactionPillText.rectTransform.offsetMin = new Vector2(22f, 0f);
            _reactionPillText.rectTransform.offsetMax = new Vector2(-16f, 0f);

            RectTransform comboPill = UiFactory.CreatePanel("ComboBadge", leftZone, NaturePalette.MediumAmber, rounded);
            comboPill.anchorMin = new Vector2(0f, 0.5f);
            comboPill.anchorMax = new Vector2(0f, 0.5f);
            comboPill.pivot = new Vector2(0f, 0.5f);
            comboPill.anchoredPosition = new Vector2(656f, 230f);
            comboPill.sizeDelta = new Vector2(210f, 58f);
            _comboBadgeText = UiFactory.CreateText("Txt", comboPill, "Combo x2!", 25f, NaturePalette.White);
            _comboBadgeText.rectTransform.anchorMin = Vector2.zero;
            _comboBadgeText.rectTransform.anchorMax = Vector2.one;
            _comboBadgeObj = comboPill.gameObject;
            _comboBadgeObj.SetActive(false);

            // 5 Question Block Tiles
            for (int i = 0; i < 5; i++)
            {
                RectTransform tile = UiFactory.CreatePanel($"QTile_{i}", leftZone, NaturePalette.OpMul, rounded);
                tile.anchorMin = new Vector2(0f, 0.5f);
                tile.anchorMax = new Vector2(0f, 0.5f);
                tile.pivot = new Vector2(0f, 0.5f);
                tile.anchoredPosition = new Vector2(16f + i * 172f, 108f);
                tile.sizeDelta = new Vector2(150f, 130f);
                _questionTileBgs[i] = tile.GetComponent<Image>();
                _questionTileTexts[i] = UiFactory.CreateText("Txt", tile, "?", 58f, NaturePalette.White);
                _questionTileTexts[i].rectTransform.anchorMin = Vector2.zero;
                _questionTileTexts[i].rectTransform.anchorMax = Vector2.one;
            }

            // 2x2 Large Answer Option Buttons
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                int col = i % 2;
                int row = i / 2;
                Button optBtn = UiFactory.CreateRoundedButton(
                    $"Option_{i}",
                    leftZone,
                    "A. 0",
                    NaturePalette.OpMul,
                    NaturePalette.InkDark,
                    NaturePalette.White,
                    42f,
                    new Vector2(410f, 128f),
                    out _optionTexts[i],
                    out _optionImages[i]);

                var ort = (RectTransform)optBtn.transform;
                ort.anchorMin = new Vector2(0f, 0.5f);
                ort.anchorMax = new Vector2(0f, 0.5f);
                ort.pivot = new Vector2(0f, 0.5f);
                ort.anchoredPosition = new Vector2(16f + col * 438f, -68f - row * 156f);
                optBtn.onClick.AddListener(() => SubmitOptionByIndex(idx));
                _optionButtons[i] = optBtn;
            }

            _feedbackText = UiFactory.CreateText("FeedbackText", leftZone, string.Empty, 28f, NaturePalette.InkDark, FontStyles.Bold, TextAlignmentOptions.Left);
            _feedbackText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            _feedbackText.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            _feedbackText.rectTransform.pivot = new Vector2(0f, 0.5f);
            _feedbackText.rectTransform.anchoredPosition = new Vector2(16f, -316f);
            _feedbackText.rectTransform.sizeDelta = new Vector2(840f, 50f);

            // RIGHT REACTIVE NATURE COMPANION ZONE (~42% width)
            RectTransform rightZone = UiFactory.CreatePanel("RightCompanionZone", _playPanel, Color.clear);
            rightZone.anchorMin = new Vector2(0.58f, 0.08f);
            rightZone.anchorMax = new Vector2(1f, 0.82f);
            rightZone.offsetMin = Vector2.zero;
            rightZone.offsetMax = Vector2.zero;

            var charRootGo = new GameObject("CharacterRoot", typeof(RectTransform));
            charRootGo.transform.SetParent(rightZone, false);
            var charRoot = (RectTransform)charRootGo.transform;
            charRoot.sizeDelta = new Vector2(420f, 420f);
            charRoot.anchoredPosition = new Vector2(0f, -15f);

            _companionView = rightZone.gameObject.AddComponent<NatureCompanionView>();
            _companionView.Initialize(_skyBg, _backHill, _groundTop, _groundBot, charRoot, _shakeEffect);
        }

        private void BuildResultPopup(Sprite rounded, Sprite star)
        {
            _resultPopup = UiFactory.CreateStretchPanel("ResultPopup", _safeRoot, NaturePalette.OverlayScrim, null, true);

            RectTransform card = UiFactory.CreatePanel("Card", _resultPopup, NaturePalette.White, rounded, true);
            card.sizeDelta = new Vector2(780f, 580f);

            for (int i = 0; i < 3; i++)
            {
                RectTransform st = UiFactory.CreatePanel($"Star_{i}", card, NaturePalette.GoldStar, star);
                st.anchoredPosition = new Vector2(-110f + i * 110f, 200f);
                st.sizeDelta = new Vector2(86f, 86f);
                _resultStars[i] = st.GetComponent<Image>();
            }

            _resultTitle = UiFactory.CreateText("Title", card, "Luar Biasa!", 52f, NaturePalette.OpSub);
            _resultTitle.rectTransform.anchoredPosition = new Vector2(0f, 108f);
            _resultTitle.rectTransform.sizeDelta = new Vector2(700f, 70f);

            _resultSubtitle = UiFactory.CreateText("Sub", card, "Latihan Tambah (Mudah)", 26f, NaturePalette.InkMuted);
            _resultSubtitle.rectTransform.anchoredPosition = new Vector2(0f, 48f);
            _resultSubtitle.rectTransform.sizeDelta = new Vector2(700f, 45f);

            RectTransform statsBox = UiFactory.CreatePanel("StatsBox", card, NaturePalette.TornadoSky, rounded);
            statsBox.anchoredPosition = new Vector2(0f, -55f);
            statsBox.sizeDelta = new Vector2(680f, 130f);

            _resultScore = CreateStatColumn(statsBox, "Skor", -210f);
            _resultCorrect = CreateStatColumn(statsBox, "Benar", 0f);
            _resultCombo = CreateStatColumn(statsBox, "Combo Max", 210f);

            Button retryBtn = UiFactory.CreateRoundedButton("RetryBtn", card, "↻  Ulangi", NaturePalette.OpDiv, NaturePalette.OpDivDark, NaturePalette.White, 28f, new Vector2(300f, 84f), out _, out _);
            ((RectTransform)retryBtn.transform).anchoredPosition = new Vector2(-170f, -205f);
            retryBtn.onClick.AddListener(StartNewQuiz);

            Button selectBtn = UiFactory.CreateRoundedButton("SelectBtn", card, "Pilih Kuis Lain", NaturePalette.OpMul, NaturePalette.OpMulDark, NaturePalette.White, 28f, new Vector2(300f, 84f), out _, out _);
            ((RectTransform)selectBtn.transform).anchoredPosition = new Vector2(170f, -205f);
            selectBtn.onClick.AddListener(() =>
            {
                _resultPopup.gameObject.SetActive(false);
                OpenSelectQuiz();
            });

            _resultPopup.gameObject.SetActive(false);
        }

        private static TextMeshProUGUI CreateStatColumn(Transform parent, string label, float x)
        {
            TextMeshProUGUI cap = UiFactory.CreateText($"Cap_{label}", parent, label, 22f, NaturePalette.InkMuted);
            cap.rectTransform.anchoredPosition = new Vector2(x, 28f);
            cap.rectTransform.sizeDelta = new Vector2(190f, 36f);

            TextMeshProUGUI val = UiFactory.CreateText($"Val_{label}", parent, "0", 40f, NaturePalette.InkDark);
            val.rectTransform.anchoredPosition = new Vector2(x, -18f);
            val.rectTransform.sizeDelta = new Vector2(190f, 56f);
            return val;
        }

        private void BuildSettingsPopup(Sprite rounded)
        {
            _settingsPopup = UiFactory.CreateStretchPanel("SettingsPopup", _safeRoot, NaturePalette.OverlayScrim, null, true);
            RectTransform card = UiFactory.CreatePanel("Card", _settingsPopup, NaturePalette.White, rounded, true);
            card.sizeDelta = new Vector2(680f, 520f);

            TextMeshProUGUI title = UiFactory.CreateText("Title", card, "Pengaturan", 42f, NaturePalette.OpDiv);
            title.rectTransform.anchoredPosition = new Vector2(0f, 195f);
            title.rectTransform.sizeDelta = new Vector2(600f, 60f);

            TextMeshProUGUI bgmLbl = UiFactory.CreateText("BgmLbl", card, "Musik (BGM)", 26f, NaturePalette.InkDark, FontStyles.Bold, TextAlignmentOptions.Left);
            bgmLbl.rectTransform.anchoredPosition = new Vector2(-170f, 105f);
            bgmLbl.rectTransform.sizeDelta = new Vector2(240f, 45f);
            _bgmSlider = UiFactory.CreateSlider("BgmSlider", card, NaturePalette.OpMul, new Vector2(300f, 44f));
            ((RectTransform)_bgmSlider.transform).anchoredPosition = new Vector2(130f, 105f);
            _bgmSlider.onValueChanged.AddListener(v =>
            {
                _audio.SetVolumes(v, _sfxSlider.value);
                _save.SetAudioSettings(v, _sfxSlider.value);
            });

            TextMeshProUGUI sfxLbl = UiFactory.CreateText("SfxLbl", card, "Efek Suara (SFX)", 26f, NaturePalette.InkDark, FontStyles.Bold, TextAlignmentOptions.Left);
            sfxLbl.rectTransform.anchoredPosition = new Vector2(-170f, 30f);
            sfxLbl.rectTransform.sizeDelta = new Vector2(240f, 45f);
            _sfxSlider = UiFactory.CreateSlider("SfxSlider", card, NaturePalette.OpSub, new Vector2(300f, 44f));
            ((RectTransform)_sfxSlider.transform).anchoredPosition = new Vector2(130f, 30f);
            _sfxSlider.onValueChanged.AddListener(v =>
            {
                _audio.SetVolumes(_bgmSlider.value, v);
                _save.SetAudioSettings(_bgmSlider.value, v);
            });

            // Mode Santai toggle button row
            var toggleGo = new GameObject("RelaxedToggle", typeof(RectTransform), typeof(Toggle));
            toggleGo.transform.SetParent(card, false);
            var tRt = (RectTransform)toggleGo.transform;
            tRt.anchoredPosition = new Vector2(0f, -55f);
            tRt.sizeDelta = new Vector2(580f, 64f);
            RectTransform tBg = UiFactory.CreateStretchPanel("Bg", toggleGo.transform, NaturePalette.TornadoSky, rounded, true);
            _relaxedStatusText = UiFactory.CreateText("Txt", tBg, "Mode Santai: NONAKTIF", 26f, NaturePalette.InkDark);
            _relaxedStatusText.rectTransform.anchorMin = Vector2.zero;
            _relaxedStatusText.rectTransform.anchorMax = Vector2.one;
            _relaxedToggle = toggleGo.GetComponent<Toggle>();
            _relaxedToggle.targetGraphic = tBg.GetComponent<Image>();
            _relaxedToggle.onValueChanged.AddListener(isOn =>
            {
                _audio.PlayClick();
                _save.SetRelaxedMode(isOn);
                _relaxedStatusText.text = isOn ? "Mode Santai: AKTIF" : "Mode Santai: NONAKTIF";
            });

            Button resetBtn = UiFactory.CreateRoundedButton("ResetBtn", card, "Reset Progres", NaturePalette.OpAdd, NaturePalette.OpAddDark, NaturePalette.White, 24f, new Vector2(260f, 70f), out _resetBtnText, out _);
            ((RectTransform)resetBtn.transform).anchoredPosition = new Vector2(-150f, -175f);
            resetBtn.onClick.AddListener(OnResetClicked);

            Button closeBtn = UiFactory.CreateRoundedButton("CloseBtn", card, "Simpan", NaturePalette.OpMul, NaturePalette.OpMulDark, NaturePalette.White, 26f, new Vector2(240f, 70f), out _, out _);
            ((RectTransform)closeBtn.transform).anchoredPosition = new Vector2(160f, -175f);
            closeBtn.onClick.AddListener(CloseSettings);

            _settingsPopup.gameObject.SetActive(false);
        }

        private void BuildPausePopup(Sprite rounded)
        {
            _pausePopup = UiFactory.CreateStretchPanel("PausePopup", _safeRoot, NaturePalette.OverlayScrim, null, true);
            RectTransform card = UiFactory.CreatePanel("Card", _pausePopup, NaturePalette.White, rounded, true);
            card.sizeDelta = new Vector2(520f, 460f);

            TextMeshProUGUI title = UiFactory.CreateText("Title", card, "Game Dijeda", 42f, NaturePalette.OpMix);
            title.rectTransform.anchoredPosition = new Vector2(0f, 155f);
            title.rectTransform.sizeDelta = new Vector2(460f, 60f);

            Button resumeBtn = UiFactory.CreateRoundedButton("ResumeBtn", card, "▶  Lanjutkan", NaturePalette.OpMul, NaturePalette.OpMulDark, NaturePalette.White, 28f, new Vector2(360f, 76f), out _, out _);
            ((RectTransform)resumeBtn.transform).anchoredPosition = new Vector2(0f, 55f);
            resumeBtn.onClick.AddListener(() => TogglePause(false));

            Button restartBtn = UiFactory.CreateRoundedButton("RestartBtn", card, "↻  Ulangi Stage", NaturePalette.OpDiv, NaturePalette.OpDivDark, NaturePalette.White, 28f, new Vector2(360f, 76f), out _, out _);
            ((RectTransform)restartBtn.transform).anchoredPosition = new Vector2(0f, -45f);
            restartBtn.onClick.AddListener(StartNewQuiz);

            Button exitBtn = UiFactory.CreateRoundedButton("ExitBtn", card, "◀  Pilih Kuis Lain", NaturePalette.OpSub, NaturePalette.OpSubDark, NaturePalette.White, 28f, new Vector2(360f, 76f), out _, out _);
            ((RectTransform)exitBtn.transform).anchoredPosition = new Vector2(0f, -145f);
            exitBtn.onClick.AddListener(() =>
            {
                _pausePopup.gameObject.SetActive(false);
                _audio.SetPauseDucking(false);
                OpenSelectQuiz();
            });

            _pausePopup.gameObject.SetActive(false);
        }

        private static string GetDifficultyName(DifficultyLevel diff)
        {
            switch (diff)
            {
                case DifficultyLevel.Easy: return "Mudah";
                case DifficultyLevel.Medium: return "Sedang";
                case DifficultyLevel.Hard: return "Sulit";
                default: return "Mudah";
            }
        }

        private static DisasterSoundType MapThemeToSound(NatureThemeKind theme)
        {
            switch (theme)
            {
                case NatureThemeKind.Volcano: return DisasterSoundType.Volcano;
                case NatureThemeKind.StormTree: return DisasterSoundType.Lightning;
                case NatureThemeKind.Tornado: return DisasterSoundType.Tornado;
                case NatureThemeKind.Earthquake: return DisasterSoundType.Quake;
                default: return DisasterSoundType.Volcano;
            }
        }

        private static string GetIdleCaption(NatureThemeKind theme)
        {
            switch (theme)
            {
                case NatureThemeKind.Volcano: return "Gunung Merapi memperhatikanmu!";
                case NatureThemeKind.StormTree: return "Si Pohon siap menyemangatimu!";
                case NatureThemeKind.Tornado: return "Awan Tornado sedang tenang...";
                case NatureThemeKind.Earthquake: return "Bukit Hijau berdiri dengan tenang.";
                default: return string.Empty;
            }
        }

        private static string GetHappyCaption(NatureThemeKind theme)
        {
            switch (theme)
            {
                case NatureThemeKind.Volcano: return "Gunung Merapi tersenyum bangga!";
                case NatureThemeKind.StormTree: return "Si Pohon tersenyum cerah!";
                case NatureThemeKind.Tornado: return "Awan tersenyum gembira!";
                case NatureThemeKind.Earthquake: return "Bukit Hijau tersenyum bahagia!";
                default: return string.Empty;
            }
        }

        private static string GetDisasterCaption(NatureThemeKind theme)
        {
            switch (theme)
            {
                case NatureThemeKind.Volcano: return "Waduuh! Gunung Merapi meletus! Nyawa -1";
                case NatureThemeKind.StormTree: return "Jederr! Petir menyambar pohon! Nyawa -1";
                case NatureThemeKind.Tornado: return "Wuuush! Tornado berputar kencang! Nyawa -1";
                case NatureThemeKind.Earthquake: return "Duk-duk! Gempa bumi mengguncang! Nyawa -1";
                default: return string.Empty;
            }
        }
    }
}
