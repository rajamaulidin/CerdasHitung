using CerdasHitung.Quiz;
using UnityEngine;

namespace CerdasHitung.Visuals
{
    /// <summary>
    /// Single color palette source for Cerdas Hitung (Flat Cute Rainbow + 4 Reactive Nature Themes).
    /// </summary>
    public static class NaturePalette
    {
        public static readonly Color White = Hex("#FFFFFF");
        public static readonly Color InkDark = Hex("#1E293B");
        public static readonly Color InkMuted = Hex("#475569");
        public static readonly Color CardSurface = Hex("#FFFDF9");
        public static readonly Color OverlayScrim = new Color(0.06f, 0.09f, 0.16f, 0.55f);

        // Rainbow Operation Colors
        public static readonly Color OpAdd = Hex("#EF4444");
        public static readonly Color OpAddDark = Hex("#B91C1C");
        public static readonly Color OpSub = Hex("#F97316");
        public static readonly Color OpSubDark = Hex("#C2410C");
        public static readonly Color OpMul = Hex("#22C55E");
        public static readonly Color OpMulDark = Hex("#15803D");
        public static readonly Color OpDiv = Hex("#0EA5E9");
        public static readonly Color OpDivDark = Hex("#0369A1");
        public static readonly Color OpMix = Hex("#8B5CF6");
        public static readonly Color OpMixDark = Hex("#6D28D9");

        // Difficulty & Feedback Colors
        public static readonly Color EasyGreen = Hex("#22C55E");
        public static readonly Color MediumAmber = Hex("#F59E0B");
        public static readonly Color HardRed = Hex("#EF4444");
        public static readonly Color GoldStar = Hex("#FACC15");
        public static readonly Color HeartRed = Hex("#F43F5E");
        public static readonly Color HeartEmpty = Hex("#CBD5E1");
        public static readonly Color CorrectGreen = Hex("#16A34A");
        public static readonly Color WrongRed = Hex("#DC2626");

        // Nature Themes (Sky, BackHill, GroundTop, GroundBottom)
        public static readonly Color VolcanoSky = Hex("#FFE2B3");
        public static readonly Color VolcanoHill = Hex("#F8D29B");
        public static readonly Color VolcanoGroundTop = Hex("#8C3B2B");
        public static readonly Color VolcanoGroundBot = Hex("#5D2217");
        public static readonly Color VolcanoBody = Hex("#9A3F2B");
        public static readonly Color VolcanoLava = Hex("#FF7B1C");

        public static readonly Color TreeSky = Hex("#9EE2FF");
        public static readonly Color TreeHill = Hex("#BAE9FF");
        public static readonly Color TreeGroundTop = Hex("#32D475");
        public static readonly Color TreeGroundBot = Hex("#1EB35B");
        public static readonly Color TreeTrunk = Hex("#854D0E");
        public static readonly Color TreeLeaf = Hex("#16A34A");
        public static readonly Color LightningYellow = Hex("#FACC15");
        public static readonly Color StormCloud = Hex("#475569");

        public static readonly Color TornadoSky = Hex("#DBEAFE");
        public static readonly Color TornadoHill = Hex("#BFDBFE");
        public static readonly Color TornadoGroundTop = Hex("#4ADE80");
        public static readonly Color TornadoGroundBot = Hex("#16A34A");
        public static readonly Color TornadoLight = Hex("#E2E8F0");
        public static readonly Color TornadoMid = Hex("#94A3B8");

        public static readonly Color QuakeSky = Hex("#FEF3C7");
        public static readonly Color QuakeHill = Hex("#FDE68A");
        public static readonly Color QuakeGroundTop = Hex("#65A30D");
        public static readonly Color QuakeGroundBot = Hex("#3F6212");
        public static readonly Color QuakeStone = Hex("#A8A29E");
        public static readonly Color QuakeCrack = Hex("#44403C");

        public static readonly Color CheekPink = new Color(0.98f, 0.44f, 0.52f, 0.72f);

        public static Color GetOperationColor(MathOperation op)
        {
            switch (op)
            {
                case MathOperation.Add: return OpAdd;
                case MathOperation.Subtract: return OpSub;
                case MathOperation.Multiply: return OpMul;
                case MathOperation.Divide: return OpDiv;
                case MathOperation.Mixed: return OpMix;
                default: return OpAdd;
            }
        }

        public static Color GetOperationShadowColor(MathOperation op)
        {
            switch (op)
            {
                case MathOperation.Add: return OpAddDark;
                case MathOperation.Subtract: return OpSubDark;
                case MathOperation.Multiply: return OpMulDark;
                case MathOperation.Divide: return OpDivDark;
                case MathOperation.Mixed: return OpMixDark;
                default: return OpAddDark;
            }
        }

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
        }
    }
}
