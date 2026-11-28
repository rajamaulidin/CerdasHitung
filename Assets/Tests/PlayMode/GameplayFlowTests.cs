using System.Collections;
using CerdasHitung.Core;
using CerdasHitung.Quiz;
using CerdasHitung.UI;
using CerdasHitung.Visuals;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CerdasHitung.Tests.PlayMode
{
    public class GameplayFlowTests
    {
        [UnityTest]
        public IEnumerator FullAppFlow_MenuToSelectToGameplayAndReactions_WorksCleanly()
        {
            var appGo = new GameObject("TestApp", typeof(CerdasHitungApp));
            CerdasHitungApp app = appGo.GetComponent<CerdasHitungApp>();
            yield return null;

            Assert.AreEqual(AppScreen.MainMenu, app.CurrentScreen);
            Assert.NotNull(AudioManager.Instance);
            Assert.Greater(AudioManager.Instance.BgmVolume, 0f);

            // Navigate to SelectQuiz
            app.OpenSelectQuiz();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(AppScreen.SelectQuiz, app.CurrentScreen);

            // Start quiz
            app.StartNewQuiz();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(AppScreen.Gameplay, app.CurrentScreen);
            Assert.NotNull(app.ActiveSession);
            Assert.AreEqual(QuizState.Playing, app.ActiveSession.State);
            Assert.AreEqual(3, app.ActiveSession.Lives);

            // Submit 1 wrong answer -> triggers disaster reaction and reduces life
            MathQuestion q1 = app.ActiveSession.CurrentQuestion;
            int wrongIdx = 0;
            for (int i = 0; i < q1.Options.Count; i++)
            {
                if (q1.Options[i] != q1.CorrectAnswer)
                {
                    wrongIdx = i;
                    break;
                }
            }
            app.SubmitOptionByIndex(wrongIdx);
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.AreEqual(2, app.ActiveSession.Lives);

            // Wait for advance to Question 2
            yield return new WaitForSecondsRealtime(1.1f);
            Assert.AreEqual(2, app.ActiveSession.CurrentQuestionIndex);

            // Submit 1 correct answer -> triggers happy smile reaction and increments score
            MathQuestion q2 = app.ActiveSession.CurrentQuestion;
            int rightIdx = 0;
            for (int i = 0; i < q2.Options.Count; i++)
            {
                if (q2.Options[i] == q2.CorrectAnswer)
                {
                    rightIdx = i;
                    break;
                }
            }
            app.SubmitOptionByIndex(rightIdx);
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.AreEqual(100, app.ActiveSession.Score);
            Assert.AreEqual(1, app.ActiveSession.Combo);

            // Verify right companion zone stays anchored on right (~58%..100%)
            Transform rightZone = appGo.transform.Find("MainCanvas/SceneryRoot/SafeAreaRoot/GameplayPanel/RightCompanionZone");
            Assert.NotNull(rightZone);
            var rt = (RectTransform)rightZone;
            Assert.GreaterOrEqual(rt.anchorMin.x, 0.55f);

            Object.Destroy(appGo);
            yield return null;
        }
    }
}
