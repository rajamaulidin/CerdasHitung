using System;
using System.IO;
using CerdasHitung.UI;
using CerdasHitung.Visuals;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace CerdasHitung.Editor
{
    /// <summary>
    /// Configures TMP Essential Resources, URP 2D visual baseline, MainGame.unity scene,
    /// and cross-platform Desktop + Android PlayerSettings cleanly from CLI or Editor menu.
    /// </summary>
    public static class ProjectBootstrapTool
    {
        private const string MainScenePath = "Assets/Scenes/MainGame.unity";
        private const string VolumeProfilePath = "Assets/Settings/DefaultVolumeProfile.asset";

        [MenuItem("CerdasHitung/Bootstrap Scene & Settings")]
        public static void BootstrapAll()
        {
            EnsureTmpEssentials();
            ConfigureCrossPlatformSettings();
            BuildMainGameScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ProjectBootstrapTool] BootstrapAll completed successfully.");
        }

        private static void EnsureTmpEssentials()
        {
            const string settingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
            if (!File.Exists(settingsPath))
            {
                string importedFromPackage = FindTmpEssentialsPackagePath();
                if (!string.IsNullOrEmpty(importedFromPackage))
                {
                    Debug.Log($"[ProjectBootstrapTool] Importing TMP Essential Resources synchronously from {importedFromPackage}");
                    AssetDatabase.ImportPackage(importedFromPackage, false);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                }
                else
                {
                    Debug.LogWarning("[ProjectBootstrapTool] PackageCache TMP Essential Resources.unitypackage not found, falling back to TMP_PackageResourceImporter.");
                    TMP_PackageResourceImporter.ImportResources(true, false, false);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                }
            }

            if (!File.Exists(settingsPath))
            {
                throw new FileNotFoundException("TMP Settings.asset was not created after importing TMP Essential Resources.", settingsPath);
            }

            TMP_Settings settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(settingsPath);
            TMP_FontAsset defaultFont = settings != null ? TMP_Settings.defaultFontAsset : null;
            if (settings == null || defaultFont == null)
            {
                throw new InvalidOperationException("TMP_Settings or TMP_Settings.defaultFontAsset is null after importing TMP Essential Resources.");
            }

            // Ensure Font Asset scale is normalized cleanly for crisp SDF rendering.
            var faceInfo = defaultFont.faceInfo;
            if (!Mathf.Approximately(faceInfo.scale, 1f))
            {
                faceInfo.scale = 1f;
                defaultFont.faceInfo = faceInfo;
                EditorUtility.SetDirty(defaultFont);
            }

            Debug.Log($"[ProjectBootstrapTool] TMP Ready | DefaultFont={defaultFont.name} | Mode={defaultFont.atlasPopulationMode} | Scale={defaultFont.faceInfo.scale} | Atlas={defaultFont.atlasWidth}x{defaultFont.atlasHeight} | Textures={defaultFont.atlasTextures?.Length ?? 0}");
        }

        private static string FindTmpEssentialsPackagePath()
        {
            const string packageCacheRoot = "Library/PackageCache";
            if (!Directory.Exists(packageCacheRoot))
            {
                return null;
            }

            foreach (string dir in Directory.GetDirectories(packageCacheRoot, "com.unity.ugui@*"))
            {
                string candidate = Path.Combine(dir, "Package Resources", "TMP Essential Resources.unitypackage");
                if (File.Exists(candidate))
                {
                    return Path.GetFullPath(candidate);
                }
            }

            return null;
        }

        private static void ConfigureCrossPlatformSettings()
        {
            PlayerSettings.companyName = "ProgramIseng";
            PlayerSettings.productName = "Cerdas Hitung";
            PlayerSettings.bundleVersion = "1.0.0";

            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.programiseng.cerdashitung");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.programiseng.cerdashitung");

            // Lock orientation to Landscape for both mobile & desktop
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            // Android Play Store defaults (IL2CPP + ARM64 + min API 24)
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.bundleVersionCode = 1;

            // Quality tier: pick Performant / Mobile-friendly tier (index 0 is typically lowest/mobile, or check names)
            string[] qualityNames = QualitySettings.names;
            if (qualityNames != null && qualityNames.Length > 0)
            {
                int targetTier = 0;
                for (int i = 0; i < qualityNames.Length; i++)
                {
                    if (qualityNames[i].IndexOf("Performant", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        qualityNames[i].IndexOf("Balanced", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        targetTier = i;
                        break;
                    }
                }
                QualitySettings.SetQualityLevel(targetTier, true);
            }
        }

        private static void BuildMainGameScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(UniversalAdditionalCameraData));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = NaturePalette.TreeSky;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            var uac = camGo.GetComponent<UniversalAdditionalCameraData>();
            uac.renderPostProcessing = true;

            // Global Light 2D prevents Sprite-Lit black rendering in URP 2D.
            var lightGo = new GameObject("Global Light 2D", typeof(Light2D));
            var light2D = lightGo.GetComponent<Light2D>();
            light2D.lightType = Light2D.LightType.Global;
            light2D.intensity = 1f;
            light2D.color = Color.white;

            var volGo = new GameObject("Global Volume", typeof(Volume));
            var vol = volGo.GetComponent<Volume>();
            vol.isGlobal = true;
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumeProfilePath);
            }
            vol.sharedProfile = profile;

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            new GameObject("CerdasHitungApp", typeof(CerdasHitungApp));

            Directory.CreateDirectory(Path.GetDirectoryName(MainScenePath) ?? "Assets/Scenes");
            EditorSceneManager.SaveScene(scene, MainScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };
        }
    }
}
