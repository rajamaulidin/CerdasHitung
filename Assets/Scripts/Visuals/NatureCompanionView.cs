using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CerdasHitung.Visuals
{
    public enum NatureThemeKind
    {
        Volcano,
        StormTree,
        Tornado,
        Earthquake
    }

    /// <summary>
    /// Renders and animates the 4 flat-cute reactive nature companions (Volcano, StormTree, Tornado, Earthquake)
    /// on the right side of the Gameplay screen: smiling on correct answers, reacting on wrong answers.
    /// </summary>
    public sealed class NatureCompanionView : MonoBehaviour
    {
        private Image _skyBg;
        private Image _backHill;
        private Image _groundTop;
        private Image _groundBot;
        private RectTransform _characterRoot;
        private ScreenShakeEffect _shakeRoot;

        private GameObject _volcanoRoot;
        private GameObject _volcanoEruptFx;
        private RectTransform _volcanoLavaParticlesRoot;
        private GameObject _volcanoFaceNormal;
        private GameObject _volcanoFaceHappy;
        private GameObject _volcanoFaceAngry;

        private GameObject _treeRoot;
        private GameObject _treeLightningFx;
        private GameObject _treeFaceNormal;
        private GameObject _treeFaceHappy;
        private GameObject _treeFaceShock;

        private GameObject _tornadoRoot;
        private RectTransform _tornadoFunnel;
        private GameObject _tornadoDebrisFx;
        private GameObject _tornadoFaceNormal;
        private GameObject _tornadoFaceHappy;
        private GameObject _tornadoFaceAngry;

        private GameObject _quakeRoot;
        private GameObject _quakeCracksFx;
        private GameObject _quakeFaceNormal;
        private GameObject _quakeFaceHappy;
        private GameObject _quakeFaceDizzy;

        private GameObject _happySparkles;
        private readonly List<RectTransform> _dynamicParticles = new List<RectTransform>();
        private Coroutine _animRoutine;
        private Coroutine _idleRoutine;
        private NatureThemeKind _currentTheme;

        public void Initialize(Image skyBg, Image backHill, Image groundTop, Image groundBot, RectTransform characterRoot, ScreenShakeEffect shakeRoot)
        {
            _skyBg = skyBg;
            _backHill = backHill;
            _groundTop = groundTop;
            _groundBot = groundBot;
            _characterRoot = characterRoot;
            _shakeRoot = shakeRoot;

            BuildAllCharacters();
            SetTheme(NatureThemeKind.Volcano);
            _idleRoutine = StartCoroutine(IdleBobLoop());
        }

        public void SetTheme(NatureThemeKind theme)
        {
            _currentTheme = theme;
            if (_animRoutine != null)
            {
                StopCoroutine(_animRoutine);
                _animRoutine = null;
            }
            ClearDynamicFx();
            _characterRoot.localScale = Vector3.one;
            _characterRoot.localRotation = Quaternion.identity;

            switch (theme)
            {
                case NatureThemeKind.Volcano:
                    ApplyPalette(NaturePalette.VolcanoSky, NaturePalette.VolcanoHill, NaturePalette.VolcanoGroundTop, NaturePalette.VolcanoGroundBot);
                    break;
                case NatureThemeKind.StormTree:
                    ApplyPalette(NaturePalette.TreeSky, NaturePalette.TreeHill, NaturePalette.TreeGroundTop, NaturePalette.TreeGroundBot);
                    break;
                case NatureThemeKind.Tornado:
                    ApplyPalette(NaturePalette.TornadoSky, NaturePalette.TornadoHill, NaturePalette.TornadoGroundTop, NaturePalette.TornadoGroundBot);
                    break;
                case NatureThemeKind.Earthquake:
                    ApplyPalette(NaturePalette.QuakeSky, NaturePalette.QuakeHill, NaturePalette.QuakeGroundTop, NaturePalette.QuakeGroundBot);
                    break;
            }

            _volcanoRoot.SetActive(theme == NatureThemeKind.Volcano);
            _treeRoot.SetActive(theme == NatureThemeKind.StormTree);
            _tornadoRoot.SetActive(theme == NatureThemeKind.Tornado);
            _quakeRoot.SetActive(theme == NatureThemeKind.Earthquake);

            ResetFacesToIdle();
        }

        public void PlayHappySmile()
        {
            if (_animRoutine != null) StopCoroutine(_animRoutine);
            _animRoutine = StartCoroutine(HappyRoutine());
        }

        public void PlayDisasterReact()
        {
            if (_animRoutine != null) StopCoroutine(_animRoutine);
            _animRoutine = StartCoroutine(DisasterRoutine());
        }

        private void ApplyPalette(Color sky, Color hill, Color gTop, Color gBot)
        {
            if (_skyBg != null) _skyBg.color = sky;
            if (_backHill != null) _backHill.color = hill;
            if (_groundTop != null) _groundTop.color = gTop;
            if (_groundBot != null) _groundBot.color = gBot;
        }

        private void ResetFacesToIdle()
        {
            _happySparkles.SetActive(false);

            _volcanoEruptFx.SetActive(false);
            _volcanoFaceNormal.SetActive(true);
            _volcanoFaceHappy.SetActive(false);
            _volcanoFaceAngry.SetActive(false);

            _treeLightningFx.SetActive(false);
            _treeFaceNormal.SetActive(true);
            _treeFaceHappy.SetActive(false);
            _treeFaceShock.SetActive(false);

            _tornadoDebrisFx.SetActive(false);
            _tornadoFaceNormal.SetActive(true);
            _tornadoFaceHappy.SetActive(false);
            _tornadoFaceAngry.SetActive(false);
            _tornadoFunnel.localScale = Vector3.one;

            _quakeCracksFx.SetActive(false);
            _quakeFaceNormal.SetActive(true);
            _quakeFaceHappy.SetActive(false);
            _quakeFaceDizzy.SetActive(false);
        }

        private IEnumerator HappyRoutine()
        {
            ResetFacesToIdle();
            _happySparkles.SetActive(true);

            switch (_currentTheme)
            {
                case NatureThemeKind.Volcano:
                    _volcanoFaceNormal.SetActive(false);
                    _volcanoFaceHappy.SetActive(true);
                    break;
                case NatureThemeKind.StormTree:
                    _treeFaceNormal.SetActive(false);
                    _treeFaceHappy.SetActive(true);
                    break;
                case NatureThemeKind.Tornado:
                    _tornadoFaceNormal.SetActive(false);
                    _tornadoFaceHappy.SetActive(true);
                    break;
                case NatureThemeKind.Earthquake:
                    _quakeFaceNormal.SetActive(false);
                    _quakeFaceHappy.SetActive(true);
                    break;
            }

            yield return Ease.PunchScale(_characterRoot, Vector3.one, 1.12f, 0.38f);
        }

        private IEnumerator DisasterRoutine()
        {
            ResetFacesToIdle();

            if (_currentTheme == NatureThemeKind.Volcano)
            {
                _volcanoFaceNormal.SetActive(false);
                _volcanoFaceAngry.SetActive(true);
                _volcanoEruptFx.SetActive(true);
                _shakeRoot?.Trigger(14f, 0.42f);
                SpawnBurstParticles(_volcanoLavaParticlesRoot, NaturePalette.VolcanoLava, NaturePalette.GoldStar, 10, new Vector2(0f, 160f));
                yield return Ease.PunchScale(_characterRoot, Vector3.one, 1.14f, 0.35f);
            }
            else if (_currentTheme == NatureThemeKind.StormTree)
            {
                _treeFaceNormal.SetActive(false);
                _treeFaceShock.SetActive(true);
                _treeLightningFx.SetActive(true);
                _shakeRoot?.Trigger(10f, 0.3f);
                SpawnBurstParticles(_characterRoot, NaturePalette.TreeLeaf, NaturePalette.LightningYellow, 8, new Vector2(0f, 80f));
                for (int i = 0; i < 4; i++)
                {
                    _treeLightningFx.SetActive(i % 2 == 0);
                    _characterRoot.localRotation = Quaternion.Euler(0, 0, i % 2 == 0 ? 4f : -4f);
                    yield return new WaitForSecondsRealtime(0.08f);
                }
                _treeLightningFx.SetActive(true);
                _characterRoot.localRotation = Quaternion.identity;
            }
            else if (_currentTheme == NatureThemeKind.Tornado)
            {
                _tornadoFaceNormal.SetActive(false);
                _tornadoFaceAngry.SetActive(true);
                _tornadoDebrisFx.SetActive(true);
                SpawnBurstParticles(_characterRoot, NaturePalette.TreeLeaf, NaturePalette.TornadoMid, 10, new Vector2(0f, 30f));
                float elapsed = 0f;
                while (elapsed < 0.7f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float s = 1f + Mathf.Sin(elapsed * 26f) * 0.12f;
                    _tornadoFunnel.localScale = new Vector3(s, 1f, 1f);
                    _tornadoFunnel.anchoredPosition = new Vector2(Mathf.Cos(elapsed * 26f) * 14f, 0f);
                    yield return null;
                }
                _tornadoFunnel.localScale = Vector3.one;
                _tornadoFunnel.anchoredPosition = Vector2.zero;
            }
            else if (_currentTheme == NatureThemeKind.Earthquake)
            {
                _quakeFaceNormal.SetActive(false);
                _quakeFaceDizzy.SetActive(true);
                _quakeCracksFx.SetActive(true);
                _shakeRoot?.Trigger(22f, 0.55f);
                SpawnBurstParticles(_characterRoot, NaturePalette.QuakeStone, NaturePalette.QuakeCrack, 8, new Vector2(0f, 40f));
                yield return Ease.PunchScale(_characterRoot, Vector3.one, 0.92f, 0.35f);
            }
        }

        private IEnumerator IdleBobLoop()
        {
            float t = 0f;
            while (true)
            {
                t += Time.unscaledDeltaTime;
                if (_animRoutine == null && _characterRoot != null)
                {
                    float y = Mathf.Sin(t * 2.2f) * 6f;
                    _characterRoot.anchoredPosition = new Vector2(_characterRoot.anchoredPosition.x, y);
                }
                yield return null;
            }
        }

        private void SpawnBurstParticles(RectTransform parent, Color primary, Color secondary, int count, Vector2 origin)
        {
            ClearDynamicFx();
            Sprite circle = ProceduralSpriteFactory.GetCircle(64);
            for (int i = 0; i < count; i++)
            {
                RectTransform p = CreateImage("FxParticle", parent, circle, i % 2 == 0 ? primary : secondary, new Vector2(24, 24), origin);
                _dynamicParticles.Add(p);
                float angle = (i / (float)count) * Mathf.PI * 1.4f + 0.35f;
                float speed = 150f + (i % 3) * 70f;
                StartCoroutine(AnimateParticle(p, new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed + 120f)));
            }
        }

        private IEnumerator AnimateParticle(RectTransform p, Vector2 velocity)
        {
            float elapsed = 0f;
            const float life = 0.65f;
            Vector2 pos = p.anchoredPosition;
            while (elapsed < life && p != null)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                velocity.y -= 420f * dt;
                pos += velocity * dt;
                p.anchoredPosition = pos;
                float s = 1f - Mathf.Clamp01(elapsed / life);
                p.localScale = Vector3.one * s;
                yield return null;
            }
            if (p != null) Destroy(p.gameObject);
        }

        private void ClearDynamicFx()
        {
            foreach (RectTransform rt in _dynamicParticles)
            {
                if (rt != null) Destroy(rt.gameObject);
            }
            _dynamicParticles.Clear();
        }

        private void BuildAllCharacters()
        {
            Sprite rounded = ProceduralSpriteFactory.GetRoundedRect(128, 28f);
            Sprite circle = ProceduralSpriteFactory.GetCircle(128);
            Sprite trap = ProceduralSpriteFactory.GetTrapezoid(256, 220, 0.45f);
            Sprite star = ProceduralSpriteFactory.GetStar(96);
            Sprite bolt = ProceduralSpriteFactory.GetLightningBolt(96, 192);

            _happySparkles = new GameObject("HappySparkles", typeof(RectTransform));
            _happySparkles.transform.SetParent(_characterRoot, false);
            CreateImage("StarL", (RectTransform)_happySparkles.transform, star, NaturePalette.GoldStar, new Vector2(44, 44), new Vector2(-150, 145));
            CreateImage("StarR", (RectTransform)_happySparkles.transform, star, NaturePalette.GoldStar, new Vector2(40, 40), new Vector2(155, 130));
            _happySparkles.SetActive(false);

            BuildVolcano(rounded, circle, trap);
            BuildStormTree(rounded, circle, bolt);
            BuildTornado(circle, rounded);
            BuildQuakeHill(circle, rounded);
        }

        private void BuildVolcano(Sprite rounded, Sprite circle, Sprite trap)
        {
            _volcanoRoot = CreateContainer("Char_Volcano", _characterRoot);
            RectTransform rt = (RectTransform)_volcanoRoot.transform;

            _volcanoLavaParticlesRoot = (RectTransform)CreateContainer("VolcanoErupt", rt).transform;
            _volcanoEruptFx = _volcanoLavaParticlesRoot.gameObject;
            CreateImage("JetL", _volcanoLavaParticlesRoot, rounded, NaturePalette.VolcanoLava, new Vector2(28, 95), new Vector2(-42, 165)).localRotation = Quaternion.Euler(0, 0, 24);
            CreateImage("JetC", _volcanoLavaParticlesRoot, rounded, NaturePalette.GoldStar, new Vector2(26, 115), new Vector2(0, 180));
            CreateImage("JetR", _volcanoLavaParticlesRoot, rounded, NaturePalette.OpAdd, new Vector2(28, 95), new Vector2(42, 165)).localRotation = Quaternion.Euler(0, 0, -24);

            // Little cute arms
            CreateImage("ArmL", rt, rounded, NaturePalette.VolcanoBody, new Vector2(56, 18), new Vector2(-120, -10)).localRotation = Quaternion.Euler(0, 0, 32);
            CreateImage("ArmR", rt, rounded, NaturePalette.VolcanoBody, new Vector2(56, 18), new Vector2(120, -10)).localRotation = Quaternion.Euler(0, 0, -32);

            // Volcano Cone + Lava Cap + Crater
            CreateImage("Body", rt, trap, NaturePalette.VolcanoBody, new Vector2(320, 280), new Vector2(0, -30));
            CreateImage("LavaCap", rt, rounded, NaturePalette.VolcanoLava, new Vector2(180, 62), new Vector2(0, 96));
            CreateImage("LavaDripL", rt, rounded, NaturePalette.VolcanoLava, new Vector2(24, 52), new Vector2(-56, 62));
            CreateImage("LavaDripR", rt, rounded, NaturePalette.VolcanoLava, new Vector2(24, 62), new Vector2(48, 56));
            CreateImage("Crater", rt, rounded, NaturePalette.VolcanoGroundBot, new Vector2(96, 16), new Vector2(0, 108));

            BuildFaces(rt, new Vector2(0, -15), out _volcanoFaceNormal, out _volcanoFaceHappy, out _volcanoFaceAngry, circle, rounded);
        }

        private void BuildStormTree(Sprite rounded, Sprite circle, Sprite bolt)
        {
            _treeRoot = CreateContainer("Char_Tree", _characterRoot);
            RectTransform rt = (RectTransform)_treeRoot.transform;

            // Trunk & branches
            CreateImage("Trunk", rt, rounded, NaturePalette.TreeTrunk, new Vector2(26, 125), new Vector2(0, -125));
            CreateImage("BranchL", rt, rounded, NaturePalette.TreeTrunk, new Vector2(16, 60), new Vector2(-26, -86)).localRotation = Quaternion.Euler(0, 0, 42);
            CreateImage("BranchR", rt, rounded, NaturePalette.TreeTrunk, new Vector2(16, 60), new Vector2(26, -86)).localRotation = Quaternion.Euler(0, 0, -42);

            // Cute arms
            CreateImage("ArmL", rt, rounded, NaturePalette.TreeLeaf, new Vector2(55, 18), new Vector2(-95, 10)).localRotation = Quaternion.Euler(0, 0, -25);
            CreateImage("ArmR", rt, rounded, NaturePalette.TreeLeaf, new Vector2(55, 18), new Vector2(95, 10)).localRotation = Quaternion.Euler(0, 0, 25);

            // Tall cute canopy + cute hat (inspired by reference image!)
            CreateImage("Canopy", rt, rounded, NaturePalette.TreeLeaf, new Vector2(156, 265), new Vector2(0, 32));
            CreateImage("HatBrim", rt, rounded, NaturePalette.InkDark, new Vector2(76, 16), new Vector2(0, 168));
            CreateImage("HatTop", rt, rounded, NaturePalette.OpSub, new Vector2(44, 28), new Vector2(0, 184));

            // Storm cloud + lightning FX
            _treeLightningFx = CreateContainer("TreeLightning", rt);
            RectTransform lrt = (RectTransform)_treeLightningFx.transform;
            CreateImage("CloudA", lrt, circle, NaturePalette.StormCloud, new Vector2(88, 62), new Vector2(-36, 215));
            CreateImage("CloudB", lrt, circle, NaturePalette.StormCloud, new Vector2(96, 66), new Vector2(22, 218));
            CreateImage("Bolt", lrt, bolt, NaturePalette.LightningYellow, new Vector2(74, 130), new Vector2(4, 145));

            BuildFaces(rt, new Vector2(0, 92), out _treeFaceNormal, out _treeFaceHappy, out _treeFaceShock, circle, rounded);
        }

        private void BuildTornado(Sprite circle, Sprite rounded)
        {
            _tornadoRoot = CreateContainer("Char_Tornado", _characterRoot);
            RectTransform rt = (RectTransform)_tornadoRoot.transform;

            _tornadoFunnel = (RectTransform)CreateContainer("Funnel", rt).transform;
            CreateImage("Ring6", _tornadoFunnel, circle, NaturePalette.TornadoMid, new Vector2(40, 18), new Vector2(0, -138));
            CreateImage("Ring5", _tornadoFunnel, circle, NaturePalette.TornadoLight, new Vector2(74, 24), new Vector2(-6, -108));
            CreateImage("Ring4", _tornadoFunnel, circle, NaturePalette.TornadoMid, new Vector2(114, 30), new Vector2(6, -74));
            CreateImage("Ring3", _tornadoFunnel, circle, NaturePalette.TornadoLight, new Vector2(160, 38), new Vector2(-6, -34));
            CreateImage("Ring2", _tornadoFunnel, circle, NaturePalette.TornadoMid, new Vector2(215, 48), new Vector2(4, 14));
            CreateImage("CloudL", _tornadoFunnel, circle, NaturePalette.TornadoLight, new Vector2(95, 95), new Vector2(-58, 72));
            CreateImage("CloudR", _tornadoFunnel, circle, NaturePalette.TornadoLight, new Vector2(95, 95), new Vector2(58, 72));
            CreateImage("CloudC", _tornadoFunnel, circle, NaturePalette.White, new Vector2(124, 118), new Vector2(0, 86));

            _tornadoDebrisFx = CreateContainer("TornadoDebris", rt);
            RectTransform drt = (RectTransform)_tornadoDebrisFx.transform;
            CreateImage("Debris1", drt, rounded, NaturePalette.TreeLeaf, new Vector2(28, 14), new Vector2(-130, -20)).localRotation = Quaternion.Euler(0, 0, 28);
            CreateImage("Debris2", drt, rounded, NaturePalette.TreeLeaf, new Vector2(24, 12), new Vector2(132, 10)).localRotation = Quaternion.Euler(0, 0, -34);

            BuildFaces(_tornadoFunnel, new Vector2(0, 82), out _tornadoFaceNormal, out _tornadoFaceHappy, out _tornadoFaceAngry, circle, rounded);
        }

        private void BuildQuakeHill(Sprite circle, Sprite rounded)
        {
            _quakeRoot = CreateContainer("Char_Quake", _characterRoot);
            RectTransform rt = (RectTransform)_quakeRoot.transform;

            CreateImage("HillStone", rt, rounded, NaturePalette.QuakeStone, new Vector2(320, 210), new Vector2(0, -60));
            CreateImage("HillGrass", rt, rounded, NaturePalette.EasyGreen, new Vector2(290, 90), new Vector2(0, 26));

            _quakeCracksFx = CreateContainer("QuakeCracks", rt);
            RectTransform crt = (RectTransform)_quakeCracksFx.transform;
            CreateImage("Crack1", crt, rounded, NaturePalette.QuakeCrack, new Vector2(10, 75), new Vector2(-18, -110)).localRotation = Quaternion.Euler(0, 0, 14);
            CreateImage("Crack2", crt, rounded, NaturePalette.QuakeCrack, new Vector2(10, 58), new Vector2(-4, -55)).localRotation = Quaternion.Euler(0, 0, -18);
            CreateImage("Rock1", crt, circle, NaturePalette.QuakeStone, new Vector2(26, 26), new Vector2(-120, 110));
            CreateImage("Rock2", crt, circle, NaturePalette.QuakeCrack, new Vector2(20, 20), new Vector2(118, 125));

            BuildFaces(rt, new Vector2(0, -45), out _quakeFaceNormal, out _quakeFaceHappy, out _quakeFaceDizzy, circle, rounded);
        }

        private void BuildFaces(RectTransform parent, Vector2 offset, out GameObject normal, out GameObject happy, out GameObject react, Sprite circle, Sprite rounded)
        {
            Sprite smile = ProceduralSpriteFactory.GetSmileArc(96, 48, false);
            Sprite frown = ProceduralSpriteFactory.GetSmileArc(96, 48, true);

            // Normal
            normal = CreateContainer("Face_Normal", parent);
            RectTransform nrt = (RectTransform)normal.transform;
            nrt.anchoredPosition = offset;
            CreateImage("EyeL", nrt, circle, NaturePalette.InkDark, new Vector2(14, 14), new Vector2(-28, 10));
            CreateImage("EyeR", nrt, circle, NaturePalette.InkDark, new Vector2(14, 14), new Vector2(28, 10));
            CreateImage("CheekL", nrt, circle, NaturePalette.CheekPink, new Vector2(22, 16), new Vector2(-50, -4));
            CreateImage("CheekR", nrt, circle, NaturePalette.CheekPink, new Vector2(22, 16), new Vector2(50, -4));
            CreateImage("Smile", nrt, smile, NaturePalette.InkDark, new Vector2(38, 22), new Vector2(0, -6));

            // Happy
            happy = CreateContainer("Face_Happy", parent);
            RectTransform hrt = (RectTransform)happy.transform;
            hrt.anchoredPosition = offset;
            CreateImage("EyeL", hrt, frown, NaturePalette.InkDark, new Vector2(22, 14), new Vector2(-28, 12));
            CreateImage("EyeR", hrt, frown, NaturePalette.InkDark, new Vector2(22, 14), new Vector2(28, 12));
            CreateImage("CheekL", hrt, circle, NaturePalette.CheekPink, new Vector2(26, 18), new Vector2(-52, -4));
            CreateImage("CheekR", hrt, circle, NaturePalette.CheekPink, new Vector2(26, 18), new Vector2(52, -4));
            CreateImage("BigSmile", hrt, smile, NaturePalette.InkDark, new Vector2(48, 28), new Vector2(0, -8));

            // React / Angry / Shock
            react = CreateContainer("Face_React", parent);
            RectTransform rrt = (RectTransform)react.transform;
            rrt.anchoredPosition = offset;
            CreateImage("BrowL", rrt, rounded, NaturePalette.InkDark, new Vector2(24, 6), new Vector2(-28, 22)).localRotation = Quaternion.Euler(0, 0, -24);
            CreateImage("BrowR", rrt, rounded, NaturePalette.InkDark, new Vector2(24, 6), new Vector2(28, 22)).localRotation = Quaternion.Euler(0, 0, 24);
            CreateImage("EyeL", rrt, circle, NaturePalette.InkDark, new Vector2(14, 14), new Vector2(-28, 8));
            CreateImage("EyeR", rrt, circle, NaturePalette.InkDark, new Vector2(14, 14), new Vector2(28, 8));
            CreateImage("OpenMouth", rrt, circle, NaturePalette.InkDark, new Vector2(26, 22), new Vector2(0, -14));
        }

        private static GameObject CreateContainer(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = Vector2.zero;
            return go;
        }

        private static RectTransform CreateImage(string name, Transform parent, Sprite sprite, Color color, Vector2 size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            return rt;
        }
    }
}
