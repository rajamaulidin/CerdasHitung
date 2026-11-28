using System;
using UnityEngine;

namespace CerdasHitung.Core
{
    /// <summary>
    /// Procedural PCM audio generator with 5ms fade envelopes so SFX and BGM never click or stay silent.
    /// </summary>
    public static class AudioClipSynthesizer
    {
        private const int SampleRate = 22050;

        public static AudioClip CreateUiClick()
        {
            int samples = (int)(SampleRate * 0.045f);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Envelope(i, samples, 0.005f) * Mathf.Exp(-t * 55f);
                float freq = Mathf.Lerp(780f, 520f, (float)i / samples);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.35f;
            }
            return BuildClip("SFX_Click", data);
        }

        public static AudioClip CreateCorrectBlip()
        {
            int samples = (int)(SampleRate * 0.16f);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Envelope(i, samples, 0.005f) * Mathf.Exp(-t * 10f);
                float freq = Mathf.Lerp(660f, 1180f, (float)i / samples);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.42f;
            }
            return BuildClip("SFX_Correct", data);
        }

        public static AudioClip CreateVictorySting()
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            float noteLen = 0.12f;
            int totalSamples = (int)(SampleRate * (notes.Length * noteLen + 0.18f));
            float[] data = new float[totalSamples];

            for (int n = 0; n < notes.Length; n++)
            {
                int start = (int)(n * noteLen * SampleRate);
                int len = (int)(0.22f * SampleRate);
                for (int j = 0; j < len && start + j < totalSamples; j++)
                {
                    float t = (float)j / SampleRate;
                    float env = Envelope(j, len, 0.006f) * Mathf.Exp(-t * 6.5f);
                    data[start + j] += Mathf.Sin(2f * Mathf.PI * notes[n] * t) * env * 0.32f;
                }
            }
            return BuildClip("SFX_Victory", data);
        }

        public static AudioClip CreateEncourageDown()
        {
            float[] notes = { 440f, 349.23f };
            int totalSamples = (int)(SampleRate * 0.38f);
            float[] data = new float[totalSamples];
            int half = totalSamples / 2;
            for (int i = 0; i < totalSamples; i++)
            {
                float freq = i < half ? notes[0] : notes[1];
                int localIdx = i < half ? i : i - half;
                float t = (float)localIdx / SampleRate;
                float env = Envelope(localIdx, half, 0.006f) * Mathf.Exp(-t * 7f);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.35f;
            }
            return BuildClip("SFX_Encourage", data);
        }

        public static AudioClip CreateVolcanoBoom()
        {
            int samples = (int)(SampleRate * 0.45f);
            float[] data = new float[samples];
            var rng = new System.Random(101);
            float brown = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Envelope(i, samples, 0.008f) * Mathf.Exp(-t * 5.5f);
                brown = Mathf.Clamp(brown * 0.92f + ((float)rng.NextDouble() * 2f - 1f) * 0.18f, -1f, 1f);
                float sub = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(140f, 48f, (float)i / samples) * t);
                data[i] = (sub * 0.5f + brown * 0.5f) * env * 0.45f;
            }
            return BuildClip("SFX_Volcano", data);
        }

        public static AudioClip CreateLightningZap()
        {
            int samples = (int)(SampleRate * 0.32f);
            float[] data = new float[samples];
            var rng = new System.Random(202);
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Envelope(i, samples, 0.005f) * Mathf.Exp(-t * 9f);
                float zap = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(1400f, 180f, (float)i / samples) * t)) * 0.35f;
                float crackle = ((float)rng.NextDouble() * 2f - 1f) * 0.3f;
                data[i] = (zap + crackle) * env * 0.4f;
            }
            return BuildClip("SFX_Lightning", data);
        }

        public static AudioClip CreateTornadoWhoosh()
        {
            int samples = (int)(SampleRate * 0.48f);
            float[] data = new float[samples];
            var rng = new System.Random(303);
            float lp = 0f;
            for (int i = 0; i < samples; i++)
            {
                float p = (float)i / samples;
                float env = Mathf.Sin(Mathf.PI * p) * Envelope(i, samples, 0.01f);
                float white = (float)rng.NextDouble() * 2f - 1f;
                lp = lp * 0.85f + white * 0.15f;
                float swirl = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * 6f * ((float)i / SampleRate));
                data[i] = lp * env * swirl * 0.65f;
            }
            return BuildClip("SFX_Tornado", data);
        }

        public static AudioClip CreateQuakeRumble()
        {
            int samples = (int)(SampleRate * 0.45f);
            float[] data = new float[samples];
            var rng = new System.Random(404);
            float low = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Envelope(i, samples, 0.008f) * Mathf.Exp(-t * 4.5f);
                low = Mathf.Clamp(low * 0.94f + ((float)rng.NextDouble() * 2f - 1f) * 0.14f, -1f, 1f);
                float thud = Mathf.Sin(2f * Mathf.PI * 58f * t);
                data[i] = (thud * 0.55f + low * 0.45f) * env * 0.5f;
            }
            return BuildClip("SFX_Quake", data);
        }

        public static AudioClip CreatePlayfulBgmLoop()
        {
            // Cheerful 8-beat C-major pentatonic melody (4 seconds seamless loop)
            float[] melody = { 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 659.25f, 880.00f, 783.99f };
            float beatSec = 0.5f;
            int totalSamples = (int)(SampleRate * (melody.Length * beatSec));
            float[] data = new float[totalSamples];

            for (int b = 0; b < melody.Length; b++)
            {
                int start = (int)(b * beatSec * SampleRate);
                int len = (int)(beatSec * 0.9f * SampleRate);
                float freq = melody[b];
                for (int j = 0; j < len && start + j < totalSamples; j++)
                {
                    float t = (float)j / SampleRate;
                    float env = Envelope(j, len, 0.01f) * Mathf.Exp(-t * 4.2f);
                    float tone = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f
                               + Mathf.Sin(2f * Mathf.PI * (freq * 0.5f) * t) * 0.3f;
                    data[start + j] += tone * env * 0.18f;
                }
            }
            return BuildClip("BGM_Playful", data);
        }

        private static float Envelope(int index, int totalSamples, float fadeSeconds)
        {
            int fadeSamples = Mathf.Max(1, (int)(SampleRate * fadeSeconds));
            if (index < fadeSamples)
            {
                return (float)index / fadeSamples;
            }
            int remaining = totalSamples - 1 - index;
            if (remaining < fadeSamples)
            {
                return Mathf.Max(0f, (float)remaining / fadeSamples);
            }
            return 1f;
        }

        private static AudioClip BuildClip(string clipName, float[] samples)
        {
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
