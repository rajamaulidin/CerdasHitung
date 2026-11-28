using System;
using System.Collections.Generic;

namespace CerdasHitung.Quiz
{
    /// <summary>
    /// Procedural elementary-school math question generator guaranteeing whole-number division,
    /// non-negative subtraction, and 4 unique answer choices.
    /// </summary>
    public sealed class MathQuestionGenerator : IQuestionGenerator
    {
        private readonly Random _rng;

        private static readonly MathOperation[] BasicOperations =
        {
            MathOperation.Add,
            MathOperation.Subtract,
            MathOperation.Multiply,
            MathOperation.Divide
        };

        public MathQuestionGenerator(Random rng = null)
        {
            _rng = rng ?? new Random();
        }

        public MathQuestion Generate(MathOperation operation, DifficultyLevel difficulty)
        {
            MathOperation resolvedOp = operation == MathOperation.Mixed
                ? BasicOperations[_rng.Next(BasicOperations.Length)]
                : operation;

            int left;
            int right;
            int answer;
            string symbol;

            switch (resolvedOp)
            {
                case MathOperation.Add:
                    GetAddSubRange(difficulty, out int addMin, out int addMax);
                    left = _rng.Next(addMin, addMax + 1);
                    right = _rng.Next(addMin, addMax + 1);
                    answer = left + right;
                    symbol = "+";
                    break;

                case MathOperation.Subtract:
                    GetAddSubRange(difficulty, out int subMin, out int subMax);
                    left = _rng.Next(subMin, subMax + 1);
                    right = _rng.Next(subMin, subMax + 1);
                    if (left < right)
                    {
                        (left, right) = (right, left);
                    }
                    answer = left - right;
                    symbol = "−";
                    break;

                case MathOperation.Multiply:
                    GetMulDivRange(difficulty, out int mulMin, out int mulMax);
                    left = _rng.Next(mulMin, mulMax + 1);
                    right = _rng.Next(mulMin, mulMax + 1);
                    answer = left * right;
                    symbol = "×";
                    break;

                case MathOperation.Divide:
                    GetMulDivRange(difficulty, out int divMin, out int divMax);
                    right = Math.Max(1, _rng.Next(divMin, divMax + 1));
                    answer = _rng.Next(divMin, divMax + 1);
                    left = right * answer;
                    symbol = "÷";
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
            }

            IReadOnlyList<int> options = BuildUniqueOptions(answer, difficulty);
            return new MathQuestion(left, right, resolvedOp, symbol, answer, options);
        }

        private static void GetAddSubRange(DifficultyLevel difficulty, out int min, out int max)
        {
            switch (difficulty)
            {
                case DifficultyLevel.Easy:
                    min = 1; max = 10;
                    break;
                case DifficultyLevel.Medium:
                    min = 5; max = 50;
                    break;
                case DifficultyLevel.Hard:
                    min = 20; max = 200;
                    break;
                default:
                    min = 1; max = 10;
                    break;
            }
        }

        private static void GetMulDivRange(DifficultyLevel difficulty, out int min, out int max)
        {
            switch (difficulty)
            {
                case DifficultyLevel.Easy:
                    min = 1; max = 5;
                    break;
                case DifficultyLevel.Medium:
                    min = 2; max = 10;
                    break;
                case DifficultyLevel.Hard:
                    min = 3; max = 12;
                    break;
                default:
                    min = 1; max = 5;
                    break;
            }
        }

        private IReadOnlyList<int> BuildUniqueOptions(int correctAnswer, DifficultyLevel difficulty)
        {
            var unique = new HashSet<int> { correctAnswer };
            int spread = difficulty == DifficultyLevel.Easy ? 4 : difficulty == DifficultyLevel.Medium ? 8 : 15;
            int guard = 0;

            while (unique.Count < 4 && guard < 100)
            {
                guard++;
                int offset = _rng.Next(-spread, spread + 1);
                if (offset == 0)
                {
                    offset = guard % 2 == 0 ? 1 : -1;
                }

                int candidate = correctAnswer + offset;
                if (candidate >= 0)
                {
                    unique.Add(candidate);
                }
            }

            int fallback = correctAnswer + 1;
            while (unique.Count < 4)
            {
                unique.Add(fallback++);
            }

            var list = new List<int>(unique);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int swapIdx = _rng.Next(i + 1);
                (list[i], list[swapIdx]) = (list[swapIdx], list[i]);
            }

            return list;
        }
    }
}
