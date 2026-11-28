using CerdasHitung.Quiz;
using NUnit.Framework;

namespace CerdasHitung.Tests
{
    public class QuizSessionTests
    {
        private class StubQuestionGenerator : IQuestionGenerator
        {
            public MathQuestion Generate(MathOperation operation, DifficultyLevel difficulty)
            {
                return new MathQuestion(6, 4, MathOperation.Add, "+", 10, new[] { 8, 10, 11, 12 });
            }
        }

        [Test]
        public void CorrectAnswers_BuildComboAndScore_AndWinWithThreeStars()
        {
            var session = new QuizSession(MathOperation.Add, DifficultyLevel.Easy, false, new StubQuestionGenerator(), 3, 3, 20f);
            session.Start();

            for (int i = 0; i < 3; i++)
            {
                var res = session.SubmitAnswer(10);
                Assert.IsTrue(res.WasProcessed);
                Assert.IsTrue(res.IsCorrect);
                session.AdvanceOrFinish();
            }

            Assert.AreEqual(QuizState.Won, session.State);
            Assert.AreEqual(3, session.Lives);
            Assert.AreEqual(3, session.CorrectCount);
            Assert.AreEqual(3, session.MaxCombo);
            Assert.AreEqual(100 + 120 + 140, session.Score);
            Assert.AreEqual(3, session.CalculateStars());
        }

        [Test]
        public void WrongAnswerAndTimeout_ReduceLives_AndLoseAtZero()
        {
            var session = new QuizSession(MathOperation.Add, DifficultyLevel.Easy, false, new StubQuestionGenerator(), 10, 3, 20f);
            session.Start();

            // 1. Wrong answer
            var r1 = session.SubmitAnswer(8);
            Assert.IsTrue(r1.WasProcessed);
            Assert.IsFalse(r1.IsCorrect);
            Assert.AreEqual(2, session.Lives);
            // Double submit on locked question is ignored
            var rDup = session.SubmitAnswer(10);
            Assert.IsFalse(rDup.WasProcessed);
            session.AdvanceOrFinish();

            // 2. Timeout
            var r2 = session.Tick(20.5f);
            Assert.IsTrue(r2.WasProcessed);
            Assert.IsTrue(r2.TimedOut);
            Assert.AreEqual(1, session.Lives);
            session.AdvanceOrFinish();

            // 3. Final wrong answer -> Lost
            session.SubmitAnswer(12);
            session.AdvanceOrFinish();
            Assert.AreEqual(QuizState.Lost, session.State);
            Assert.AreEqual(0, session.Lives);
            Assert.AreEqual(0, session.CalculateStars());
        }

        [Test]
        public void RelaxedMode_NeverTimesOut()
        {
            var session = new QuizSession(MathOperation.Add, DifficultyLevel.Easy, true, new StubQuestionGenerator(), 10, 3, 20f);
            session.Start();

            var res = session.Tick(999f);
            Assert.IsFalse(res.WasProcessed);
            Assert.AreEqual(3, session.Lives);
            Assert.AreEqual(QuizState.Playing, session.State);
        }

        [Test]
        public void WinningWithOneOrTwoLives_AwardsMatchingStars()
        {
            var s2 = new QuizSession(MathOperation.Add, DifficultyLevel.Easy, false, new StubQuestionGenerator(), 2, 3, 20f);
            s2.Start();
            s2.SubmitAnswer(8); s2.AdvanceOrFinish(); // 2 lives left
            s2.SubmitAnswer(10); s2.AdvanceOrFinish();
            Assert.AreEqual(QuizState.Won, s2.State);
            Assert.AreEqual(2, s2.CalculateStars());

            var s1 = new QuizSession(MathOperation.Add, DifficultyLevel.Easy, false, new StubQuestionGenerator(), 3, 3, 20f);
            s1.Start();
            s1.SubmitAnswer(8); s1.AdvanceOrFinish();
            s1.SubmitAnswer(8); s1.AdvanceOrFinish(); // 1 life left
            s1.SubmitAnswer(10); s1.AdvanceOrFinish();
            Assert.AreEqual(QuizState.Won, s1.State);
            Assert.AreEqual(1, s1.CalculateStars());
        }
    }
}
