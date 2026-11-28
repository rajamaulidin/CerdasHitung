using System.Collections.Generic;
using CerdasHitung.Quiz;
using NUnit.Framework;

namespace CerdasHitung.Tests
{
    public class MathQuestionGeneratorTests
    {
        private MathQuestionGenerator _generator;

        [SetUp]
        public void SetUp()
        {
            _generator = new MathQuestionGenerator(new System.Random(42));
        }

        [Test]
        public void Generate_AddEasy_ProducesOperandsInRangeAndValidOptions()
        {
            for (int i = 0; i < 50; i++)
            {
                MathQuestion q = _generator.Generate(MathOperation.Add, DifficultyLevel.Easy);
                Assert.AreEqual(MathOperation.Add, q.Operation);
                Assert.AreEqual("+", q.OperatorSymbol);
                Assert.That(q.LeftOperand, Is.InRange(1, 10));
                Assert.That(q.RightOperand, Is.InRange(1, 10));
                Assert.AreEqual(q.LeftOperand + q.RightOperand, q.CorrectAnswer);
                AssertValidOptions(q);
            }
        }

        [Test]
        public void Generate_Subtract_NeverProducesNegativeAnswer()
        {
            foreach (DifficultyLevel diff in new[] { DifficultyLevel.Easy, DifficultyLevel.Medium, DifficultyLevel.Hard })
            {
                for (int i = 0; i < 40; i++)
                {
                    MathQuestion q = _generator.Generate(MathOperation.Subtract, diff);
                    Assert.AreEqual(MathOperation.Subtract, q.Operation);
                    Assert.AreEqual("−", q.OperatorSymbol);
                    Assert.GreaterOrEqual(q.LeftOperand, q.RightOperand);
                    Assert.GreaterOrEqual(q.CorrectAnswer, 0);
                    AssertValidOptions(q);
                }
            }
        }

        [Test]
        public void Generate_Divide_AlwaysProducesExactIntegerAndNonZeroDivisor()
        {
            foreach (DifficultyLevel diff in new[] { DifficultyLevel.Easy, DifficultyLevel.Medium, DifficultyLevel.Hard })
            {
                for (int i = 0; i < 50; i++)
                {
                    MathQuestion q = _generator.Generate(MathOperation.Divide, diff);
                    Assert.AreEqual(MathOperation.Divide, q.Operation);
                    Assert.AreEqual("÷", q.OperatorSymbol);
                    Assert.Greater(q.RightOperand, 0);
                    Assert.AreEqual(0, q.LeftOperand % q.RightOperand);
                    Assert.AreEqual(q.LeftOperand / q.RightOperand, q.CorrectAnswer);
                    Assert.GreaterOrEqual(q.CorrectAnswer, 1);
                    AssertValidOptions(q);
                }
            }
        }

        [Test]
        public void Generate_Multiply_ProducesAccurateProduct()
        {
            for (int i = 0; i < 40; i++)
            {
                MathQuestion q = _generator.Generate(MathOperation.Multiply, DifficultyLevel.Medium);
                Assert.AreEqual(MathOperation.Multiply, q.Operation);
                Assert.AreEqual("×", q.OperatorSymbol);
                Assert.AreEqual(q.LeftOperand * q.RightOperand, q.CorrectAnswer);
                AssertValidOptions(q);
            }
        }

        [Test]
        public void Generate_Mixed_CoversAllFourBasicOperations()
        {
            var seen = new HashSet<MathOperation>();
            for (int i = 0; i < 100; i++)
            {
                MathQuestion q = _generator.Generate(MathOperation.Mixed, DifficultyLevel.Medium);
                Assert.AreNotEqual(MathOperation.Mixed, q.Operation);
                seen.Add(q.Operation);
                AssertValidOptions(q);
            }

            Assert.IsTrue(seen.Contains(MathOperation.Add));
            Assert.IsTrue(seen.Contains(MathOperation.Subtract));
            Assert.IsTrue(seen.Contains(MathOperation.Multiply));
            Assert.IsTrue(seen.Contains(MathOperation.Divide));
        }

        private static void AssertValidOptions(MathQuestion q)
        {
            Assert.AreEqual(4, q.Options.Count);
            var unique = new HashSet<int>(q.Options);
            Assert.AreEqual(4, unique.Count, "Options must contain 4 distinct values.");
            Assert.IsTrue(unique.Contains(q.CorrectAnswer), "Options must contain the correct answer.");
            foreach (int opt in q.Options)
            {
                Assert.GreaterOrEqual(opt, 0, "Options for elementary quiz should be non-negative.");
            }
        }
    }
}
