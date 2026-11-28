using UnityEngine;

namespace CerdasHitung.Core
{
    public enum DisasterSoundType
    {
        Volcano,
        Lightning,
        Tornado,
        Quake
    }

    /// <summary>
    /// Persistent audio manager using synthesized placeholder clips and gain-layer volume scaling
    /// bound to SaveDataService.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private AudioClip _clickClip;
        private AudioClip _correctClip;
        private AudioClip _victoryClip;
        private AudioClip _encourageClip;
        private AudioClip _volcanoClip;
        private AudioClip _lightningClip;
        private AudioClip _tornadoClip;
        private AudioClip _quakeClip;

        public float BgmVolume { get; private set; } = 0.75f;
        public float SfxVolume { get; private set; } = 0.9f;
        public bool IsPausedDucked { get; private set; }

        public static AudioManager EnsureInstance(SaveDataService saveService = null)
        {
            if (Instance != null)
            {
                return Instance;
            }

            var go = new GameObject("AudioManager");
            DontDestroyOnLoad(go);
            AudioManager mgr = go.AddComponent<AudioManager>();
            if (saveService != null)
            {
                SaveProgressData data = saveService.Load();
                mgr.SetVolumes(data.bgmVolume, data.sfxVolume);
            }
            return mgr;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
            _bgmSource.spatialBlend = 0f;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _clickClip = AudioClipSynthesizer.CreateUiClick();
            _correctClip = AudioClipSynthesizer.CreateCorrectBlip();
            _victoryClip = AudioClipSynthesizer.CreateVictorySting();
            _encourageClip = AudioClipSynthesizer.CreateEncourageDown();
            _volcanoClip = AudioClipSynthesizer.CreateVolcanoBoom();
            _lightningClip = AudioClipSynthesizer.CreateLightningZap();
            _tornadoClip = AudioClipSynthesizer.CreateTornadoWhoosh();
            _quakeClip = AudioClipSynthesizer.CreateQuakeRumble();

            _bgmSource.clip = AudioClipSynthesizer.CreatePlayfulBgmLoop();
            ApplyVolumes();
            _bgmSource.Play();
        }

        public void SetVolumes(float bgmVolume, float sfxVolume)
        {
            BgmVolume = Mathf.Clamp01(bgmVolume);
            SfxVolume = Mathf.Clamp01(sfxVolume);
            ApplyVolumes();
        }

        public void SetPauseDucking(bool ducked)
        {
            IsPausedDucked = ducked;
            ApplyVolumes();
        }

        public void PlayClick() => PlaySfx(_clickClip, 0.85f);

        public void PlayCorrect(int combo)
        {
            _sfxSource.pitch = Mathf.Clamp(1f + (combo - 1) * 0.04f, 0.95f, 1.32f);
            PlaySfx(_correctClip, 1f);
        }

        public void PlayDisaster(DisasterSoundType type)
        {
            _sfxSource.pitch = 1f;
            switch (type)
            {
                case DisasterSoundType.Volcano: PlaySfx(_volcanoClip, 1f); break;
                case DisasterSoundType.Lightning: PlaySfx(_lightningClip, 1f); break;
                case DisasterSoundType.Tornado: PlaySfx(_tornadoClip, 1f); break;
                case DisasterSoundType.Quake: PlaySfx(_quakeClip, 1f); break;
            }
        }

        public void PlayVictory()
        {
            _sfxSource.pitch = 1f;
            PlaySfx(_victoryClip, 1f);
        }

        public void PlayEncourageLose()
        {
            _sfxSource.pitch = 1f;
            PlaySfx(_encourageClip, 0.9f);
        }

        private void PlaySfx(AudioClip clip, float scale)
        {
            if (_sfxSource == null || clip == null)
            {
                return;
            }
            _sfxSource.PlayOneShot(clip, SfxVolume * scale);
        }

        private void ApplyVolumes()
        {
            if (_bgmSource != null)
            {
                _bgmSource.volume = BgmVolume * (IsPausedDucked ? 0.5f : 1f);
            }
            if (_sfxSource != null)
            {
                _sfxSource.volume = SfxVolume;
            }
        }
    }
}
