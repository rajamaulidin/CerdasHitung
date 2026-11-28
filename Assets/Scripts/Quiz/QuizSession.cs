using System;

namespace CerdasHitung.Quiz
{
    /// <summary>
    /// Pure C# state machine for a single math quiz stage (10 questions, 3 lives, timer/relaxed mode, combo & stars).
    /// </summary>
    public sealed class QuizSession
    {
        public const int DefaultQuestionsPerStage = 10;
        public const int DefaultMaxLives = 3;
        public const float DefaultTimePerQuestion = 20f;

        private readonly MathOperation _operation;
        private readonly DifficultyLevel _difficulty;
        private readonly IQuestionGenerator _generator;
        private readonly float _timePerQuestion;

        public int TotalQuestions { get; }
        public int MaxLives { get; }
        public bool IsRelaxedMode { get; }

        public int CurrentQuestionIndex { get; private set; }
        public int Lives { get; private set; }
        public int Score { get; private set; }
        public int CorrectCount { get; private set; }
        public int Combo { get; private set; }
        public int MaxCombo { get; private set; }
        public float TimeRemaining { get; private set; }
        public QuizState State { get; private set; } = QuizState.Ready;
        public MathQuestion CurrentQuestion { get; private set; }
        public bool IsQuestionLocked { get; private set; }

        public QuizSession(
            MathOperation operation,
            DifficultyLevel difficulty,
            bool relaxedMode,
            IQuestionGenerator generator = null,
            int totalQuestions = DefaultQuestionsPerStage,
            int maxLives = DefaultMaxLives,
            float timePerQuestion = DefaultTimePerQuestion)
        {
            _operation = operation;
            _difficulty = difficulty;
            IsRelaxedMode = relaxedMode;
            _generator = generator ?? new MathQuestionGenerator();
            TotalQuestions = Math.Max(1, totalQuestions);
            MaxLives = Math.Max(1, maxLives);
            _timePerQuestion = Math.Max(1f, timePerQuestion);
            Lives = MaxLives;
        }

        public void Start()
        {
            CurrentQuestionIndex = 1;
            Lives = MaxLives;
            Score = 0;
            CorrectCount = 0;
            Combo = 0;
            MaxCombo = 0;
            State = QuizState.Playing;
            LoadNextQuestion();
        }

        public void SetPaused(bool paused)
        {
            if (paused && State == QuizState.Playing)
            {
                State = QuizState.Paused;
            }
            else if (!paused && State == QuizState.Paused)
            {
                State = QuizState.Playing;
            }
        }

        public AnswerResult SubmitAnswer(int selectedValue)
        {
            if (State != QuizState.Playing || IsQuestionLocked || CurrentQuestion == null)
            {
                return new AnswerResult(false, false, false, CurrentQuestion?.CorrectAnswer ?? 0);
            }

            IsQuestionLocked = true;
            bool isCorrect = selectedValue == CurrentQuestion.CorrectAnswer;
            ApplyOutcome(isCorrect);
            return new AnswerResult(true, isCorrect, false, CurrentQuestion.CorrectAnswer);
        }

        public AnswerResult Tick(float deltaTime)
        {
            if (State != QuizState.Playing || IsRelaxedMode || IsQuestionLocked || CurrentQuestion == null)
            {
                return new AnswerResult(false, false, false, CurrentQuestion?.CorrectAnswer ?? 0);
            }

            TimeRemaining -= Math.Max(0f, deltaTime);
            if (TimeRemaining > 0f)
            {
                return new AnswerResult(false, false, false, CurrentQuestion.CorrectAnswer);
            }

            TimeRemaining = 0f;
            IsQuestionLocked = true;
            ApplyOutcome(false);
            return new AnswerResult(true, false, true, CurrentQuestion.CorrectAnswer);
        }

        public void AdvanceOrFinish()
        {
            if (State != QuizState.Playing)
            {
                return;
            }

            if (Lives <= 0)
            {
                State = QuizState.Lost;
                return;
            }

            if (CurrentQuestionIndex >= TotalQuestions)
            {
                State = QuizState.Won;
                return;
            }

            CurrentQuestionIndex++;
            LoadNextQuestion();
        }

        public int CalculateStars()
        {
            if (State != QuizState.Won)
            {
                return 0;
            }

            if (Lives >= MaxLives)
            {
                return 3;
            }

            return Lives == 2 ? 2 : 1;
        }

        private void LoadNextQuestion()
        {
            IsQuestionLocked = false;
            TimeRemaining = _timePerQuestion;
            CurrentQuestion = _generator.Generate(_operation, _difficulty);
        }

        private void ApplyOutcome(bool isCorrect)
        {
            if (isCorrect)
            {
                CorrectCount++;
                Combo++;
                if (Combo > MaxCombo)
                {
                    MaxCombo = Combo;
                }
                Score += 100 + (Combo - 1) * 20;
            }
            else
            {
                Lives = Math.Max(0, Lives - 1);
                Combo = 0;
            }
        }
    }
}
