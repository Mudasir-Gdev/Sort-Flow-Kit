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
        public static readonly Color32 Background = new Color32(253, 248, 240, 255);
        public static readonly Color32 Panel = new Color32(244, 236, 224, 255);
        public static readonly Color32 Belt = new Color32(74, 82, 92, 255);
        public static readonly Color32 BeltDetail = new Color32(102, 112, 124, 255);
        public static readonly Color32 Ink = new Color32(45, 38, 42, 255);
        public static readonly Color32 MutedInk = new Color32(108, 99, 102, 255);
        public static readonly Color32 Accent = new Color32(46, 178, 162, 255);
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
