using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CerdasHitung.Visuals;

namespace CerdasHitung.UI
{
    /// <summary>
    /// Helper factory for building crisp, flat-cute uGUI + TextMeshPro elements at runtime.
    /// </summary>
    public static class UiFactory
    {
        public static RectTransform CreatePanel(string name, Transform parent, Color color, Sprite sprite = null, bool raycast = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.raycastTarget = raycast;
            return (RectTransform)go.transform;
        }

        public static RectTransform CreateStretchPanel(string name, Transform parent, Color color, Sprite sprite = null, bool raycast = false)
        {
            RectTransform rt = CreatePanel(name, parent, color, sprite, raycast);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static TextMeshProUGUI CreateText(
            string name,
            Transform parent,
            string content,
            float fontSize,
            Color color,
            FontStyles style = FontStyles.Bold,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.fontStyle = style;
            tmp.alignment = alignment;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static Button CreateRoundedButton(
            string name,
            Transform parent,
            string label,
            Color bgColor,
            Color shadowColor,
            Color textColor,
            float fontSize,
            Vector2 size,
            out TextMeshProUGUI labelText,
            out Image bgImage)
        {
            Sprite rounded = ProceduralSpriteFactory.GetRoundedRect(128, 28f);

            var root = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            root.transform.SetParent(parent, false);
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = size;

            var lipGo = new GameObject("Lip", typeof(RectTransform), typeof(Image));
            lipGo.transform.SetParent(root.transform, false);
            var lipImg = lipGo.GetComponent<Image>();
            lipImg.sprite = rounded;
            lipImg.type = Image.Type.Sliced;
            lipImg.color = shadowColor;
            lipImg.raycastTarget = false;
            var lipRt = (RectTransform)lipGo.transform;
            lipRt.anchorMin = Vector2.zero;
            lipRt.anchorMax = Vector2.one;
            lipRt.offsetMin = new Vector2(0f, -8f);
            lipRt.offsetMax = new Vector2(0f, -4f);

            var faceGo = new GameObject("Face", typeof(RectTransform), typeof(Image));
            faceGo.transform.SetParent(root.transform, false);
            bgImage = faceGo.GetComponent<Image>();
            bgImage.sprite = rounded;
            bgImage.type = Image.Type.Sliced;
            bgImage.color = bgColor;
            bgImage.raycastTarget = false;
            var faceRt = (RectTransform)faceGo.transform;
            faceRt.anchorMin = Vector2.zero;
            faceRt.anchorMax = Vector2.one;
            faceRt.offsetMin = Vector2.zero;
            faceRt.offsetMax = Vector2.zero;

            var glossGo = new GameObject("TopGloss", typeof(RectTransform), typeof(Image));
            glossGo.transform.SetParent(faceGo.transform, false);
            var glossImg = glossGo.GetComponent<Image>();
            glossImg.sprite = rounded;
            glossImg.type = Image.Type.Sliced;
            glossImg.color = new Color(1f, 1f, 1f, 0.16f);
            glossImg.raycastTarget = false;
            var glossRt = (RectTransform)glossGo.transform;
            glossRt.anchorMin = new Vector2(0.03f, 0.56f);
            glossRt.anchorMax = new Vector2(0.97f, 0.93f);
            glossRt.offsetMin = Vector2.zero;
            glossRt.offsetMax = Vector2.zero;

            var hitImg = root.GetComponent<Image>();
            hitImg.color = new Color(1f, 1f, 1f, 0.001f);
            hitImg.raycastTarget = true;

            labelText = CreateText("Label", faceGo.transform, label, fontSize, textColor, FontStyles.Bold, TextAlignmentOptions.Center);
            var labelRt = labelText.rectTransform;
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = new Vector2(14f, 6f);
            labelRt.offsetMax = new Vector2(-14f, -6f);

            var btn = root.GetComponent<Button>();
            btn.targetGraphic = bgImage;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
            cb.selectedColor = new Color(0.92f, 0.96f, 1f, 1f);
            cb.pressedColor = new Color(0.84f, 0.84f, 0.84f, 1f);
            btn.colors = cb;
            return btn;
        }

        public static Slider CreateSlider(string name, Transform parent, Color fillColor, Vector2 size)
        {
            Sprite rounded = ProceduralSpriteFactory.GetRoundedRect(64, 16f);
            Sprite circle = ProceduralSpriteFactory.GetCircle(64);

            var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size;

            var bg = CreateStretchPanel("Background", go.transform, NaturePalette.HeartEmpty, rounded);
            bg.anchorMin = new Vector2(0f, 0.25f);
            bg.anchorMax = new Vector2(1f, 0.75f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = (RectTransform)fillArea.transform;
            faRt.anchorMin = new Vector2(0f, 0.25f);
            faRt.anchorMax = new Vector2(1f, 0.75f);
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            var fill = CreateStretchPanel("Fill", fillArea.transform, fillColor, rounded);

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRt = (RectTransform)handleArea.transform;
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(12f, 0f);
            haRt.offsetMax = new Vector2(-12f, 0f);

            var handle = CreatePanel("Handle", handleArea.transform, NaturePalette.White, circle, true);
            handle.sizeDelta = new Vector2(34f, 34f);

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            return slider;
        }
    }
}
