using System.Collections;
using CerdasHitung.Core;
using CerdasHitung.Quiz;
using CerdasHitung.UI;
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

            app.OpenSelectQuiz();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(AppScreen.SelectQuiz, app.CurrentScreen);

            Canvas.ForceUpdateCanvases();
            RectTransform opCard = (RectTransform)appGo.transform.Find("MainCanvas/SceneryRoot/SafeAreaRoot/SelectQuizPanel/OpCardsRow/OpCard_Add");
            Assert.NotNull(opCard);
            Assert.Greater(opCard.rect.width, 0f);
            Assert.Greater(opCard.rect.height, 0f);

            app.StartNewQuiz();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(AppScreen.Gameplay, app.CurrentScreen);
            Assert.NotNull(app.ActiveSession);
            Assert.AreEqual(QuizState.Playing, app.ActiveSession.State);
            Assert.AreEqual(3, app.ActiveSession.Lives);

            Canvas.ForceUpdateCanvases();
            RectTransform optBtn = (RectTransform)appGo.transform.Find("MainCanvas/SceneryRoot/SafeAreaRoot/GameplayPanel/LeftQuizZone/OptionsGrid/OptionsRow_0/Option_0");
            Assert.NotNull(optBtn);
            Assert.Greater(optBtn.rect.width, 0f);
            Assert.Greater(optBtn.rect.height, 0f);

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

            yield return new WaitForSecondsRealtime(1.1f);
            Assert.AreEqual(2, app.ActiveSession.CurrentQuestionIndex);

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

            Transform rightZone = appGo.transform.Find("MainCanvas/SceneryRoot/SafeAreaRoot/GameplayPanel/RightCompanionZone");
            Assert.NotNull(rightZone);
            var rt = (RectTransform)rightZone;
            Assert.GreaterOrEqual(rt.anchorMin.x, 0.55f);

            Object.Destroy(appGo);
            yield return null;
        }
    }
}
