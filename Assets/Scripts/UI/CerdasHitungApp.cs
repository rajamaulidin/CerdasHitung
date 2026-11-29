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
        private UnityEngine.UI.Image _midHill;
        private UnityEngine.UI.Image _groundTop;
        private UnityEngine.UI.Image _groundBot;
        private UnityEngine.UI.Image _rainbowArchImg;
        private RectTransform _sunRaysRt;
        private readonly RectTransform[] _cloudRects = new RectTransform[4];
        private readonly float[] _cloudSpeeds = { 18f, 26f, 14f, 22f };

        private RectTransform _menuPanel;
        private UnityEngine.UI.Button _menuPlayBtn;
        private TextMeshProUGUI _menuStarsText;
        private TextMeshProUGUI _menuModeText;

        private RectTransform _selectPanel;
        private readonly UnityEngine.UI.Button[] _opButtons = new UnityEngine.UI.Button[5];
        private readonly TextMeshProUGUI[] _opStarsText = new TextMeshProUGUI[5];
        private readonly TextMeshProUGUI[] _opTagTexts = new TextMeshProUGUI[5];
        private readonly UnityEngine.UI.Image[] _opTagBgs = new UnityEngine.UI.Image[5];
        private readonly UnityEngine.UI.Image[,] _opCardStarIcons = new UnityEngine.UI.Image[5, 3];
        private readonly UnityEngine.UI.Button[] _diffButtons = new UnityEngine.UI.Button[3];
        private readonly UnityEngine.UI.Image[] _diffImages = new UnityEngine.UI.Image[3];
        private UnityEngine.UI.Button _startQuizBtn;
        private UnityEngine.UI.Image _startQuizBtnImg;
        private TextMeshProUGUI _selectStarsText;

        private RectTransform _playPanel;
        private readonly UnityEngine.UI.Image[] _heartImages = new UnityEngine.UI.Image[3];
        private TextMeshProUGUI _hudQuestionBadge;
        private TextMeshProUGUI _hudScoreText;
        private TextMeshProUGUI _hudModeBadge;
        private TextMeshProUGUI _hudTimerText;
        private UnityEngine.UI.Image _timerPillBg;
        private UnityEngine.UI.Image _timerClockIcon;
        private UnityEngine.UI.Image _timerFillImage;
        private UnityEngine.UI.Image _reactionBadgeBg;
        private TextMeshProUGUI _reactionPillText;
        private GameObject _comboBadgeObj;
        private TextMeshProUGUI _comboBadgeText;
        private readonly UnityEngine.UI.Image[] _questionTileBgs = new UnityEngine.UI.Image[5];
        private readonly TextMeshProUGUI[] _questionTileTexts = new TextMeshProUGUI[5];
        private readonly UnityEngine.UI.Button[] _optionButtons = new UnityEngine.UI.Button[4];
        private readonly UnityEngine.UI.Image[] _optionImages = new UnityEngine.UI.Image[4];
        private readonly TextMeshProUGUI[] _optionTexts = new TextMeshProUGUI[4];
        private RectTransform _feedbackToast;
        private UnityEngine.UI.Image _feedbackToastBg;
        private UnityEngine.UI.Image _feedbackToastLip;
        private TextMeshProUGUI _feedbackText;
        private TextMeshProUGUI _companionTitleText;
        private UnityEngine.UI.Image _companionMoodDot;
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
        private static readonly string[] OpExamples =
        {
            "Contoh: 4 + 3 = 7",
            "Contoh: 9 − 4 = 5",
            "Contoh: 3 × 5 = 15",
            "Contoh: 12 ÷ 3 = 4",
            "Contoh: +  −  ×  ÷"
        };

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
            AnimateLivingScenery();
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

        private void AnimateLivingScenery()
        {
            float dt = Time.unscaledDeltaTime;
            if (_sunRaysRt != null)
            {
                _sunRaysRt.Rotate(0f, 0f, -12f * dt);
            }

            for (int i = 0; i < _cloudRects.Length; i++)
            {
                RectTransform c = _cloudRects[i];
                if (c == null) continue;
                Vector2 pos = c.anchoredPosition;
                pos.x += _cloudSpeeds[i] * dt;
                if (pos.x > 1150f)
                {
                    pos.x = -1150f;
                }
                c.anchoredPosition = pos;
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
            StartCoroutine(TransitionToScreen(AppScreen.SelectQuiz, ApplyMainMenuScenery));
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
                _reactionBadgeBg.color = NaturePalette.CorrectGreen;
                _companionMoodDot.color = NaturePalette.CorrectGreen;

                _feedbackToast.gameObject.SetActive(true);
                _feedbackToastBg.color = NaturePalette.CorrectGreen;
                _feedbackToastLip.color = NaturePalette.OpMulDark;
                _feedbackText.text = "Hebat! Jawaban kamu benar!";
                _feedbackText.color = NaturePalette.White;
                StartCoroutine(Ease.PunchScale(_feedbackToast, Vector3.one, 1.06f, 0.24f));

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
                _reactionBadgeBg.color = NaturePalette.WrongRed;
                _companionMoodDot.color = NaturePalette.WrongRed;

                _feedbackToast.gameObject.SetActive(true);
                _feedbackToastBg.color = NaturePalette.WrongRed;
                _feedbackToastLip.color = NaturePalette.OpAddDark;
                _feedbackText.text = res.TimedOut
                    ? $"Waktu habis! Jawaban benar: {correct}"
                    : $"Kurang tepat! Jawaban benar: {correct}";
                _feedbackText.color = NaturePalette.White;
                StartCoroutine(Ease.PunchScale(_feedbackToast, Vector3.one, 1.06f, 0.24f));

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

                int sEasy = _save.GetBestStars(op, DifficultyLevel.Easy);
                int sMed = _save.GetBestStars(op, DifficultyLevel.Medium);
                int sHard = _save.GetBestStars(op, DifficultyLevel.Hard);
                int opStars = sEasy + sMed + sHard;
                _opStarsText[i].text = $"Bintang {opStars}/9";

                _opTagTexts[i].text = active ? "DIPILIH" : "LATIHAN";
                _opTagTexts[i].color = active ? NaturePalette.InkDark : NaturePalette.White;
                _opTagBgs[i].color = active ? NaturePalette.GoldStar : new Color(1f, 1f, 1f, 0.22f);

                int litCount = opStars >= 7 ? 3 : opStars >= 4 ? 2 : opStars >= 1 ? 1 : 0;
                for (int s = 0; s < 3; s++)
                {
                    _opCardStarIcons[i, s].color = s < litCount ? NaturePalette.GoldStar : new Color(1f, 1f, 1f, 0.35f);
                }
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
            if (_midHill != null && _backHill != null)
            {
                _midHill.color = Color.Lerp(_backHill.color, _groundTop.color, 0.38f);
            }
            if (_rainbowArchImg != null)
            {
                _rainbowArchImg.color = new Color(1f, 1f, 1f, 0.25f);
            }

            _reactionPillText.text = GetIdleCaption(_currentTheme);
            _reactionBadgeBg.color = NaturePalette.GetOperationColor(_selectedOp);
            _companionTitleText.text = GetCompanionDisplayName(_currentTheme);
            _companionMoodDot.color = NaturePalette.GoldStar;

            _feedbackText.text = string.Empty;
            _feedbackToast.gameObject.SetActive(false);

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
            for (int i = 0; i < 4; i++)
            {
                _optionImages[i].color = optColors[i];
                _optionTexts[i].text = q.Options[i].ToString();
            }

            UpdateGameplayHud();
        }

        private void UpdateGameplayHud()
        {
            _hudQuestionBadge.text = $"Soal {_session.CurrentQuestionIndex}/{_session.TotalQuestions}";
            _hudScoreText.text = $"Skor: {_session.Score}";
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
                _hudTimerText.text = "Santai";
                _hudTimerText.color = NaturePalette.InkDark;
                _timerClockIcon.color = NaturePalette.OpDiv;
                _timerPillBg.color = NaturePalette.White;
                _timerFillImage.fillAmount = 1f;
            }
            else
            {
                int sec = Mathf.CeilToInt(_session.TimeRemaining);
                _hudTimerText.text = $"{sec}d";
                bool low = sec <= 5;
                _timerPillBg.color = low ? NaturePalette.OpAdd : NaturePalette.White;
                _hudTimerText.color = low ? NaturePalette.White : NaturePalette.InkDark;
                _timerClockIcon.color = low ? NaturePalette.GoldStar : NaturePalette.OpSub;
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
            if (_midHill != null)
            {
                _midHill.color = Color.Lerp(NaturePalette.TreeHill, NaturePalette.TreeGroundTop, 0.35f);
            }
            if (_rainbowArchImg != null)
            {
                _rainbowArchImg.color = new Color(1f, 1f, 1f, 0.42f);
            }
            _groundTop.color = NaturePalette.TreeGroundTop;
            _groundBot.color = NaturePalette.TreeGroundBot;
        }

        private void BuildUiHierarchy()
        {
            Sprite rounded = ProceduralSpriteFactory.GetRoundedRect(128, 26f);
            Sprite circle = ProceduralSpriteFactory.GetCircle(128);
            Sprite heart = ProceduralSpriteFactory.GetHeart(96);
            Sprite star = ProceduralSpriteFactory.GetStar(96);
            Sprite rainbow = ProceduralSpriteFactory.GetRainbowBar(256, 16);
            Sprite rainbowArch = ProceduralSpriteFactory.GetRainbowArch(512, 256);
            Sprite cloud = ProceduralSpriteFactory.GetCloud(240, 120);
            Sprite hillsBack = ProceduralSpriteFactory.GetRollingHills(512, 160, 0f);
            Sprite hillsMid = ProceduralSpriteFactory.GetRollingHills(512, 160, 2.1f);
            Sprite clock = ProceduralSpriteFactory.GetClockIcon(64);
            Sprite triRight = ProceduralSpriteFactory.GetTrianglePointer(40, 36, true);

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

            // Soft sky gradient overlay at top
            RectTransform skyHighlight = UiFactory.CreatePanel("SkyTopGlow", bgRoot, new Color(1f, 1f, 1f, 0.22f));
            skyHighlight.anchorMin = new Vector2(0f, 0.62f);
            skyHighlight.anchorMax = new Vector2(1f, 1f);
            skyHighlight.offsetMin = Vector2.zero;
            skyHighlight.offsetMax = Vector2.zero;

            // Rainbow Arch in the background sky
            RectTransform archRt = UiFactory.CreatePanel("RainbowArch", bgRoot, new Color(1f, 1f, 1f, 0.42f), rainbowArch);
            archRt.anchorMin = new Vector2(0.5f, 0.14f);
            archRt.anchorMax = new Vector2(0.5f, 0.14f);
            archRt.pivot = new Vector2(0.5f, 0f);
            archRt.anchoredPosition = Vector2.zero;
            archRt.sizeDelta = new Vector2(1420f, 710f);
            _rainbowArchImg = archRt.GetComponent<UnityEngine.UI.Image>();

            // Smiling Sun in upper-left sky
            BuildSmilingSun(bgRoot, circle, star);

            // Drifting Fluffy Clouds
            Vector2[] cloudPositions =
            {
                new Vector2(-640f, 340f),
                new Vector2(-140f, 395f),
                new Vector2(360f, 325f),
                new Vector2(780f, 380f)
            };
            Vector2[] cloudSizes =
            {
                new Vector2(230f, 115f),
                new Vector2(180f, 90f),
                new Vector2(250f, 125f),
                new Vector2(195f, 98f)
            };
            for (int i = 0; i < 4; i++)
            {
                RectTransform cRt = UiFactory.CreatePanel($"Cloud_{i}", bgRoot, new Color(1f, 1f, 1f, 0.86f), cloud);
                cRt.anchoredPosition = cloudPositions[i];
                cRt.sizeDelta = cloudSizes[i];
                _cloudRects[i] = cRt;
            }

            // Wavy Back Hill
            RectTransform hillRt = UiFactory.CreatePanel("BackHill", bgRoot, NaturePalette.TreeHill, hillsBack);
            hillRt.anchorMin = new Vector2(-0.05f, 0.10f);
            hillRt.anchorMax = new Vector2(1.05f, 0.46f);
            hillRt.offsetMin = Vector2.zero;
            hillRt.offsetMax = Vector2.zero;
            _backHill = hillRt.GetComponent<UnityEngine.UI.Image>();
            _backHill.type = UnityEngine.UI.Image.Type.Simple;

            // Wavy Mid Hill
            RectTransform midHillRt = UiFactory.CreatePanel("MidHill", bgRoot, Color.Lerp(NaturePalette.TreeHill, NaturePalette.TreeGroundTop, 0.35f), hillsMid);
            midHillRt.anchorMin = new Vector2(-0.05f, 0.08f);
            midHillRt.anchorMax = new Vector2(1.05f, 0.34f);
            midHillRt.offsetMin = Vector2.zero;
            midHillRt.offsetMax = Vector2.zero;
            _midHill = midHillRt.GetComponent<UnityEngine.UI.Image>();
            _midHill.type = UnityEngine.UI.Image.Type.Simple;

            RectTransform gTopRt = UiFactory.CreatePanel("GroundTop", bgRoot, NaturePalette.TreeGroundTop);
            gTopRt.anchorMin = new Vector2(0f, 0.08f);
            gTopRt.anchorMax = new Vector2(1f, 0.165f);
            gTopRt.offsetMin = Vector2.zero;
            gTopRt.offsetMax = Vector2.zero;
            _groundTop = gTopRt.GetComponent<UnityEngine.UI.Image>();

            // Cute Ground Flowers & Bushes along the horizon
            BuildMeadowProps(gTopRt, circle, rounded);

            RectTransform gBotRt = UiFactory.CreatePanel("GroundBot", bgRoot, NaturePalette.TreeGroundBot);
            gBotRt.anchorMin = Vector2.zero;
            gBotRt.anchorMax = new Vector2(1f, 0.085f);
            gBotRt.offsetMin = Vector2.zero;
            gBotRt.offsetMax = Vector2.zero;
            _groundBot = gBotRt.GetComponent<UnityEngine.UI.Image>();

            _safeRoot = UiFactory.CreateStretchPanel("SafeAreaRoot", bgRoot, Color.clear);
            _safeRoot.gameObject.AddComponent<SafeAreaFitter>();

            BuildMainMenu(rounded, circle, star, rainbow, clock, triRight);
            BuildSelectQuiz(rounded, circle, star, rainbow, triRight);
            BuildGameplay(rounded, circle, heart, star, rainbow, clock, triRight);
            BuildResultPopup(rounded, star);
            BuildSettingsPopup(rounded);
            BuildPausePopup(rounded);

            _fadeOverlay = UiFactory.CreateStretchPanel("FadeOverlay", canvasGo.transform, Color.clear, null, true).GetComponent<UnityEngine.UI.Image>();
            _fadeOverlay.gameObject.SetActive(false);
        }

        private void BuildSmilingSun(RectTransform bgRoot, Sprite circle, Sprite star)
        {
            RectTransform sunRoot = UiFactory.CreatePanel("SmilingSun", bgRoot, Color.clear);
            sunRoot.anchorMin = new Vector2(0.11f, 0.82f);
            sunRoot.anchorMax = new Vector2(0.11f, 0.82f);
            sunRoot.sizeDelta = new Vector2(170f, 170f);

            _sunRaysRt = UiFactory.CreatePanel("SunRays", sunRoot, new Color(1f, 0.90f, 0.35f, 0.42f), star);
            _sunRaysRt.sizeDelta = new Vector2(175f, 175f);

            RectTransform glow = UiFactory.CreatePanel("SunGlow", sunRoot, new Color(1f, 0.93f, 0.45f, 0.32f), circle);
            glow.sizeDelta = new Vector2(148f, 148f);

            RectTransform core = UiFactory.CreatePanel("SunCore", sunRoot, NaturePalette.GoldStar, circle);
            core.sizeDelta = new Vector2(112f, 112f);

            Sprite smile = ProceduralSpriteFactory.GetSmileArc(64, 32, false);
            RectTransform eyeL = UiFactory.CreatePanel("EyeL", core, NaturePalette.InkDark, circle);
            eyeL.sizeDelta = new Vector2(10f, 10f);
            eyeL.anchoredPosition = new Vector2(-18f, 8f);

            RectTransform eyeR = UiFactory.CreatePanel("EyeR", core, NaturePalette.InkDark, circle);
            eyeR.sizeDelta = new Vector2(10f, 10f);
            eyeR.anchoredPosition = new Vector2(18f, 8f);

            RectTransform cheekL = UiFactory.CreatePanel("CheekL", core, NaturePalette.CheekPink, circle);
            cheekL.sizeDelta = new Vector2(16f, 11f);
            cheekL.anchoredPosition = new Vector2(-30f, -2f);

            RectTransform cheekR = UiFactory.CreatePanel("CheekR", core, NaturePalette.CheekPink, circle);
            cheekR.sizeDelta = new Vector2(16f, 11f);
            cheekR.anchoredPosition = new Vector2(30f, -2f);

            RectTransform mouth = UiFactory.CreatePanel("Smile", core, NaturePalette.InkDark, smile);
            mouth.sizeDelta = new Vector2(26f, 14f);
            mouth.anchoredPosition = new Vector2(0f, -4f);
        }

        private static void BuildMeadowProps(RectTransform groundTop, Sprite circle, Sprite rounded)
        {
            float[] bushAnchorsX = { 0.08f, 0.24f, 0.48f, 0.72f, 0.91f };
            for (int i = 0; i < bushAnchorsX.Length; i++)
            {
                RectTransform bush = UiFactory.CreatePanel($"MeadowBush_{i}", groundTop, new Color(1f, 1f, 1f, 0.18f), rounded);
                bush.anchorMin = new Vector2(bushAnchorsX[i], 0.85f);
                bush.anchorMax = new Vector2(bushAnchorsX[i], 0.85f);
                bush.sizeDelta = new Vector2(96f, 42f);
            }

            float[] flowerAnchorsX = { 0.14f, 0.31f, 0.42f, 0.61f, 0.79f, 0.94f };
            Color[] petalColors =
            {
                NaturePalette.White,
                NaturePalette.GoldStar,
                NaturePalette.OpAdd,
                NaturePalette.White,
                NaturePalette.OpMix,
                NaturePalette.GoldStar
            };
            for (int i = 0; i < flowerAnchorsX.Length; i++)
            {
                RectTransform f = UiFactory.CreatePanel($"Flower_{i}", groundTop, petalColors[i], circle);
                f.anchorMin = new Vector2(flowerAnchorsX[i], 0.52f + (i % 2) * 0.16f);
                f.anchorMax = f.anchorMin;
                f.sizeDelta = new Vector2(22f, 22f);

                RectTransform center = UiFactory.CreatePanel("Dot", f, NaturePalette.OpSub, circle);
                center.sizeDelta = new Vector2(9f, 9f);
            }
        }

        private void BuildMainMenu(Sprite rounded, Sprite circle, Sprite star, Sprite rainbow, Sprite clock, Sprite triRight)
        {
            _menuPanel = UiFactory.CreateStretchPanel("MainMenuPanel", _safeRoot, Color.clear);

            // Top-left Star Counter Pill with 3D lip + Gold Star Icon
            RectTransform starPillLip = UiFactory.CreatePanel("StarPillLip", _menuPanel, NaturePalette.HeartEmpty, rounded);
            starPillLip.anchorMin = new Vector2(0f, 1f);
            starPillLip.anchorMax = new Vector2(0f, 1f);
            starPillLip.pivot = new Vector2(0f, 1f);
            starPillLip.anchoredPosition = new Vector2(44f, -40f);
            starPillLip.sizeDelta = new Vector2(315f, 68f);

            RectTransform starPill = UiFactory.CreatePanel("StarPill", _menuPanel, NaturePalette.White, rounded);
            starPill.anchorMin = new Vector2(0f, 1f);
            starPill.anchorMax = new Vector2(0f, 1f);
            starPill.pivot = new Vector2(0f, 1f);
            starPill.anchoredPosition = new Vector2(44f, -32f);
            starPill.sizeDelta = new Vector2(315f, 68f);

            RectTransform starBadge = UiFactory.CreatePanel("StarIconBg", starPill, NaturePalette.OpSub, circle);
            starBadge.anchorMin = new Vector2(0f, 0.5f);
            starBadge.anchorMax = new Vector2(0f, 0.5f);
            starBadge.anchoredPosition = new Vector2(36f, 0f);
            starBadge.sizeDelta = new Vector2(46f, 46f);

            RectTransform starIcon = UiFactory.CreatePanel("StarIcon", starBadge, NaturePalette.GoldStar, star);
            starIcon.sizeDelta = new Vector2(32f, 32f);

            _menuStarsText = UiFactory.CreateText("Label", starPill, "Bintang: 0 / 45", 28f, NaturePalette.InkDark);
            _menuStarsText.rectTransform.anchorMin = Vector2.zero;
            _menuStarsText.rectTransform.anchorMax = Vector2.one;
            _menuStarsText.rectTransform.offsetMin = new Vector2(64f, 0f);
            _menuStarsText.rectTransform.offsetMax = new Vector2(-12f, 0f);

            // Top-right Settings Button with Icon Badge
            UnityEngine.UI.Button settingsBtn = UiFactory.CreateRoundedButton("SettingsBtn", _menuPanel, "Pengaturan", NaturePalette.White, NaturePalette.OpDivDark, NaturePalette.OpDiv, 26f, new Vector2(255f, 68f), out TextMeshProUGUI setLbl, out _);
            var sRt = (RectTransform)settingsBtn.transform;
            sRt.anchorMin = new Vector2(1f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(1f, 1f);
            sRt.anchoredPosition = new Vector2(-44f, -32f);
            setLbl.rectTransform.offsetMin = new Vector2(54f, 6f);
            RectTransform gearBadge = UiFactory.CreatePanel("GearBadge", settingsBtn.transform, NaturePalette.OpDiv, circle);
            gearBadge.anchorMin = new Vector2(0f, 0.5f);
            gearBadge.anchorMax = new Vector2(0f, 0.5f);
            gearBadge.anchoredPosition = new Vector2(36f, 0f);
            gearBadge.sizeDelta = new Vector2(42f, 42f);
            RectTransform gearStar = UiFactory.CreatePanel("Icon", gearBadge, NaturePalette.White, star);
            gearStar.sizeDelta = new Vector2(24f, 24f);
            settingsBtn.onClick.AddListener(OpenSettings);

            // Mascot Friends peeking on Left (Smiling Tree) & Right (Smiling Volcano)
            BuildMenuMascotPeeks(_menuPanel, circle, rounded);

            // Center Hero Title Card with 3D Lip & Rainbow Ribbon
            RectTransform titleCardLip = UiFactory.CreatePanel("TitleCardLip", _menuPanel, NaturePalette.HeartEmpty, rounded);
            titleCardLip.anchoredPosition = new Vector2(0f, 75f);
            titleCardLip.sizeDelta = new Vector2(960f, 292f);

            RectTransform titleCard = UiFactory.CreatePanel("TitleCard", _menuPanel, NaturePalette.CardSurface, rounded);
            titleCard.anchoredPosition = new Vector2(0f, 85f);
            titleCard.sizeDelta = new Vector2(960f, 292f);

            // Rainbow top ribbon pill
            RectTransform ribbonLip = UiFactory.CreatePanel("HeroRibbonLip", _menuPanel, NaturePalette.OpMixDark, rounded);
            ribbonLip.anchoredPosition = new Vector2(0f, 231f);
            ribbonLip.sizeDelta = new Vector2(540f, 52f);

            RectTransform ribbon = UiFactory.CreatePanel("HeroRibbon", _menuPanel, NaturePalette.White, rainbow);
            ribbon.anchoredPosition = new Vector2(0f, 236f);
            ribbon.sizeDelta = new Vector2(540f, 50f);
            RectTransform ribStarL = UiFactory.CreatePanel("StarL", ribbon, NaturePalette.GoldStar, star);
            ribStarL.anchorMin = new Vector2(0f, 0.5f);
            ribStarL.anchorMax = new Vector2(0f, 0.5f);
            ribStarL.anchoredPosition = new Vector2(28f, 0f);
            ribStarL.sizeDelta = new Vector2(24f, 24f);
            RectTransform ribStarR = UiFactory.CreatePanel("StarR", ribbon, NaturePalette.GoldStar, star);
            ribStarR.anchorMin = new Vector2(1f, 0.5f);
            ribStarR.anchorMax = new Vector2(1f, 0.5f);
            ribStarR.anchoredPosition = new Vector2(-28f, 0f);
            ribStarR.sizeDelta = new Vector2(24f, 24f);
            TextMeshProUGUI ribTxt = UiFactory.CreateText("RibbonTxt", ribbon, "KUIS MATEMATIKA INTERAKTIF • SD", 23f, NaturePalette.White);
            ribTxt.rectTransform.anchorMin = Vector2.zero;
            ribTxt.rectTransform.anchorMax = Vector2.one;

            TextMeshProUGUI titleTxt = UiFactory.CreateText(
                "GameTitle",
                titleCard,
                "<color=#EF4444>CER</color><color=#F97316>DAS</color> <color=#22C55E>HIT</color><color=#0EA5E9>UNG</color>",
                82f,
                NaturePalette.OpSub);
            titleTxt.richText = true;
            titleTxt.rectTransform.anchoredPosition = new Vector2(0f, 56f);
            titleTxt.rectTransform.sizeDelta = new Vector2(900f, 108f);

            TextMeshProUGUI subTxt = UiFactory.CreateText(
                "Subtitle",
                titleCard,
                "Jawab soal matematika dengan tepat agar teman-teman alam tetap tersenyum!",
                26f,
                NaturePalette.InkMuted,
                FontStyles.Bold);
            subTxt.rectTransform.anchoredPosition = new Vector2(0f, -18f);
            subTxt.rectTransform.sizeDelta = new Vector2(840f, 64f);

            // 4 Mini Math Operation Badges row inside TitleCard
            Color[] badgeCols = { NaturePalette.OpAdd, NaturePalette.OpSub, NaturePalette.OpMul, NaturePalette.OpDiv, NaturePalette.OpMix };
            string[] badgeLabels = { "+ Tambah", "− Kurang", "× Kali", "÷ Bagi", "± Campuran" };
            for (int i = 0; i < 5; i++)
            {
                RectTransform chip = UiFactory.CreatePanel($"OpChip_{i}", titleCard, badgeCols[i], rounded);
                chip.anchoredPosition = new Vector2(-320f + i * 160f, -94f);
                chip.sizeDelta = new Vector2(146f, 42f);
                TextMeshProUGUI cTxt = UiFactory.CreateText("Txt", chip, badgeLabels[i], 20f, NaturePalette.White);
                cTxt.rectTransform.anchorMin = Vector2.zero;
                cTxt.rectTransform.anchorMax = Vector2.one;
            }

            // Big Play Button with Play Icon Circle Badge
            _menuPlayBtn = UiFactory.CreateRoundedButton("PlayBtn", _menuPanel, "MULAI BERMAIN", NaturePalette.OpSub, NaturePalette.OpSubDark, NaturePalette.White, 38f, new Vector2(490f, 102f), out TextMeshProUGUI playLbl, out _);
            ((RectTransform)_menuPlayBtn.transform).anchoredPosition = new Vector2(0f, -148f);
            playLbl.rectTransform.offsetMin = new Vector2(68f, 6f);
            RectTransform playIconBg = UiFactory.CreatePanel("PlayIconBg", _menuPlayBtn.transform, NaturePalette.White, circle);
            playIconBg.anchorMin = new Vector2(0f, 0.5f);
            playIconBg.anchorMax = new Vector2(0f, 0.5f);
            playIconBg.anchoredPosition = new Vector2(56f, 0f);
            playIconBg.sizeDelta = new Vector2(56f, 56f);
            RectTransform playTri = UiFactory.CreatePanel("Tri", playIconBg, NaturePalette.OpSub, triRight);
            playTri.sizeDelta = new Vector2(26f, 26f);
            playTri.anchoredPosition = new Vector2(2f, 0f);
            _menuPlayBtn.onClick.AddListener(OpenSelectQuiz);

            // Bottom Time Mode Quick Toggle Pill with Clock Icon
            UnityEngine.UI.Button modeBtn = UiFactory.CreateRoundedButton("ModeBtn", _menuPanel, "Mode Waktu", NaturePalette.White, NaturePalette.OpMixDark, NaturePalette.OpMix, 24f, new Vector2(730f, 62f), out _menuModeText, out _);
            var mRt = (RectTransform)modeBtn.transform;
            mRt.anchorMin = new Vector2(0.5f, 0f);
            mRt.anchorMax = new Vector2(0.5f, 0f);
            mRt.pivot = new Vector2(0.5f, 0f);
            mRt.anchoredPosition = new Vector2(0f, 34f);
            _menuModeText.rectTransform.offsetMin = new Vector2(58f, 6f);
            RectTransform modeClockBg = UiFactory.CreatePanel("ClockBg", modeBtn.transform, NaturePalette.OpMix, circle);
            modeClockBg.anchorMin = new Vector2(0f, 0.5f);
            modeClockBg.anchorMax = new Vector2(0f, 0.5f);
            modeClockBg.anchoredPosition = new Vector2(36f, 0f);
            modeClockBg.sizeDelta = new Vector2(40f, 40f);
            RectTransform modeClock = UiFactory.CreatePanel("Clock", modeClockBg, NaturePalette.White, clock);
            modeClock.sizeDelta = new Vector2(26f, 26f);
            modeBtn.onClick.AddListener(ToggleRelaxedQuick);
        }

        private static void BuildMenuMascotPeeks(RectTransform menuPanel, Sprite circle, Sprite rounded)
        {
            Sprite trap = ProceduralSpriteFactory.GetTrapezoid(220, 190, 0.44f);
            Sprite smile = ProceduralSpriteFactory.GetSmileArc(64, 32, false);

            // Left Peeking Cute Tree Mascot
            RectTransform treeMascot = UiFactory.CreatePanel("MenuTreeMascot", menuPanel, Color.clear);
            treeMascot.anchorMin = new Vector2(0.08f, 0.28f);
            treeMascot.anchorMax = new Vector2(0.08f, 0.28f);
            treeMascot.sizeDelta = new Vector2(200f, 320f);

            RectTransform shadowL = UiFactory.CreatePanel("Shadow", treeMascot, new Color(0f, 0f, 0f, 0.14f), circle);
            shadowL.anchoredPosition = new Vector2(0f, -142f);
            shadowL.sizeDelta = new Vector2(140f, 28f);

            RectTransform trunk = UiFactory.CreatePanel("Trunk", treeMascot, NaturePalette.TreeTrunk, rounded);
            trunk.anchoredPosition = new Vector2(0f, -92f);
            trunk.sizeDelta = new Vector2(34f, 110f);

            RectTransform crown = UiFactory.CreatePanel("Crown", treeMascot, NaturePalette.TreeLeaf, rounded);
            crown.anchoredPosition = new Vector2(0f, 28f);
            crown.sizeDelta = new Vector2(146f, 190f);

            RectTransform hat = UiFactory.CreatePanel("Hat", crown, NaturePalette.OpSub, rounded);
            hat.anchoredPosition = new Vector2(0f, 102f);
            hat.sizeDelta = new Vector2(54f, 22f);

            AddCuteFace(crown, new Vector2(0f, 48f), circle, smile);

            // Right Peeking Cute Volcano Mascot
            RectTransform volMascot = UiFactory.CreatePanel("MenuVolcanoMascot", menuPanel, Color.clear);
            volMascot.anchorMin = new Vector2(0.90f, 0.25f);
            volMascot.anchorMax = new Vector2(0.90f, 0.25f);
            volMascot.sizeDelta = new Vector2(260f, 260f);

            RectTransform shadowR = UiFactory.CreatePanel("Shadow", volMascot, new Color(0f, 0f, 0f, 0.16f), circle);
            shadowR.anchoredPosition = new Vector2(0f, -108f);
            shadowR.sizeDelta = new Vector2(230f, 34f);

            RectTransform cone = UiFactory.CreatePanel("Cone", volMascot, NaturePalette.VolcanoBody, trap);
            cone.anchoredPosition = new Vector2(0f, -12f);
            cone.sizeDelta = new Vector2(230f, 195f);

            RectTransform lava = UiFactory.CreatePanel("Lava", cone, NaturePalette.VolcanoLava, rounded);
            lava.anchoredPosition = new Vector2(0f, 82f);
            lava.sizeDelta = new Vector2(114f, 40f);

            AddCuteFace(cone, new Vector2(0f, -6f), circle, smile);
        }

        private static void AddCuteFace(RectTransform parent, Vector2 offset, Sprite circle, Sprite smile)
        {
            RectTransform eyeL = UiFactory.CreatePanel("EyeL", parent, NaturePalette.InkDark, circle);
            eyeL.sizeDelta = new Vector2(12f, 12f);
            eyeL.anchoredPosition = offset + new Vector2(-22f, 8f);

            RectTransform eyeR = UiFactory.CreatePanel("EyeR", parent, NaturePalette.InkDark, circle);
            eyeR.sizeDelta = new Vector2(12f, 12f);
            eyeR.anchoredPosition = offset + new Vector2(22f, 8f);

            RectTransform cheekL = UiFactory.CreatePanel("CheekL", parent, NaturePalette.CheekPink, circle);
            cheekL.sizeDelta = new Vector2(18f, 12f);
            cheekL.anchoredPosition = offset + new Vector2(-38f, -3f);

            RectTransform cheekR = UiFactory.CreatePanel("CheekR", parent, NaturePalette.CheekPink, circle);
            cheekR.sizeDelta = new Vector2(18f, 12f);
            cheekR.anchoredPosition = offset + new Vector2(38f, -3f);

            RectTransform m = UiFactory.CreatePanel("Smile", parent, NaturePalette.InkDark, smile);
            m.sizeDelta = new Vector2(30f, 16f);
            m.anchoredPosition = offset + new Vector2(0f, -5f);
        }

        private void BuildSelectQuiz(Sprite rounded, Sprite circle, Sprite star, Sprite rainbow, Sprite triRight)
        {
            _selectPanel = UiFactory.CreateStretchPanel("SelectQuizPanel", _safeRoot, Color.clear);

            Sprite triLeft = ProceduralSpriteFactory.GetTrianglePointer(40, 36, false);
            UnityEngine.UI.Button backBtn = UiFactory.CreateRoundedButton("BackBtn", _selectPanel, "Kembali", NaturePalette.White, NaturePalette.OpAddDark, NaturePalette.OpAdd, 26f, new Vector2(230f, 68f), out TextMeshProUGUI backLbl, out _);
            var bRt = (RectTransform)backBtn.transform;
            bRt.anchorMin = new Vector2(0f, 1f);
            bRt.anchorMax = new Vector2(0f, 1f);
            bRt.pivot = new Vector2(0f, 1f);
            bRt.anchoredPosition = new Vector2(44f, -32f);
            backLbl.rectTransform.offsetMin = new Vector2(48f, 6f);
            RectTransform backIconBg = UiFactory.CreatePanel("BackIconBg", backBtn.transform, NaturePalette.OpAdd, circle);
            backIconBg.anchorMin = new Vector2(0f, 0.5f);
            backIconBg.anchorMax = new Vector2(0f, 0.5f);
            backIconBg.anchoredPosition = new Vector2(34f, 0f);
            backIconBg.sizeDelta = new Vector2(38f, 38f);
            RectTransform backTri = UiFactory.CreatePanel("Tri", backIconBg, NaturePalette.White, triLeft);
            backTri.sizeDelta = new Vector2(18f, 18f);
            backTri.anchoredPosition = new Vector2(-1f, 0f);
            backBtn.onClick.AddListener(BackToMainMenu);

            // Header Pill with 3D Lip + Rainbow Bottom Strip + Decorative Stars
            RectTransform headerLip = UiFactory.CreatePanel("HeaderPillLip", _selectPanel, NaturePalette.HeartEmpty, rounded);
            headerLip.anchorMin = new Vector2(0.5f, 1f);
            headerLip.anchorMax = new Vector2(0.5f, 1f);
            headerLip.pivot = new Vector2(0.5f, 1f);
            headerLip.anchoredPosition = new Vector2(0f, -40f);
            headerLip.sizeDelta = new Vector2(580f, 70f);

            RectTransform headerPill = UiFactory.CreatePanel("HeaderPill", _selectPanel, NaturePalette.White, rounded);
            headerPill.anchorMin = new Vector2(0.5f, 1f);
            headerPill.anchorMax = new Vector2(0.5f, 1f);
            headerPill.pivot = new Vector2(0.5f, 1f);
            headerPill.anchoredPosition = new Vector2(0f, -32f);
            headerPill.sizeDelta = new Vector2(580f, 70f);

            RectTransform headerRainbow = UiFactory.CreatePanel("RainbowStrip", headerPill, NaturePalette.White, rainbow);
            headerRainbow.anchorMin = new Vector2(0.08f, 0.08f);
            headerRainbow.anchorMax = new Vector2(0.92f, 0.18f);
            headerRainbow.offsetMin = Vector2.zero;
            headerRainbow.offsetMax = Vector2.zero;

            RectTransform hdrStarL = UiFactory.CreatePanel("StarL", headerPill, NaturePalette.GoldStar, star);
            hdrStarL.anchorMin = new Vector2(0f, 0.55f);
            hdrStarL.anchorMax = new Vector2(0f, 0.55f);
            hdrStarL.anchoredPosition = new Vector2(38f, 0f);
            hdrStarL.sizeDelta = new Vector2(28f, 28f);

            RectTransform hdrStarR = UiFactory.CreatePanel("StarR", headerPill, NaturePalette.GoldStar, star);
            hdrStarR.anchorMin = new Vector2(1f, 0.55f);
            hdrStarR.anchorMax = new Vector2(1f, 0.55f);
            hdrStarR.anchoredPosition = new Vector2(-38f, 0f);
            hdrStarR.sizeDelta = new Vector2(28f, 28f);

            var hTxt = UiFactory.CreateText("Txt", headerPill, "PILIH LATIHAN HITUNG!", 30f, NaturePalette.InkDark);
            hTxt.rectTransform.anchorMin = Vector2.zero;
            hTxt.rectTransform.anchorMax = Vector2.one;
            hTxt.rectTransform.offsetMin = new Vector2(0f, 6f);

            // Top-right Stars Pill with Gold Star Sprite
            RectTransform starLip = UiFactory.CreatePanel("SelectStarsLip", _selectPanel, NaturePalette.HeartEmpty, rounded);
            starLip.anchorMin = new Vector2(1f, 1f);
            starLip.anchorMax = new Vector2(1f, 1f);
            starLip.pivot = new Vector2(1f, 1f);
            starLip.anchoredPosition = new Vector2(-44f, -40f);
            starLip.sizeDelta = new Vector2(290f, 68f);

            RectTransform starPill = UiFactory.CreatePanel("SelectStars", _selectPanel, NaturePalette.White, rounded);
            starPill.anchorMin = new Vector2(1f, 1f);
            starPill.anchorMax = new Vector2(1f, 1f);
            starPill.pivot = new Vector2(1f, 1f);
            starPill.anchoredPosition = new Vector2(-44f, -32f);
            starPill.sizeDelta = new Vector2(290f, 68f);

            RectTransform sBadge = UiFactory.CreatePanel("StarBg", starPill, NaturePalette.OpSub, circle);
            sBadge.anchorMin = new Vector2(0f, 0.5f);
            sBadge.anchorMax = new Vector2(0f, 0.5f);
            sBadge.anchoredPosition = new Vector2(34f, 0f);
            sBadge.sizeDelta = new Vector2(44f, 44f);
            RectTransform sIcon = UiFactory.CreatePanel("StarIcon", sBadge, NaturePalette.GoldStar, star);
            sIcon.sizeDelta = new Vector2(30f, 30f);

            _selectStarsText = UiFactory.CreateText("Txt", starPill, "Bintang: 0 / 45", 26f, NaturePalette.InkDark);
            _selectStarsText.rectTransform.anchorMin = Vector2.zero;
            _selectStarsText.rectTransform.anchorMax = Vector2.one;
            _selectStarsText.rectTransform.offsetMin = new Vector2(60f, 0f);
            _selectStarsText.rectTransform.offsetMax = new Vector2(-10f, 0f);

            // Responsive HorizontalLayoutGroup for the 5 Enriched Operation Cards
            RectTransform cardsRow = UiFactory.CreatePanel("OpCardsRow", _selectPanel, Color.clear);
            cardsRow.anchorMin = new Vector2(0.04f, 0.25f);
            cardsRow.anchorMax = new Vector2(0.96f, 0.81f);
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

                UnityEngine.UI.Button btn = UiFactory.CreateRoundedButton($"OpCard_{op}", cardsRow, string.Empty, bg, dark, NaturePalette.White, 28f, new Vector2(260f, 360f), out _, out _);
                LayoutElement le = btn.gameObject.AddComponent<LayoutElement>();
                le.minWidth = 140f;
                le.preferredWidth = 280f;
                le.flexibleWidth = 1f;

                // 1. Top Ribbon Tag ("★ DIPILIH ★" vs "LATIHAN")
                RectTransform tagPill = UiFactory.CreatePanel("TopTag", btn.transform, NaturePalette.GoldStar, rounded);
                tagPill.anchorMin = new Vector2(0.14f, 0.85f);
                tagPill.anchorMax = new Vector2(0.86f, 0.95f);
                tagPill.offsetMin = Vector2.zero;
                tagPill.offsetMax = Vector2.zero;
                _opTagBgs[i] = tagPill.GetComponent<UnityEngine.UI.Image>();
                _opTagTexts[i] = UiFactory.CreateText("TagTxt", tagPill, "LATIHAN", 18f, NaturePalette.White);
                _opTagTexts[i].rectTransform.anchorMin = Vector2.zero;
                _opTagTexts[i].rectTransform.anchorMax = Vector2.one;

                // 2. Circular Medallion behind the math symbol
                RectTransform medallionOuter = UiFactory.CreatePanel("MedallionRing", btn.transform, new Color(1f, 1f, 1f, 0.25f), circle);
                medallionOuter.anchorMin = new Vector2(0.5f, 0.63f);
                medallionOuter.anchorMax = new Vector2(0.5f, 0.63f);
                medallionOuter.sizeDelta = new Vector2(124f, 124f);

                RectTransform medallionInner = UiFactory.CreatePanel("MedallionInner", medallionOuter, dark, circle);
                medallionInner.sizeDelta = new Vector2(104f, 104f);

                TextMeshProUGUI sym = UiFactory.CreateText("Symbol", medallionInner, OpSymbols[i], i == 4 ? 42f : 68f, NaturePalette.White);
                sym.rectTransform.anchorMin = Vector2.zero;
                sym.rectTransform.anchorMax = Vector2.one;

                // 3. Operation Name
                TextMeshProUGUI nm = UiFactory.CreateText("Name", btn.transform, OpNames[i], 34f, NaturePalette.White);
                nm.rectTransform.anchorMin = new Vector2(0.05f, 0.34f);
                nm.rectTransform.anchorMax = new Vector2(0.95f, 0.47f);
                nm.rectTransform.offsetMin = Vector2.zero;
                nm.rectTransform.offsetMax = Vector2.zero;

                // 4. Kid-friendly Math Example Pill
                RectTransform exPill = UiFactory.CreatePanel("ExamplePill", btn.transform, new Color(0f, 0f, 0f, 0.18f), rounded);
                exPill.anchorMin = new Vector2(0.10f, 0.22f);
                exPill.anchorMax = new Vector2(0.90f, 0.32f);
                exPill.offsetMin = Vector2.zero;
                exPill.offsetMax = Vector2.zero;
                TextMeshProUGUI exTxt = UiFactory.CreateText("ExTxt", exPill, OpExamples[i], 19f, NaturePalette.White);
                exTxt.rectTransform.anchorMin = Vector2.zero;
                exTxt.rectTransform.anchorMax = Vector2.one;

                // 5. Star Progress Footer Capsule with 3 Visual Star Icons + Bintang X/9
                RectTransform footerPill = UiFactory.CreatePanel("StarFooter", btn.transform, dark, rounded);
                footerPill.anchorMin = new Vector2(0.08f, 0.05f);
                footerPill.anchorMax = new Vector2(0.92f, 0.18f);
                footerPill.offsetMin = Vector2.zero;
                footerPill.offsetMax = Vector2.zero;

                for (int s = 0; s < 3; s++)
                {
                    RectTransform stIcon = UiFactory.CreatePanel($"CardStar_{s}", footerPill, NaturePalette.GoldStar, star);
                    stIcon.anchorMin = new Vector2(0f, 0.5f);
                    stIcon.anchorMax = new Vector2(0f, 0.5f);
                    stIcon.anchoredPosition = new Vector2(24f + s * 24f, 0f);
                    stIcon.sizeDelta = new Vector2(22f, 22f);
                    _opCardStarIcons[i, s] = stIcon.GetComponent<UnityEngine.UI.Image>();
                }

                TextMeshProUGUI st = UiFactory.CreateText("Stars", footerPill, "Bintang 0/9", 21f, NaturePalette.GoldStar);
                st.rectTransform.anchorMin = Vector2.zero;
                st.rectTransform.anchorMax = Vector2.one;
                st.rectTransform.offsetMin = new Vector2(82f, 0f);
                st.rectTransform.offsetMax = new Vector2(-6f, 0f);

                btn.onClick.AddListener(() =>
                {
                    _audio.PlayClick();
                    _selectedOp = Operations[idx];
                    RefreshSelectScreen();
                });

                _opButtons[i] = btn;
                _opStarsText[i] = st;
            }

            // Bottom Difficulty & Start Bar with 3D Lip
            RectTransform barLip = UiFactory.CreatePanel("BottomBarLip", _selectPanel, NaturePalette.HeartEmpty, rounded);
            barLip.anchorMin = new Vector2(0.04f, 0.03f);
            barLip.anchorMax = new Vector2(0.96f, 0.185f);
            barLip.offsetMin = Vector2.zero;
            barLip.offsetMax = Vector2.zero;

            RectTransform bar = UiFactory.CreatePanel("BottomBar", _selectPanel, NaturePalette.CardSurface, rounded, true);
            bar.anchorMin = new Vector2(0.04f, 0.04f);
            bar.anchorMax = new Vector2(0.96f, 0.195f);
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
                UnityEngine.UI.Button dBtn = UiFactory.CreateRoundedButton($"Diff_{Difficulties[i]}", bar, DiffLabels[i], NaturePalette.HeartEmpty, NaturePalette.InkMuted, NaturePalette.InkDark, 23f, new Vector2(260f, 76f), out _, out UnityEngine.UI.Image dImg);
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

            _startQuizBtn = UiFactory.CreateRoundedButton("StartQuizBtn", bar, "MULAI KUIS!", NaturePalette.OpAdd, NaturePalette.OpAddDark, NaturePalette.White, 31f, new Vector2(340f, 84f), out TextMeshProUGUI startLbl, out _startQuizBtnImg);
            startLbl.rectTransform.offsetMin = new Vector2(46f, 6f);
            RectTransform startTriBg = UiFactory.CreatePanel("PlayBadge", _startQuizBtn.transform, new Color(1f, 1f, 1f, 0.24f), circle);
            startTriBg.anchorMin = new Vector2(0f, 0.5f);
            startTriBg.anchorMax = new Vector2(0f, 0.5f);
            startTriBg.anchoredPosition = new Vector2(38f, 0f);
            startTriBg.sizeDelta = new Vector2(42f, 42f);
            RectTransform startTri = UiFactory.CreatePanel("Tri", startTriBg, NaturePalette.White, triRight);
            startTri.sizeDelta = new Vector2(20f, 20f);
            startTri.anchoredPosition = new Vector2(2f, 0f);

            LayoutElement startLe = _startQuizBtn.gameObject.AddComponent<LayoutElement>();
            startLe.minWidth = 180f;
            startLe.flexibleWidth = 1.35f;
            _startQuizBtn.onClick.AddListener(StartNewQuiz);
        }

        private void BuildGameplay(Sprite rounded, Sprite circle, Sprite heart, Sprite star, Sprite rainbow, Sprite clock, Sprite triRight)
        {
            _playPanel = UiFactory.CreateStretchPanel("GameplayPanel", _safeRoot, Color.clear);

            UnityEngine.UI.Button pauseBtn = UiFactory.CreateRoundedButton("PauseBtn", _playPanel, "||", NaturePalette.White, NaturePalette.InkMuted, NaturePalette.InkDark, 30f, new Vector2(76f, 68f), out _, out _);
            var pRt = (RectTransform)pauseBtn.transform;
            pRt.anchorMin = new Vector2(0f, 1f);
            pRt.anchorMax = new Vector2(0f, 1f);
            pRt.pivot = new Vector2(0f, 1f);
            pRt.anchoredPosition = new Vector2(38f, -24f);
            pauseBtn.onClick.AddListener(() => TogglePause(true));

            // Hearts Pill with 3D Lip & Background Slots
            RectTransform heartsLip = UiFactory.CreatePanel("HeartsPillLip", _playPanel, NaturePalette.HeartEmpty, rounded);
            heartsLip.anchorMin = new Vector2(0f, 1f);
            heartsLip.anchorMax = new Vector2(0f, 1f);
            heartsLip.pivot = new Vector2(0f, 1f);
            heartsLip.anchoredPosition = new Vector2(128f, -31f);
            heartsLip.sizeDelta = new Vector2(194f, 68f);

            RectTransform heartsPill = UiFactory.CreatePanel("HeartsPill", _playPanel, NaturePalette.White, rounded);
            heartsPill.anchorMin = new Vector2(0f, 1f);
            heartsPill.anchorMax = new Vector2(0f, 1f);
            heartsPill.pivot = new Vector2(0f, 1f);
            heartsPill.anchoredPosition = new Vector2(128f, -24f);
            heartsPill.sizeDelta = new Vector2(194f, 68f);
            for (int i = 0; i < 3; i++)
            {
                RectTransform slot = UiFactory.CreatePanel($"HeartSlot_{i}", heartsPill, new Color(0.95f, 0.91f, 0.93f, 1f), circle);
                slot.anchoredPosition = new Vector2(-54f + i * 54f, 0f);
                slot.sizeDelta = new Vector2(48f, 48f);

                RectTransform h = UiFactory.CreatePanel($"Heart_{i}", heartsPill, NaturePalette.HeartRed, heart);
                h.anchoredPosition = new Vector2(-54f + i * 54f, 0f);
                h.sizeDelta = new Vector2(40f, 40f);
                _heartImages[i] = h.GetComponent<UnityEngine.UI.Image>();
            }

            // Question Counter Badge with 3D Lip
            RectTransform qBadgeLip = UiFactory.CreatePanel("QBadgeLip", _playPanel, NaturePalette.OpSubDark, rounded);
            qBadgeLip.anchorMin = new Vector2(0f, 1f);
            qBadgeLip.anchorMax = new Vector2(0f, 1f);
            qBadgeLip.pivot = new Vector2(0f, 1f);
            qBadgeLip.anchoredPosition = new Vector2(336f, -31f);
            qBadgeLip.sizeDelta = new Vector2(204f, 68f);

            RectTransform qBadge = UiFactory.CreatePanel("QBadge", _playPanel, NaturePalette.OpSub, rounded);
            qBadge.anchorMin = new Vector2(0f, 1f);
            qBadge.anchorMax = new Vector2(0f, 1f);
            qBadge.pivot = new Vector2(0f, 1f);
            qBadge.anchoredPosition = new Vector2(336f, -24f);
            qBadge.sizeDelta = new Vector2(204f, 68f);
            _hudQuestionBadge = UiFactory.CreateText("Txt", qBadge, "Soal 1/10", 27f, NaturePalette.White);
            _hudQuestionBadge.rectTransform.anchorMin = Vector2.zero;
            _hudQuestionBadge.rectTransform.anchorMax = Vector2.one;

            // Live Score Pill with Gold Star Icon
            RectTransform scoreLip = UiFactory.CreatePanel("ScorePillLip", _playPanel, NaturePalette.HeartEmpty, rounded);
            scoreLip.anchorMin = new Vector2(0f, 1f);
            scoreLip.anchorMax = new Vector2(0f, 1f);
            scoreLip.pivot = new Vector2(0f, 1f);
            scoreLip.anchoredPosition = new Vector2(554f, -31f);
            scoreLip.sizeDelta = new Vector2(230f, 68f);

            RectTransform scorePill = UiFactory.CreatePanel("ScorePill", _playPanel, NaturePalette.White, rounded);
            scorePill.anchorMin = new Vector2(0f, 1f);
            scorePill.anchorMax = new Vector2(0f, 1f);
            scorePill.pivot = new Vector2(0f, 1f);
            scorePill.anchoredPosition = new Vector2(554f, -24f);
            scorePill.sizeDelta = new Vector2(230f, 68f);

            RectTransform scoreStarBg = UiFactory.CreatePanel("StarBg", scorePill, NaturePalette.GoldStar, circle);
            scoreStarBg.anchorMin = new Vector2(0f, 0.5f);
            scoreStarBg.anchorMax = new Vector2(0f, 0.5f);
            scoreStarBg.anchoredPosition = new Vector2(34f, 0f);
            scoreStarBg.sizeDelta = new Vector2(42f, 42f);
            RectTransform scoreStar = UiFactory.CreatePanel("Star", scoreStarBg, NaturePalette.White, star);
            scoreStar.sizeDelta = new Vector2(26f, 26f);

            _hudScoreText = UiFactory.CreateText("Txt", scorePill, "Skor: 0", 26f, NaturePalette.InkDark);
            _hudScoreText.rectTransform.anchorMin = Vector2.zero;
            _hudScoreText.rectTransform.anchorMax = Vector2.one;
            _hudScoreText.rectTransform.offsetMin = new Vector2(58f, 0f);
            _hudScoreText.rectTransform.offsetMax = new Vector2(-10f, 0f);

            // Operation Mode Badge
            RectTransform modeLip = UiFactory.CreatePanel("ModeBadgeLip", _playPanel, new Color(0f, 0f, 0f, 0.25f), rounded);
            modeLip.anchorMin = new Vector2(1f, 1f);
            modeLip.anchorMax = new Vector2(1f, 1f);
            modeLip.pivot = new Vector2(1f, 1f);
            modeLip.anchoredPosition = new Vector2(-244f, -31f);
            modeLip.sizeDelta = new Vector2(376f, 68f);

            RectTransform modeBadge = UiFactory.CreatePanel("ModeBadge", _playPanel, NaturePalette.OpAdd, rounded);
            modeBadge.anchorMin = new Vector2(1f, 1f);
            modeBadge.anchorMax = new Vector2(1f, 1f);
            modeBadge.pivot = new Vector2(1f, 1f);
            modeBadge.anchoredPosition = new Vector2(-244f, -24f);
            modeBadge.sizeDelta = new Vector2(376f, 68f);
            _hudModeBadge = UiFactory.CreateText("Txt", modeBadge, "+ Tambah (Mudah)", 25f, NaturePalette.White);
            _hudModeBadge.rectTransform.anchorMin = Vector2.zero;
            _hudModeBadge.rectTransform.anchorMax = Vector2.one;

            // Timer Pill with Clock Icon & 3D Lip
            RectTransform timerLip = UiFactory.CreatePanel("TimerPillLip", _playPanel, NaturePalette.HeartEmpty, rounded);
            timerLip.anchorMin = new Vector2(1f, 1f);
            timerLip.anchorMax = new Vector2(1f, 1f);
            timerLip.pivot = new Vector2(1f, 1f);
            timerLip.anchoredPosition = new Vector2(-38f, -31f);
            timerLip.sizeDelta = new Vector2(192f, 68f);

            RectTransform timerPill = UiFactory.CreatePanel("TimerPill", _playPanel, NaturePalette.White, rounded);
            timerPill.anchorMin = new Vector2(1f, 1f);
            timerPill.anchorMax = new Vector2(1f, 1f);
            timerPill.pivot = new Vector2(1f, 1f);
            timerPill.anchoredPosition = new Vector2(-38f, -24f);
            timerPill.sizeDelta = new Vector2(192f, 68f);
            _timerPillBg = timerPill.GetComponent<UnityEngine.UI.Image>();

            RectTransform clockIconRt = UiFactory.CreatePanel("ClockIcon", timerPill, NaturePalette.OpSub, clock);
            clockIconRt.anchorMin = new Vector2(0f, 0.5f);
            clockIconRt.anchorMax = new Vector2(0f, 0.5f);
            clockIconRt.anchoredPosition = new Vector2(36f, 0f);
            clockIconRt.sizeDelta = new Vector2(36f, 36f);
            _timerClockIcon = clockIconRt.GetComponent<UnityEngine.UI.Image>();

            _hudTimerText = UiFactory.CreateText("Txt", timerPill, "20d", 28f, NaturePalette.InkDark);
            _hudTimerText.rectTransform.anchorMin = Vector2.zero;
            _hudTimerText.rectTransform.anchorMax = Vector2.one;
            _hudTimerText.rectTransform.offsetMin = new Vector2(54f, 0f);
            _hudTimerText.rectTransform.offsetMax = new Vector2(-10f, 0f);

            // Rainbow Timer Progress Bar with Border Frame
            RectTransform barFrame = UiFactory.CreatePanel("TimerBarFrame", _playPanel, new Color(1f, 1f, 1f, 0.9f), rounded);
            barFrame.anchorMin = new Vector2(0f, 1f);
            barFrame.anchorMax = new Vector2(1f, 1f);
            barFrame.pivot = new Vector2(0.5f, 1f);
            barFrame.offsetMin = new Vector2(38f, -128f);
            barFrame.offsetMax = new Vector2(-38f, -104f);

            RectTransform barBg = UiFactory.CreateStretchPanel("TimerBarBg", barFrame, new Color(0.85f, 0.90f, 0.95f, 1f), rounded);
            barBg.offsetMin = new Vector2(4f, 4f);
            barBg.offsetMax = new Vector2(-4f, -4f);

            RectTransform barFill = UiFactory.CreateStretchPanel("TimerBarFill", barBg, NaturePalette.White, rainbow);
            _timerFillImage = barFill.GetComponent<UnityEngine.UI.Image>();
            _timerFillImage.type = UnityEngine.UI.Image.Type.Filled;
            _timerFillImage.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            _timerFillImage.fillOrigin = (int)UnityEngine.UI.Image.OriginHorizontal.Left;

            // Left-center quiz zone uses auto-layout so tiles and 2x2 options never spill into the companion zone.
            RectTransform leftZone = UiFactory.CreatePanel("LeftQuizZone", _playPanel, Color.clear);
            leftZone.anchorMin = new Vector2(0f, 0.03f);
            leftZone.anchorMax = new Vector2(0.58f, 0.85f);
            leftZone.offsetMin = new Vector2(38f, 12f);
            leftZone.offsetMax = new Vector2(-12f, -6f);
            VerticalLayoutGroup leftLayout = leftZone.gameObject.AddComponent<VerticalLayoutGroup>();
            leftLayout.padding = new RectOffset(8, 8, 6, 6);
            leftLayout.spacing = 18f;
            leftLayout.childAlignment = TextAnchor.MiddleLeft;
            leftLayout.childControlWidth = true;
            leftLayout.childControlHeight = true;
            leftLayout.childForceExpandWidth = true;
            leftLayout.childForceExpandHeight = false;

            // Status Row: Speech Bubble with Emotion Badge & Pointer Tail + Combo Pill
            RectTransform statusRow = UiFactory.CreatePanel("StatusRow", leftZone, Color.clear);
            LayoutElement statusLe = statusRow.gameObject.AddComponent<LayoutElement>();
            statusLe.preferredHeight = 68f;
            HorizontalLayoutGroup statusLayout = statusRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            statusLayout.spacing = 16f;
            statusLayout.childControlWidth = true;
            statusLayout.childControlHeight = true;
            statusLayout.childForceExpandWidth = false;
            statusLayout.childForceExpandHeight = true;

            RectTransform reactPill = UiFactory.CreatePanel("ReactionPill", statusRow, NaturePalette.White, rounded);
            LayoutElement reactLe = reactPill.gameObject.AddComponent<LayoutElement>();
            reactLe.flexibleWidth = 1f;
            reactLe.minWidth = 260f;

            RectTransform reactLip = UiFactory.CreatePanel("Lip", reactPill, NaturePalette.HeartEmpty, rounded);
            reactLip.anchorMin = Vector2.zero;
            reactLip.anchorMax = Vector2.one;
            reactLip.offsetMin = new Vector2(0f, -6f);
            reactLip.offsetMax = new Vector2(0f, -6f);
            reactLip.SetAsFirstSibling();

            RectTransform reactBadge = UiFactory.CreatePanel("EmotionBadge", reactPill, NaturePalette.OpAdd, circle);
            reactBadge.anchorMin = new Vector2(0f, 0.5f);
            reactBadge.anchorMax = new Vector2(0f, 0.5f);
            reactBadge.anchoredPosition = new Vector2(36f, 0f);
            reactBadge.sizeDelta = new Vector2(44f, 44f);
            _reactionBadgeBg = reactBadge.GetComponent<UnityEngine.UI.Image>();

            RectTransform reactStar = UiFactory.CreatePanel("Star", reactBadge, NaturePalette.White, star);
            reactStar.sizeDelta = new Vector2(24f, 24f);

            // Speech bubble pointer tail pointing right toward the nature character
            RectTransform bubbleTail = UiFactory.CreatePanel("BubbleTail", reactPill, NaturePalette.White, triRight);
            bubbleTail.anchorMin = new Vector2(1f, 0.5f);
            bubbleTail.anchorMax = new Vector2(1f, 0.5f);
            bubbleTail.anchoredPosition = new Vector2(11f, 0f);
            bubbleTail.sizeDelta = new Vector2(26f, 24f);

            _reactionPillText = UiFactory.CreateText("Txt", reactPill, "Gunung Merapi memperhatikanmu!", 24f, NaturePalette.InkDark, FontStyles.Bold, TextAlignmentOptions.Left);
            _reactionPillText.rectTransform.anchorMin = Vector2.zero;
            _reactionPillText.rectTransform.anchorMax = Vector2.one;
            _reactionPillText.rectTransform.offsetMin = new Vector2(70f, 0f);
            _reactionPillText.rectTransform.offsetMax = new Vector2(-18f, 0f);

            RectTransform comboPill = UiFactory.CreatePanel("ComboBadge", statusRow, NaturePalette.MediumAmber, rounded);
            LayoutElement comboLe = comboPill.gameObject.AddComponent<LayoutElement>();
            comboLe.minWidth = 195f;
            comboLe.preferredWidth = 220f;
            RectTransform comboStar = UiFactory.CreatePanel("ComboStar", comboPill, NaturePalette.White, star);
            comboStar.anchorMin = new Vector2(0f, 0.5f);
            comboStar.anchorMax = new Vector2(0f, 0.5f);
            comboStar.anchoredPosition = new Vector2(28f, 0f);
            comboStar.sizeDelta = new Vector2(26f, 26f);
            _comboBadgeText = UiFactory.CreateText("Txt", comboPill, "Combo x2!", 25f, NaturePalette.White);
            _comboBadgeText.rectTransform.anchorMin = Vector2.zero;
            _comboBadgeText.rectTransform.anchorMax = Vector2.one;
            _comboBadgeText.rectTransform.offsetMin = new Vector2(44f, 0f);
            _comboBadgeText.rectTransform.offsetMax = new Vector2(-12f, 0f);
            _comboBadgeObj = comboPill.gameObject;
            _comboBadgeObj.SetActive(false);

            // Tactile 3D Math Question Tiles Row
            RectTransform tilesRow = UiFactory.CreatePanel("QuestionTilesRow", leftZone, Color.clear);
            LayoutElement tilesLe = tilesRow.gameObject.AddComponent<LayoutElement>();
            tilesLe.preferredHeight = 136f;
            HorizontalLayoutGroup tilesLayout = tilesRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            tilesLayout.spacing = 16f;
            tilesLayout.childControlWidth = true;
            tilesLayout.childControlHeight = true;
            tilesLayout.childForceExpandWidth = true;
            tilesLayout.childForceExpandHeight = true;

            for (int i = 0; i < 5; i++)
            {
                RectTransform tileRoot = UiFactory.CreatePanel($"QTile_{i}", tilesRow, Color.clear);
                LayoutElement tileLe = tileRoot.gameObject.AddComponent<LayoutElement>();
                tileLe.minWidth = 72f;
                tileLe.flexibleWidth = 1f;

                RectTransform tileLip = UiFactory.CreateStretchPanel("Lip", tileRoot, new Color(0.08f, 0.12f, 0.20f, 0.35f), rounded);
                tileLip.offsetMin = new Vector2(0f, -8f);
                tileLip.offsetMax = new Vector2(0f, -4f);

                RectTransform tileFace = UiFactory.CreateStretchPanel("Face", tileRoot, NaturePalette.OpMul, rounded);
                _questionTileBgs[i] = tileFace.GetComponent<UnityEngine.UI.Image>();

                RectTransform tileGloss = UiFactory.CreatePanel("TopGloss", tileFace, new Color(1f, 1f, 1f, 0.20f), rounded);
                tileGloss.anchorMin = new Vector2(0.06f, 0.58f);
                tileGloss.anchorMax = new Vector2(0.94f, 0.92f);
                tileGloss.offsetMin = Vector2.zero;
                tileGloss.offsetMax = Vector2.zero;

                _questionTileTexts[i] = UiFactory.CreateText("Txt", tileFace, "?", 58f, NaturePalette.White);
                _questionTileTexts[i].rectTransform.anchorMin = Vector2.zero;
                _questionTileTexts[i].rectTransform.anchorMax = Vector2.one;
            }

            // 2x2 Options Grid with Circular A/B/C/D Letter Badges
            RectTransform optionsGrid = UiFactory.CreatePanel("OptionsGrid", leftZone, Color.clear);
            LayoutElement gridLe = optionsGrid.gameObject.AddComponent<LayoutElement>();
            gridLe.preferredHeight = 278f;
            VerticalLayoutGroup gridLayout = optionsGrid.gameObject.AddComponent<VerticalLayoutGroup>();
            gridLayout.spacing = 18f;
            gridLayout.childControlWidth = true;
            gridLayout.childControlHeight = true;
            gridLayout.childForceExpandWidth = true;
            gridLayout.childForceExpandHeight = true;

            string[] optLetters = { "A", "B", "C", "D" };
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
                        "0",
                        NaturePalette.OpMul,
                        NaturePalette.InkDark,
                        NaturePalette.White,
                        46f,
                        new Vector2(360f, 126f),
                        out _optionTexts[idx],
                        out _optionImages[idx]);

                    // Offset main answer number slightly right of the A/B/C/D badge
                    _optionTexts[idx].rectTransform.offsetMin = new Vector2(78f, 6f);
                    _optionTexts[idx].rectTransform.offsetMax = new Vector2(-18f, -6f);

                    RectTransform letterBadge = UiFactory.CreatePanel("LetterBadge", optBtn.transform, new Color(1f, 1f, 1f, 0.24f), rounded);
                    letterBadge.anchorMin = new Vector2(0f, 0.5f);
                    letterBadge.anchorMax = new Vector2(0f, 0.5f);
                    letterBadge.anchoredPosition = new Vector2(48f, 0f);
                    letterBadge.sizeDelta = new Vector2(60f, 64f);

                    TextMeshProUGUI letterTxt = UiFactory.CreateText("LetterTxt", letterBadge, optLetters[idx], 32f, NaturePalette.White);
                    letterTxt.rectTransform.anchorMin = Vector2.zero;
                    letterTxt.rectTransform.anchorMax = Vector2.one;

                    LayoutElement optLe = optBtn.gameObject.AddComponent<LayoutElement>();
                    optLe.minWidth = 140f;
                    optLe.flexibleWidth = 1f;
                    optBtn.onClick.AddListener(() => SubmitOptionByIndex(idx));
                    _optionButtons[idx] = optBtn;
                }
            }

            // Floating Feedback Toast Pill (Replaces raw text sitting on the ground!)
            RectTransform feedbackSlot = UiFactory.CreatePanel("FeedbackSlot", leftZone, Color.clear);
            LayoutElement fbLe = feedbackSlot.gameObject.AddComponent<LayoutElement>();
            fbLe.preferredHeight = 58f;

            _feedbackToast = UiFactory.CreateStretchPanel("FeedbackToast", feedbackSlot, Color.clear);
            RectTransform fbLip = UiFactory.CreateStretchPanel("ToastLip", _feedbackToast, NaturePalette.OpMulDark, rounded);
            fbLip.offsetMin = new Vector2(0f, -6f);
            fbLip.offsetMax = new Vector2(0f, -3f);
            _feedbackToastLip = fbLip.GetComponent<UnityEngine.UI.Image>();

            RectTransform fbBg = UiFactory.CreateStretchPanel("ToastFace", _feedbackToast, NaturePalette.CorrectGreen, rounded);
            _feedbackToastBg = fbBg.GetComponent<UnityEngine.UI.Image>();

            _feedbackText = UiFactory.CreateText("FeedbackText", fbBg, string.Empty, 26f, NaturePalette.White, FontStyles.Bold, TextAlignmentOptions.Center);
            _feedbackText.rectTransform.anchorMin = Vector2.zero;
            _feedbackText.rectTransform.anchorMax = Vector2.one;
            _feedbackToast.gameObject.SetActive(false);

            // Right Companion Zone with Stage Pedestal, Ambient Stars, & Companion Name Pill
            RectTransform rightZone = UiFactory.CreatePanel("RightCompanionZone", _playPanel, Color.clear);
            rightZone.anchorMin = new Vector2(0.58f, 0.08f);
            rightZone.anchorMax = new Vector2(1f, 0.82f);
            rightZone.offsetMin = Vector2.zero;
            rightZone.offsetMax = Vector2.zero;

            // Grounded Stage Shadow & Island Pedestal under Character
            RectTransform stageOuterShadow = UiFactory.CreatePanel("StageOuterShadow", rightZone, new Color(0f, 0f, 0f, 0.16f), circle);
            stageOuterShadow.anchoredPosition = new Vector2(0f, -152f);
            stageOuterShadow.sizeDelta = new Vector2(440f, 76f);

            RectTransform stageInnerRim = UiFactory.CreatePanel("StageInnerRim", rightZone, new Color(1f, 1f, 1f, 0.22f), circle);
            stageInnerRim.anchoredPosition = new Vector2(0f, -144f);
            stageInnerRim.sizeDelta = new Vector2(390f, 58f);

            // Ambient Decorative Sparkle Stars around the Stage
            Vector2[] decoStarOffsets =
            {
                new Vector2(-175f, 130f),
                new Vector2(175f, 145f),
                new Vector2(-190f, -30f),
                new Vector2(190f, -10f)
            };
            for (int i = 0; i < decoStarOffsets.Length; i++)
            {
                RectTransform ds = UiFactory.CreatePanel($"StageSparkle_{i}", rightZone, new Color(1f, 0.95f, 0.55f, 0.55f), star);
                ds.anchoredPosition = decoStarOffsets[i];
                ds.sizeDelta = new Vector2(i % 2 == 0 ? 28f : 22f, i % 2 == 0 ? 28f : 22f);
            }

            var charRootGo = new GameObject("CharacterRoot", typeof(RectTransform));
            charRootGo.transform.SetParent(rightZone, false);
            var charRoot = (RectTransform)charRootGo.transform;
            charRoot.sizeDelta = new Vector2(420f, 420f);
            charRoot.anchoredPosition = new Vector2(0f, -8f);

            // Companion Name & Status Pill below Stage
            RectTransform compPillLip = UiFactory.CreatePanel("CompanionPillLip", rightZone, new Color(0f, 0f, 0f, 0.22f), rounded);
            compPillLip.anchoredPosition = new Vector2(0f, -218f);
            compPillLip.sizeDelta = new Vector2(390f, 54f);

            RectTransform compPill = UiFactory.CreatePanel("CompanionNamePill", rightZone, NaturePalette.CardSurface, rounded);
            compPill.anchoredPosition = new Vector2(0f, -212f);
            compPill.sizeDelta = new Vector2(390f, 54f);

            RectTransform moodDot = UiFactory.CreatePanel("MoodDot", compPill, NaturePalette.GoldStar, circle);
            moodDot.anchorMin = new Vector2(0f, 0.5f);
            moodDot.anchorMax = new Vector2(0f, 0.5f);
            moodDot.anchoredPosition = new Vector2(28f, 0f);
            moodDot.sizeDelta = new Vector2(22f, 22f);
            _companionMoodDot = moodDot.GetComponent<UnityEngine.UI.Image>();

            _companionTitleText = UiFactory.CreateText("Txt", compPill, "Teman Alam: Gunung Merapi", 22f, NaturePalette.InkDark);
            _companionTitleText.rectTransform.anchorMin = Vector2.zero;
            _companionTitleText.rectTransform.anchorMax = Vector2.one;
            _companionTitleText.rectTransform.offsetMin = new Vector2(46f, 0f);
            _companionTitleText.rectTransform.offsetMax = new Vector2(-12f, 0f);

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

        private static string GetCompanionDisplayName(NatureThemeKind theme)
        {
            switch (theme)
            {
                case NatureThemeKind.Volcano: return "Teman Alam: Gunung Merapi";
                case NatureThemeKind.StormTree: return "Teman Alam: Pohon Rindang";
                case NatureThemeKind.Tornado: return "Teman Alam: Awan Tornado";
                case NatureThemeKind.Earthquake: return "Teman Alam: Bukit Hijau";
                default: return "Teman Alam";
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
