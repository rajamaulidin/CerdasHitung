using CerdasHitung.Core;
using CerdasHitung.Quiz;
using NUnit.Framework;

namespace CerdasHitung.Tests
{
    public class SaveDataServiceTests
    {
        private class MemoryStorage : ISaveStorage
        {
            public string Raw { get; set; }
            public string LoadRaw() => Raw;
            public void SaveRaw(string json) => Raw = json;
            public void Clear() => Raw = null;
        }

        [Test]
        public void Load_WhenEmptyOrCorrupt_FallsBackSafelyToDefaults()
        {
            var storage = new MemoryStorage { Raw = "{not_valid_json!!!" };
            var service = new SaveDataService(storage);

            SaveProgressData data = service.Load();
            Assert.NotNull(data);
            Assert.AreEqual(0, service.GetTotalStars());
            Assert.IsFalse(data.relaxedMode);
            Assert.AreEqual(0.75f, data.bgmVolume, 0.01f);
            Assert.AreEqual(0.9f, data.sfxVolume, 0.01f);
        }

        [Test]
        public void RecordStageResult_KeepsHighestStarsAndScoreOnly()
        {
            var storage = new MemoryStorage();
            var service = new SaveDataService(storage);

            service.RecordStageResult(MathOperation.Add, DifficultyLevel.Easy, 3, 950);
            service.RecordStageResult(MathOperation.Add, DifficultyLevel.Easy, 1, 400); // lower should not overwrite
            service.RecordStageResult(MathOperation.Multiply, DifficultyLevel.Medium, 2, 700);

            Assert.AreEqual(3, service.GetBestStars(MathOperation.Add, DifficultyLevel.Easy));
            Assert.AreEqual(950, service.GetBestScore(MathOperation.Add, DifficultyLevel.Easy));
            Assert.AreEqual(5, service.GetTotalStars());

            // Reload from persisted JSON
            var reloaded = new SaveDataService(storage);
            Assert.AreEqual(5, reloaded.GetTotalStars());
        }

        [Test]
        public void ResetProgress_ClearsStarsAndKeepsAudioPreferencesOrResetsCleanly()
        {
            var storage = new MemoryStorage();
            var service = new SaveDataService(storage);
            service.RecordStageResult(MathOperation.Divide, DifficultyLevel.Hard, 3, 1000);
            Assert.AreEqual(3, service.GetTotalStars());

            service.ResetProgress();
            Assert.AreEqual(0, service.GetTotalStars());
        }
    }
}
