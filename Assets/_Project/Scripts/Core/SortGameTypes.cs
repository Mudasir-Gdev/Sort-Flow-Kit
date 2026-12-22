using System;
using UnityEngine;

namespace SortFlowKit
{
    public enum SortShape
    {
        Circle,
        Square,
        Triangle
    }

    public enum SortColor
    {
        Coral,
        Blue,
        Yellow
    }

    public enum SortRunState
    {
        Menu,
        Playing,
        Won,
        Lost
    }

    public enum SortBooster
    {
        SlowBelt,
        ClearColour,
        ShuffleBelt
    }

    public static class SortPalette
    {
        public static readonly Color32 Background = new Color32(246, 244, 239, 255);
        public static readonly Color32 Panel = new Color32(228, 223, 212, 255);
        public static readonly Color32 Belt = new Color32(54, 65, 74, 255);
        public static readonly Color32 BeltDetail = new Color32(83, 96, 105, 255);
        public static readonly Color32 Ink = new Color32(31, 41, 51, 255);
        public static readonly Color32 MutedInk = new Color32(89, 99, 108, 255);
        public static readonly Color32 Accent = new Color32(42, 157, 143, 255);
        public static readonly Color32 Coral = new Color32(232, 93, 95, 255);
        public static readonly Color32 Blue = new Color32(58, 134, 255, 255);
        public static readonly Color32 Yellow = new Color32(255, 190, 11, 255);

        public static Color32 For(SortColor sortColor)
        {
            switch (sortColor)
            {
                case SortColor.Coral:
                    return Coral;
                case SortColor.Blue:
                    return Blue;
                case SortColor.Yellow:
                    return Yellow;
                default:
                    throw new ArgumentOutOfRangeException(nameof(sortColor), sortColor, null);
            }
        }

        public static string NameOf(SortColor sortColor)
        {
            switch (sortColor)
            {
                case SortColor.Coral:
                    return "CORAL";
                case SortColor.Blue:
                    return "BLUE";
                case SortColor.Yellow:
                    return "YELLOW";
                default:
                    throw new ArgumentOutOfRangeException(nameof(sortColor), sortColor, null);
            }
        }
    }
}
