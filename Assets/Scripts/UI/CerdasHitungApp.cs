using System;
using System.Collections;
using CerdasHitung.Core;
using CerdasHitung.Quiz;
using CerdasHitung.Visuals;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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

    public sealed class CerdasHitungApp : MonoBehaviour
    {
        private SaveDataService _save;
        private AudioManager _audio;
        private QuizSession _session;

        private Canvas _canvas;
        private RectTransform _safeRoot;
        private UnityEngine.UI.Image _fadeOverlay;
        private ScreenShakeEffect _shakeEffect;

        private UnityEngine.UI.Image _skyBg;
        private UnityEngine.UI.Image _backHill;
        private UnityEngine.UI.Image _groundTop;
        private UnityEngine.UI.Image _groundBot;

        private RectTransform _menuPanel;
        private UnityEngine.UI.Button _menuPlayBtn;
        private TextMeshProUGUI _menuStarsText;
        private TextMeshProUGUI _menuModeText;

        private RectTransform _selectPanel;
        private readonly UnityEngine.UI.Button[] _opButtons = new UnityEngine.UI.Button[5];
        private readonly TextMeshProUGUI[] _opStarsText = new TextMeshProUGUI[5];
        private readonly UnityEngine.UI.Button[] _diffButtons = new UnityEngine.UI.Button[3];
        private readonly UnityEngine.UI.Image[] _diffImages = new UnityEngine.UI.Image[3];
        private UnityEngine.UI.Button _startQuizBtn;
        private UnityEngine.UI.Image _startQuizBtnImg;
        private TextMeshProUGUI _selectStarsText;

        private RectTransform _playPanel;
        private readonly UnityEngine.UI.Image[] _heartImages = new UnityEngine.UI.Image[3];
        private TextMeshProUGUI _hudQuestionBadge;
        private TextMeshProUGUI _hudModeBadge;
        private TextMeshProUGUI _hudTimerText;
        private UnityEngine.UI.Image _timerFillImage;
        private TextMeshProUGUI _reactionPillText;
        private GameObject _comboBadgeObj;
        private TextMeshProUGUI _comboBadgeText;
        private readonly UnityEngine.UI.Image[] _questionTileBgs = new UnityEngine.UI.Image[5];
        private readonly TextMeshProUGUI[] _questionTileTexts = new TextMeshProUGUI[5];
        private readonly UnityEngine.UI.Button[] _optionButtons = new UnityEngine.UI.Button[4];
        private readonly UnityEngine.UI.Image[] _optionImages = new UnityEngine.UI.Image[4];
        private readonly TextMeshProUGUI[] _optionTexts = new TextMeshProUGUI[4];
        private TextMeshProUGUI _feedbackText;
        private NatureCompanionView _companionView;

        private RectTransform _resultPopup;
        private UnityEngine.UI.Button _resultSelectBtn;
        private readonly UnityEngine.UI.Image[] _resultStars = new UnityEngine.UI.Image[3];
        private TextMeshProUGUI _resultTitle;
        private TextMeshProUGUI _resultSubtitle;
        private TextMeshProUGUI _resultScore;
        private TextMeshProUGUI _resultCorrect;
        private TextMeshProUGUI _resultCombo;

        private RectTransform _settingsPopup;
        private UnityEngine.UI.Button _settingsCloseBtn;
        private UnityEngine.UI.Slider _bgmSlider;
        private UnityEngine.UI.Slider _sfxSlider;
        private UnityEngine.UI.Toggle _relaxedToggle;
        private TextMeshProUGUI _relaxedStatusText;
        private TextMeshProUGUI _resetBtnText;
        private bool _confirmingReset;

        private RectTransform _pausePopup;
        private UnityEngine.UI.Button _pauseResumeBtn;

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
            "Mudah (1-10)",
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
                else if (_resultPopup.gameObject.activeSelf)
                {
                    _resultPopup.gameObject.SetActive(false);
                    OpenSelectQuiz();
                }
                else if (_currentScreen == AppScreen.SelectQuiz)
                {
                    BackToMainMenu();
                }
                else if (_currentScreen == AppScreen.Gameplay)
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
            SetKeyboardFocus(_resultSelectBtn);
            StartCoroutine(Ease.PunchScale(_resultPopup.GetChild(0), Vector3.one, 1.06f, 0.3f));
        }

        public void TogglePause(bool show)
        {
            if (_session == null) return;
            _audio.PlayClick();
            _session.SetPaused(show);
            _audio.SetPauseDucking(show);
            _pausePopup.gameObject.SetActive(show);
            SetKeyboardFocus(show ? _pauseResumeBtn : _optionButtons[0]);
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
            SetKeyboardFocus(_settingsCloseBtn);
        }

        public void CloseSettings()
        {
            _audio.PlayClick();
            _settingsPopup.gameObject.SetActive(false);
            RefreshMenuLabels();
            SetKeyboardFocus(_currentScreen == AppScreen.MainMenu ? _menuPlayBtn : _startQuizBtn);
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
            // Confirm reset in two taps so kids do not wipe progress by accident.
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
                ? "Mode Waktu: Santai (Tanpa Timer) - ketuk untuk ubah"
                : "Mode Waktu: Standar (20 detik/soal) - ketuk untuk ubah";
        }

        private void RefreshSelectScreen()
        {
            _selectStarsText.text = $"Bintang: {_save.GetTotalStars()} / 45";

            for (int i = 0; i < 5; i++)
            {
                MathOperation op = Operations[i];
                bool active = op == _selectedOp;
                _opButtons[i].transform.localScale = active ? Vector3.one * 1.05f : Vector3.one * 0.96f;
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
            _hudModeBadge.text = $"{OpSymbols[(int)_selectedOp]} {OpNames[(int)_selectedOp]} ({GetDifficultyName(_selectedDiff)})";
            _hudModeBadge.transform.parent.GetComponent<UnityEngine.UI.Image>().color = opColor;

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

            Canvas.ForceUpdateCanvases();
            switch (screen)
            {
                case AppScreen.MainMenu: SetKeyboardFocus(_menuPlayBtn); break;
                case AppScreen.SelectQuiz: SetKeyboardFocus(_startQuizBtn); break;
                case AppScreen.Gameplay: SetKeyboardFocus(_optionButtons[0]); break;
            }
        }

        private static void SetKeyboardFocus(Selectable target)
        {
            if (target != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(target.gameObject);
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
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                _canvas.renderMode = RenderMode.ScreenSpaceCamera;
                _canvas.worldCamera = mainCam;
                _canvas.planeDistance = 5f;
            }
            else
            {
                _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            _canvas.sortingOrder = 10;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform bgRoot = UiFactory.CreateStretchPanel("SceneryRoot", canvasGo.transform, Color.clear);
            _shakeEffect = bgRoot.gameObject.AddComponent<ScreenShakeEffect>();

            _skyBg = UiFactory.CreateStretchPanel("Sky", bgRoot, NaturePalette.TreeSky).GetComponent<UnityEngine.UI.Image>();

            RectTransform hillRt = UiFactory.CreatePanel("BackHill", bgRoot, NaturePalette.TreeHill, rounded);
            hillRt.anchorMin = new Vector2(-0.05f, 0f);
            hillRt.anchorMax = new Vector2(1.05f, 0.36f);
            hillRt.offsetMin = Vector2.zero;
            hillRt.offsetMax = Vector2.zero;
            _backHill = hillRt.GetComponent<UnityEngine.UI.Image>();

            RectTransform gTopRt = UiFactory.CreatePanel("GroundTop", bgRoot, NaturePalette.TreeGroundTop);
            gTopRt.anchorMin = new Vector2(0f, 0.08f);
            gTopRt.anchorMax = new Vector2(1f, 0.16f);
            gTopRt.offsetMin = Vector2.zero;
            gTopRt.offsetMax = Vector2.zero;
            _groundTop = gTopRt.GetComponent<UnityEngine.UI.Image>();

            RectTransform gBotRt = UiFactory.CreatePanel("GroundBot", bgRoot, NaturePalette.TreeGroundBot);
            gBotRt.anchorMin = Vector2.zero;
            gBotRt.anchorMax = new Vector2(1f, 0.085f);
            gBotRt.offsetMin = Vector2.zero;
            gBotRt.offsetMax = Vector2.zero;
            _groundBot = gBotRt.GetComponent<UnityEngine.UI.Image>();

            _safeRoot = UiFactory.CreateStretchPanel("SafeAreaRoot", bgRoot, Color.clear);
            _safeRoot.gameObject.AddComponent<SafeAreaFitter>();

            BuildMainMenu(rounded);
            BuildSelectQuiz(rounded);
            BuildGameplay(rounded, heart, rainbow);
            BuildResultPopup(rounded, star);
            BuildSettingsPopup(rounded);
            BuildPausePopup(rounded);

            _fadeOverlay = UiFactory.CreateStretchPanel("FadeOverlay", canvasGo.transform, Color.clear, null, true).GetComponent<UnityEngine.UI.Image>();
            _fadeOverlay.gameObject.SetActive(false);
        }

        private void BuildMainMenu(Sprite rounded)
        {
            _menuPanel = UiFactory.CreateStretchPanel("MainMenuPanel", _safeRoot, Color.clear);

            RectTransform starPill = UiFactory.CreatePanel("StarPill", _menuPanel, NaturePalette.White, rounded);
            starPill.anchorMin = new Vector2(0f, 1f);
            starPill.anchorMax = new Vector2(0f, 1f);
            starPill.pivot = new Vector2(0f, 1f);
            starPill.anchoredPosition = new Vector2(44f, -34f);
            starPill.sizeDelta = new Vector2(280f, 64f);
            _menuStarsText = UiFactory.CreateText("Label", starPill, "Bintang: 0 / 45", 28f, NaturePalette.InkDark);
            _menuStarsText.rectTransform.anchorMin = Vector2.zero;
            _menuStarsText.rectTransform.anchorMax = Vector2.one;

            UnityEngine.UI.Button settingsBtn = UiFactory.CreateRoundedButton("SettingsBtn", _menuPanel, "Pengaturan", NaturePalette.White, NaturePalette.OpDivDark, NaturePalette.OpDiv, 26f, new Vector2(230f, 64f), out _, out _);
            var sRt = (RectTransform)settingsBtn.transform;
            sRt.anchorMin = new Vector2(1f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(1f, 1f);
            sRt.anchoredPosition = new Vector2(-44f, -34f);
            settingsBtn.onClick.AddListener(OpenSettings);

            RectTransform titleCard = UiFactory.CreatePanel("TitleCard", _menuPanel, NaturePalette.CardSurface, rounded);
            titleCard.anchoredPosition = new Vector2(0f, 95f);
            titleCard.sizeDelta = new Vector2(900f, 240f);

            TextMeshProUGUI titleTxt = UiFactory.CreateText("GameTitle", titleCard, "CERDAS HITUNG", 82f, NaturePalette.OpSub);
            titleTxt.rectTransform.anchoredPosition = new Vector2(0f, 36f);
            titleTxt.rectTransform.sizeDelta = new Vector2(840f, 110f);

            TextMeshProUGUI subTxt = UiFactory.CreateText("Subtitle", titleCard, "Kuis Matematika Interaktif SD: jawab tepat agar teman alam tetap tersenyum!", 26f, NaturePalette.InkMuted, FontStyles.Normal);
            subTxt.rectTransform.anchoredPosition = new Vector2(0f, -54f);
            subTxt.rectTransform.sizeDelta = new Vector2(800f, 70f);

            _menuPlayBtn = UiFactory.CreateRoundedButton("PlayBtn", _menuPanel, "MULAI BERMAIN", NaturePalette.OpSub, NaturePalette.OpSubDark, NaturePalette.White, 38f, new Vector2(440f, 96f), out _, out _);
            ((RectTransform)_menuPlayBtn.transform).anchoredPosition = new Vector2(0f, -135f);
            _menuPlayBtn.onClick.AddListener(OpenSelectQuiz);

            UnityEngine.UI.Button modeBtn = UiFactory.CreateRoundedButton("ModeBtn", _menuPanel, "Mode Waktu", NaturePalette.White, NaturePalette.OpMixDark, NaturePalette.OpMix, 24f, new Vector2(680f, 58f), out _menuModeText, out _);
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

            UnityEngine.UI.Button backBtn = UiFactory.CreateRoundedButton("BackBtn", _selectPanel, "Kembali", NaturePalette.White, NaturePalette.OpAddDark, NaturePalette.OpAdd, 26f, new Vector2(210f, 64f), out _, out _);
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

            // Responsive HorizontalLayoutGroup so 5 operation cards never clip across aspect ratios.
            RectTransform cardsRow = UiFactory.CreatePanel("OpCardsRow", _selectPanel, Color.clear);
            cardsRow.anchorMin = new Vector2(0.04f, 0.27f);
            cardsRow.anchorMax = new Vector2(0.96f, 0.78f);
            cardsRow.offsetMin = Vector2.zero;
            cardsRow.offsetMax = Vector2.zero;
            HorizontalLayoutGroup cardsLayout = cardsRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            cardsLayout.padding = new RectOffset(12, 12, 12, 12);
            cardsLayout.spacing = 24f;
            cardsLayout.childAlignment = TextAnchor.MiddleCenter;
            cardsLayout.childControlWidth = true;
            cardsLayout.childControlHeight = true;
            cardsLayout.childForceExpandWidth = true;
            cardsLayout.childForceExpandHeight = true;

            for (int i = 0; i < 5; i++)
            {
                int idx = i;
                MathOperation op = Operations[i];
                Color bg = NaturePalette.GetOperationColor(op);
                Color dark = NaturePalette.GetOperationShadowColor(op);

                UnityEngine.UI.Button btn = UiFactory.CreateRoundedButton($"OpCard_{op}", cardsRow, string.Empty, bg, dark, NaturePalette.White, 28f, new Vector2(260f, 340f), out _, out _);
                LayoutElement le = btn.gameObject.AddComponent<LayoutElement>();
                le.minWidth = 140f;
                le.preferredWidth = 280f;
                le.flexibleWidth = 1f;

                TextMeshProUGUI sym = UiFactory.CreateText("Symbol", btn.transform, OpSymbols[i], 82f, NaturePalette.White);
                sym.rectTransform.anchorMin = new Vector2(0.05f, 0.45f);
                sym.rectTransform.anchorMax = new Vector2(0.95f, 0.88f);
                sym.rectTransform.offsetMin = Vector2.zero;
                sym.rectTransform.offsetMax = Vector2.zero;

                TextMeshProUGUI nm = UiFactory.CreateText("Name", btn.transform, OpNames[i], 34f, NaturePalette.White);
                nm.rectTransform.anchorMin = new Vector2(0.05f, 0.25f);
                nm.rectTransform.anchorMax = new Vector2(0.95f, 0.46f);
                nm.rectTransform.offsetMin = Vector2.zero;
                nm.rectTransform.offsetMax = Vector2.zero;

                TextMeshProUGUI st = UiFactory.CreateText("Stars", btn.transform, "Bintang 0/9", 24f, NaturePalette.GoldStar);
                st.rectTransform.anchorMin = new Vector2(0.05f, 0.06f);
                st.rectTransform.anchorMax = new Vector2(0.95f, 0.24f);
                st.rectTransform.offsetMin = Vector2.zero;
                st.rectTransform.offsetMax = Vector2.zero;

                btn.onClick.AddListener(() =>
                {
                    _audio.PlayClick();
                    _selectedOp = Operations[idx];
                    RefreshSelectScreen();
                });

                _opButtons[i] = btn;
                _opStarsText[i] = st;
            }

            RectTransform bar = UiFactory.CreatePanel("BottomBar", _selectPanel, NaturePalette.CardSurface, rounded, true);
            bar.anchorMin = new Vector2(0.04f, 0.04f);
            bar.anchorMax = new Vector2(0.96f, 0.19f);
            bar.offsetMin = Vector2.zero;
            bar.offsetMax = Vector2.zero;
            HorizontalLayoutGroup barLayout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            barLayout.padding = new RectOffset(24, 24, 18, 18);
            barLayout.spacing = 18f;
            barLayout.childAlignment = TextAnchor.MiddleCenter;
            barLayout.childControlWidth = true;
            barLayout.childControlHeight = true;
            barLayout.childForceExpandWidth = true;
            barLayout.childForceExpandHeight = true;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                UnityEngine.UI.Button dBtn = UiFactory.CreateRoundedButton($"Diff_{Difficulties[i]}", bar, DiffLabels[i], NaturePalette.HeartEmpty, NaturePalette.InkMuted, NaturePalette.InkDark, 24f, new Vector2(260f, 76f), out _, out UnityEngine.UI.Image dImg);
                LayoutElement dle = dBtn.gameObject.AddComponent<LayoutElement>();
                dle.minWidth = 140f;
                dle.flexibleWidth = 1f;
                dBtn.onClick.AddListener(() =>
                {
                    _audio.PlayClick();
                    _selectedDiff = Difficulties[idx];
                    RefreshSelectScreen();
                });
                _diffButtons[i] = dBtn;
                _diffImages[i] = dImg;
            }

            _startQuizBtn = UiFactory.CreateRoundedButton("StartQuizBtn", bar, "MULAI KUIS!", NaturePalette.OpAdd, NaturePalette.OpAddDark, NaturePalette.White, 32f, new Vector2(340f, 84f), out _, out _startQuizBtnImg);
            LayoutElement startLe = _startQuizBtn.gameObject.AddComponent<LayoutElement>();
            startLe.minWidth = 180f;
            startLe.flexibleWidth = 1.35f;
            _startQuizBtn.onClick.AddListener(StartNewQuiz);
        }

        private void BuildGameplay(Sprite rounded, Sprite heart, Sprite rainbow)
        {
            _playPanel = UiFactory.CreateStretchPanel("GameplayPanel", _safeRoot, Color.clear);

            UnityEngine.UI.Button pauseBtn = UiFactory.CreateRoundedButton("PauseBtn", _playPanel, "||", NaturePalette.White, NaturePalette.InkMuted, NaturePalette.InkDark, 30f, new Vector2(76f, 68f), out _, out _);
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
                _heartImages[i] = h.GetComponent<UnityEngine.UI.Image>();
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
            _hudModeBadge = UiFactory.CreateText("Txt", modeBadge, "+ Tambah (Mudah)", 26f, NaturePalette.White);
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

            RectTransform barBg = UiFactory.CreatePanel("TimerBarBg", _playPanel, new Color(1f, 1f, 1f, 0.7f), rounded);
            barBg.anchorMin = new Vector2(0f, 1f);
            barBg.anchorMax = new Vector2(1f, 1f);
            barBg.pivot = new Vector2(0.5f, 1f);
            barBg.offsetMin = new Vector2(38f, -124f);
            barBg.offsetMax = new Vector2(-38f, -104f);

            RectTransform barFill = UiFactory.CreateStretchPanel("TimerBarFill", barBg, NaturePalette.White, rainbow);
            _timerFillImage = barFill.GetComponent<UnityEngine.UI.Image>();
            _timerFillImage.type = UnityEngine.UI.Image.Type.Filled;
            _timerFillImage.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            _timerFillImage.fillOrigin = (int)UnityEngine.UI.Image.OriginHorizontal.Left;

            // Left-center quiz zone uses auto-layout so tiles and 2x2 options never spill into the companion zone.
            RectTransform leftZone = UiFactory.CreatePanel("LeftQuizZone", _playPanel, Color.clear);
            leftZone.anchorMin = new Vector2(0f, 0.03f);
            leftZone.anchorMax = new Vector2(0.58f, 0.84f);
            leftZone.offsetMin = new Vector2(38f, 16f);
            leftZone.offsetMax = new Vector2(-12f, -8f);
            VerticalLayoutGroup leftLayout = leftZone.gameObject.AddComponent<VerticalLayoutGroup>();
            leftLayout.padding = new RectOffset(8, 8, 8, 8);
            leftLayout.spacing = 20f;
            leftLayout.childAlignment = TextAnchor.MiddleLeft;
            leftLayout.childControlWidth = true;
            leftLayout.childControlHeight = true;
            leftLayout.childForceExpandWidth = true;
            leftLayout.childForceExpandHeight = false;

            RectTransform statusRow = UiFactory.CreatePanel("StatusRow", leftZone, Color.clear);
            LayoutElement statusLe = statusRow.gameObject.AddComponent<LayoutElement>();
            statusLe.preferredHeight = 58f;
            HorizontalLayoutGroup statusLayout = statusRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            statusLayout.spacing = 16f;
            statusLayout.childControlWidth = true;
            statusLayout.childControlHeight = true;
            statusLayout.childForceExpandWidth = false;
            statusLayout.childForceExpandHeight = true;

            RectTransform reactPill = UiFactory.CreatePanel("ReactionPill", statusRow, NaturePalette.White, rounded);
            LayoutElement reactLe = reactPill.gameObject.AddComponent<LayoutElement>();
            reactLe.flexibleWidth = 1f;
            reactLe.minWidth = 240f;
            _reactionPillText = UiFactory.CreateText("Txt", reactPill, "Gunung Merapi memperhatikanmu!", 24f, NaturePalette.InkDark, FontStyles.Bold, TextAlignmentOptions.Left);
            _reactionPillText.rectTransform.anchorMin = Vector2.zero;
            _reactionPillText.rectTransform.anchorMax = Vector2.one;
            _reactionPillText.rectTransform.offsetMin = new Vector2(22f, 0f);
            _reactionPillText.rectTransform.offsetMax = new Vector2(-16f, 0f);

            RectTransform comboPill = UiFactory.CreatePanel("ComboBadge", statusRow, NaturePalette.MediumAmber, rounded);
            LayoutElement comboLe = comboPill.gameObject.AddComponent<LayoutElement>();
            comboLe.minWidth = 180f;
            comboLe.preferredWidth = 200f;
            _comboBadgeText = UiFactory.CreateText("Txt", comboPill, "Combo x2!", 25f, NaturePalette.White);
            _comboBadgeText.rectTransform.anchorMin = Vector2.zero;
            _comboBadgeText.rectTransform.anchorMax = Vector2.one;
            _comboBadgeObj = comboPill.gameObject;
            _comboBadgeObj.SetActive(false);

            RectTransform tilesRow = UiFactory.CreatePanel("QuestionTilesRow", leftZone, Color.clear);
            LayoutElement tilesLe = tilesRow.gameObject.AddComponent<LayoutElement>();
            tilesLe.preferredHeight = 132f;
            HorizontalLayoutGroup tilesLayout = tilesRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            tilesLayout.spacing = 16f;
            tilesLayout.childControlWidth = true;
            tilesLayout.childControlHeight = true;
            tilesLayout.childForceExpandWidth = true;
            tilesLayout.childForceExpandHeight = true;

            for (int i = 0; i < 5; i++)
            {
                RectTransform tile = UiFactory.CreatePanel($"QTile_{i}", tilesRow, NaturePalette.OpMul, rounded);
                LayoutElement tileLe = tile.gameObject.AddComponent<LayoutElement>();
                tileLe.minWidth = 72f;
                tileLe.flexibleWidth = 1f;
                _questionTileBgs[i] = tile.GetComponent<UnityEngine.UI.Image>();
                _questionTileTexts[i] = UiFactory.CreateText("Txt", tile, "?", 58f, NaturePalette.White);
                _questionTileTexts[i].rectTransform.anchorMin = Vector2.zero;
                _questionTileTexts[i].rectTransform.anchorMax = Vector2.one;
            }

            RectTransform optionsGrid = UiFactory.CreatePanel("OptionsGrid", leftZone, Color.clear);
            LayoutElement gridLe = optionsGrid.gameObject.AddComponent<LayoutElement>();
            gridLe.preferredHeight = 280f;
            VerticalLayoutGroup gridLayout = optionsGrid.gameObject.AddComponent<VerticalLayoutGroup>();
            gridLayout.spacing = 18f;
            gridLayout.childControlWidth = true;
            gridLayout.childControlHeight = true;
            gridLayout.childForceExpandWidth = true;
            gridLayout.childForceExpandHeight = true;

            for (int row = 0; row < 2; row++)
            {
                RectTransform rowPanel = UiFactory.CreatePanel($"OptionsRow_{row}", optionsGrid, Color.clear);
                HorizontalLayoutGroup rowLayout = rowPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
                rowLayout.spacing = 22f;
                rowLayout.childControlWidth = true;
                rowLayout.childControlHeight = true;
                rowLayout.childForceExpandWidth = true;
                rowLayout.childForceExpandHeight = true;

                for (int col = 0; col < 2; col++)
                {
                    int idx = row * 2 + col;
                    UnityEngine.UI.Button optBtn = UiFactory.CreateRoundedButton(
                        $"Option_{idx}",
                        rowPanel,
                        "A. 0",
                        NaturePalette.OpMul,
                        NaturePalette.InkDark,
                        NaturePalette.White,
                        42f,
                        new Vector2(360f, 128f),
                        out _optionTexts[idx],
                        out _optionImages[idx]);
                    LayoutElement optLe = optBtn.gameObject.AddComponent<LayoutElement>();
                    optLe.minWidth = 140f;
                    optLe.flexibleWidth = 1f;
                    optBtn.onClick.AddListener(() => SubmitOptionByIndex(idx));
                    _optionButtons[idx] = optBtn;
                }
            }

            _feedbackText = UiFactory.CreateText("FeedbackText", leftZone, string.Empty, 28f, NaturePalette.InkDark, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement fbLe = _feedbackText.gameObject.AddComponent<LayoutElement>();
            fbLe.preferredHeight = 46f;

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
                _resultStars[i] = st.GetComponent<UnityEngine.UI.Image>();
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

            UnityEngine.UI.Button retryBtn = UiFactory.CreateRoundedButton("RetryBtn", card, "Ulangi", NaturePalette.OpDiv, NaturePalette.OpDivDark, NaturePalette.White, 28f, new Vector2(300f, 84f), out _, out _);
            ((RectTransform)retryBtn.transform).anchoredPosition = new Vector2(-170f, -205f);
            retryBtn.onClick.AddListener(StartNewQuiz);

            _resultSelectBtn = UiFactory.CreateRoundedButton("SelectBtn", card, "Pilih Kuis Lain", NaturePalette.OpMul, NaturePalette.OpMulDark, NaturePalette.White, 28f, new Vector2(300f, 84f), out _, out _);
            ((RectTransform)_resultSelectBtn.transform).anchoredPosition = new Vector2(170f, -205f);
            _resultSelectBtn.onClick.AddListener(() =>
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

            var toggleGo = new GameObject("RelaxedToggle", typeof(RectTransform), typeof(UnityEngine.UI.Toggle));
            toggleGo.transform.SetParent(card, false);
            var tRt = (RectTransform)toggleGo.transform;
            tRt.anchoredPosition = new Vector2(0f, -55f);
            tRt.sizeDelta = new Vector2(580f, 64f);
            RectTransform tBg = UiFactory.CreateStretchPanel("Bg", toggleGo.transform, NaturePalette.TornadoSky, rounded, true);
            _relaxedStatusText = UiFactory.CreateText("Txt", tBg, "Mode Santai: NONAKTIF", 26f, NaturePalette.InkDark);
            _relaxedStatusText.rectTransform.anchorMin = Vector2.zero;
            _relaxedStatusText.rectTransform.anchorMax = Vector2.one;
            _relaxedToggle = toggleGo.GetComponent<UnityEngine.UI.Toggle>();
            _relaxedToggle.targetGraphic = tBg.GetComponent<UnityEngine.UI.Image>();
            _relaxedToggle.onValueChanged.AddListener(isOn =>
            {
                _audio.PlayClick();
                _save.SetRelaxedMode(isOn);
                _relaxedStatusText.text = isOn ? "Mode Santai: AKTIF" : "Mode Santai: NONAKTIF";
            });

            UnityEngine.UI.Button resetBtn = UiFactory.CreateRoundedButton("ResetBtn", card, "Reset Progres", NaturePalette.OpAdd, NaturePalette.OpAddDark, NaturePalette.White, 24f, new Vector2(260f, 70f), out _resetBtnText, out _);
            ((RectTransform)resetBtn.transform).anchoredPosition = new Vector2(-150f, -175f);
            resetBtn.onClick.AddListener(OnResetClicked);

            _settingsCloseBtn = UiFactory.CreateRoundedButton("CloseBtn", card, "Simpan", NaturePalette.OpMul, NaturePalette.OpMulDark, NaturePalette.White, 26f, new Vector2(240f, 70f), out _, out _);
            ((RectTransform)_settingsCloseBtn.transform).anchoredPosition = new Vector2(160f, -175f);
            _settingsCloseBtn.onClick.AddListener(CloseSettings);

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

            _pauseResumeBtn = UiFactory.CreateRoundedButton("ResumeBtn", card, "Lanjutkan", NaturePalette.OpMul, NaturePalette.OpMulDark, NaturePalette.White, 28f, new Vector2(360f, 76f), out _, out _);
            ((RectTransform)_pauseResumeBtn.transform).anchoredPosition = new Vector2(0f, 55f);
            _pauseResumeBtn.onClick.AddListener(() => TogglePause(false));

            UnityEngine.UI.Button restartBtn = UiFactory.CreateRoundedButton("RestartBtn", card, "Ulangi Stage", NaturePalette.OpDiv, NaturePalette.OpDivDark, NaturePalette.White, 28f, new Vector2(360f, 76f), out _, out _);
            ((RectTransform)restartBtn.transform).anchoredPosition = new Vector2(0f, -45f);
            restartBtn.onClick.AddListener(StartNewQuiz);

            UnityEngine.UI.Button exitBtn = UiFactory.CreateRoundedButton("ExitBtn", card, "Pilih Kuis Lain", NaturePalette.OpSub, NaturePalette.OpSubDark, NaturePalette.White, 28f, new Vector2(360f, 76f), out _, out _);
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
