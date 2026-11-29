using System.Collections;
using CerdasHitung.Core;
using CerdasHitung.Quiz;
using CerdasHitung.UI;
using NUnit.Framework;
using TMPro;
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

            Assert.NotNull(TMP_Settings.instance, "TMP_Settings.instance must be present in Resources.");
            Assert.NotNull(TMP_Settings.defaultFontAsset, "TMP_Settings.defaultFontAsset must be assigned.");
            Assert.AreEqual(1f, TMP_Settings.defaultFontAsset.faceInfo.scale, 0.001f);
            Assert.NotNull(TMP_Settings.defaultFontAsset.atlasTextures);
            Assert.Greater(TMP_Settings.defaultFontAsset.atlasTextures.Length, 0);

            TextMeshProUGUI[] allTexts = appGo.GetComponentsInChildren<TextMeshProUGUI>(true);
            Assert.Greater(allTexts.Length, 10, "UI should construct all TextMeshProUGUI labels.");
            foreach (TextMeshProUGUI tmp in allTexts)
            {
                Assert.NotNull(tmp.font, $"TextMeshProUGUI '{tmp.name}' must resolve a non-null font.");
                Assert.NotNull(tmp.fontSharedMaterial, $"TextMeshProUGUI '{tmp.name}' must resolve a non-null shared material.");
                Assert.IsFalse(tmp.enableAutoSizing, $"TextMeshProUGUI '{tmp.name}' should avoid runtime auto-sizing.");
            }

            Assert.AreEqual(AppScreen.MainMenu, app.CurrentScreen);
            Assert.NotNull(AudioManager.Instance);
            Assert.Greater(AudioManager.Instance.BgmVolume, 0f);
            Assert.NotNull(appGo.transform.Find("MainCanvas/SceneryRoot/RainbowArch"));
            Assert.NotNull(appGo.transform.Find("MainCanvas/SceneryRoot/SmilingSun"));
            Assert.NotNull(appGo.transform.Find("MainCanvas/SceneryRoot/Cloud_0"));
            Assert.NotNull(appGo.transform.Find("MainCanvas/SceneryRoot/SafeAreaRoot/MainMenuPanel/MenuTreeMascot"));
            Assert.NotNull(appGo.transform.Find("MainCanvas/SceneryRoot/SafeAreaRoot/MainMenuPanel/MenuVolcanoMascot"));

            app.OpenSelectQuiz();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(AppScreen.SelectQuiz, app.CurrentScreen);

            Canvas.ForceUpdateCanvases();
            RectTransform opCard = (RectTransform)appGo.transform.Find("MainCanvas/SceneryRoot/SafeAreaRoot/SelectQuizPanel/OpCardsRow/OpCard_Add");
            Assert.NotNull(opCard);
            Assert.Greater(opCard.rect.width, 0f);
            Assert.Greater(opCard.rect.height, 0f);
            Assert.NotNull(opCard.Find("TopTag"));
            Assert.NotNull(opCard.Find("MedallionRing"));
            Assert.NotNull(opCard.Find("ExamplePill"));
            Assert.NotNull(opCard.Find("StarFooter"));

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
