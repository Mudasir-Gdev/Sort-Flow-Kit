using System.Collections.Generic;
using UnityEngine;

namespace SortFlowKit
{
    public static class KawaiiFoodSprites
    {
        private const string Folder = "KawaiiFood/";
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Load(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            if (Cache.TryGetValue(name, out Sprite cached))
            {
                return cached;
            }

            Sprite sprite = Resources.Load<Sprite>(Folder + name);
            Cache[name] = sprite;
            return sprite;
        }

        public static Sprite ForItem(SortColor color, SortShape shape)
        {
            switch (color)
            {
                case SortColor.Coral:
                    switch (shape)
                    {
                        case SortShape.Circle: return Load("coral-strawberry");
                        case SortShape.Square: return Load("coral-tomato");
                        case SortShape.Triangle: return Load("coral-watermelon");
                        default: return Load("coral-apple");
                    }
                case SortColor.Blue:
                    switch (shape)
                    {
                        case SortShape.Circle: return Load("blue-blueberries");
                        case SortShape.Square: return Load("blue-macaron");
                        case SortShape.Triangle: return Load("blue-cupcake");
                        default: return Load("blue-popsicle");
                    }
                case SortColor.Yellow:
                    switch (shape)
                    {
                        case SortShape.Circle: return Load("yellow-lemon");
                        case SortShape.Square: return Load("yellow-cheese");
                        case SortShape.Triangle: return Load("yellow-pineapple");
                        default: return Load("yellow-banana");
                    }
                default:
                    return null;
            }
        }

        public static Sprite ForBin(SortColor color)
        {
            switch (color)
            {
                case SortColor.Coral: return Load("bin-coral-crate");
                case SortColor.Blue: return Load("bin-blue-crate");
                case SortColor.Yellow: return Load("bin-yellow-crate");
                default: return null;
            }
        }

        public static Sprite ForMergeTier(int tier)
        {
            switch (tier)
            {
                case 1: return Load("coral-strawberry");
                case 2: return Load("blue-macaron");
                case 3: return Load("yellow-pineapple");
                case 4: return Load("blue-cupcake");
                case 5: return Load("yellow-croissant");
                default: return Load("coral-apple");
            }
        }

        public static Sprite Coin => Load("icon-coin");
        public static Sprite Star => Load("icon-star");
        public static Sprite Heart => Load("icon-heart");
        public static Sprite BoosterSlow => Load("booster-slow");
        public static Sprite BoosterClear => Load("booster-clear-bomb");
        public static Sprite BoosterShuffle => Load("booster-shuffle");
        public static Sprite BoosterHint => Load("booster-hint");
        public static Sprite BoosterUndo => Load("booster-undo");

        public static Sprite ForBooster(SortBooster booster)
        {
            switch (booster)
            {
                case SortBooster.SlowBelt: return BoosterSlow;
                case SortBooster.ClearColour: return BoosterClear;
                case SortBooster.ShuffleBelt: return BoosterShuffle;
                default: return null;
            }
        }
    }
}
