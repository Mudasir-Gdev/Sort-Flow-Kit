namespace SortFlowKit
{
    public sealed class SortMergeTierDefinition
    {
        public string Name { get; }
        public SortShape Shape { get; }
        public SortColor Color { get; }
        public int MergeCoins { get; }

        public SortMergeTierDefinition(string name, SortShape shape, SortColor color, int mergeCoins)
        {
            Name = name;
            Shape = shape;
            Color = color;
            MergeCoins = mergeCoins;
        }
    }

    public static class SortMergeConfig
    {
        public const int StartingTierOneItems = 2;
        public const int StarterItemsPerStar = 2;
        public const int CoinsPerStar = 25;
        public const int TokensPerStar = 1;
        public const float SlowBeltDurationSeconds = 10f;
        public const int ClearColourScorePerItem = 100;
        public const int SlowBeltCoinPrice = 50;
        public const int ClearColourCoinPrice = 75;
        public const int ShuffleBeltCoinPrice = 50;
        public const int TokenBoosterBundleCost = 3;
        public const int TokenBundleSlowBeltCount = 3;
        public const int TokenBundleClearColourCount = 3;
        public const int TokenBundleShuffleBeltCount = 3;

        private static readonly SortMergeTierDefinition[] tiers =
        {
            new SortMergeTierDefinition("Snack", SortShape.Circle, SortColor.Coral, 0),
            new SortMergeTierDefinition("Treat", SortShape.Square, SortColor.Blue, 5),
            new SortMergeTierDefinition("Dessert", SortShape.Triangle, SortColor.Yellow, 15),
            new SortMergeTierDefinition("Feast", SortShape.Circle, SortColor.Blue, 40),
            new SortMergeTierDefinition("Royal Feast", SortShape.Triangle, SortColor.Coral, 100)
        };

        public static int MaxTier => tiers.Length;

        public static string BoosterName(SortBooster booster)
        {
            switch (booster)
            {
                case SortBooster.SlowBelt:
                    return "Slow Belt";
                case SortBooster.ClearColour:
                    return "Clear Colour";
                case SortBooster.ShuffleBelt:
                    return "Shuffle Belt";
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(booster), booster, null);
            }
        }

        public static int StartingBoosterCount(SortBooster booster)
        {
            switch (booster)
            {
                case SortBooster.SlowBelt:
                    return 1;
                case SortBooster.ClearColour:
                    return 1;
                case SortBooster.ShuffleBelt:
                    return 1;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(booster), booster, null);
            }
        }

        public static int BoosterCoinPrice(SortBooster booster)
        {
            switch (booster)
            {
                case SortBooster.SlowBelt:
                    return SlowBeltCoinPrice;
                case SortBooster.ClearColour:
                    return ClearColourCoinPrice;
                case SortBooster.ShuffleBelt:
                    return ShuffleBeltCoinPrice;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(booster), booster, null);
            }
        }

        public static int TokenBundleBoosterCount(SortBooster booster)
        {
            switch (booster)
            {
                case SortBooster.SlowBelt:
                    return TokenBundleSlowBeltCount;
                case SortBooster.ClearColour:
                    return TokenBundleClearColourCount;
                case SortBooster.ShuffleBelt:
                    return TokenBundleShuffleBeltCount;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(booster), booster, null);
            }
        }

        public static SortMergeTierDefinition GetTier(int tier)
        {
            if (tier < 1 || tier > tiers.Length)
            {
                throw new System.ArgumentOutOfRangeException(nameof(tier), tier, null);
            }

            return tiers[tier - 1];
        }
    }
}
