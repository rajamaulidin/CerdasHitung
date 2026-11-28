using System;
using System.Collections.Generic;

namespace CerdasHitung.Quiz
{
    public enum MathOperation
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Mixed
    }

    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }

    public enum QuizState
    {
        Ready,
        Playing,
        Paused,
        Won,
        Lost
    }

    public sealed class MathQuestion
    {
        public int LeftOperand { get; }
        public int RightOperand { get; }
        public MathOperation Operation { get; }
        public string OperatorSymbol { get; }
        public int CorrectAnswer { get; }
        public IReadOnlyList<int> Options { get; }

        public MathQuestion(
            int leftOperand,
            int rightOperand,
            MathOperation operation,
            string operatorSymbol,
            int correctAnswer,
            IReadOnlyList<int> options)
        {
            LeftOperand = leftOperand;
            RightOperand = rightOperand;
            Operation = operation;
            OperatorSymbol = operatorSymbol;
            CorrectAnswer = correctAnswer;
            Options = options ?? Array.Empty<int>();
        }
    }

    public readonly struct AnswerResult
    {
        public bool WasProcessed { get; }
        public bool IsCorrect { get; }
        public bool TimedOut { get; }
        public int CorrectAnswer { get; }

        public AnswerResult(bool wasProcessed, bool isCorrect, bool timedOut, int correctAnswer)
        {
            WasProcessed = wasProcessed;
            IsCorrect = isCorrect;
            TimedOut = timedOut;
            CorrectAnswer = correctAnswer;
        }
    }

    public interface IQuestionGenerator
    {
        MathQuestion Generate(MathOperation operation, DifficultyLevel difficulty);
    }
}
