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

        private static readonly SortMergeTierDefinition[] tiers =
        {
            new SortMergeTierDefinition("Pip", SortShape.Circle, SortColor.Coral, 0),
            new SortMergeTierDefinition("Pebble", SortShape.Square, SortColor.Blue, 5),
            new SortMergeTierDefinition("Stone", SortShape.Triangle, SortColor.Yellow, 15),
            new SortMergeTierDefinition("Crystal", SortShape.Circle, SortColor.Blue, 40),
            new SortMergeTierDefinition("Crown", SortShape.Triangle, SortColor.Coral, 100)
        };

        public static int MaxTier => tiers.Length;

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
