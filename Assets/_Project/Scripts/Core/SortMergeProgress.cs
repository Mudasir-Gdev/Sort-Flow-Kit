using System;
using UnityEngine;

namespace SortFlowKit
{
    public sealed class SortMergeReward
    {
        public int Coins { get; }
        public int Tokens { get; }
        public int StarterItems { get; }

        public bool HasRewards => Coins > 0 || Tokens > 0 || StarterItems > 0;

        public SortMergeReward(int coins, int tokens, int starterItems)
        {
            Coins = coins;
            Tokens = tokens;
            StarterItems = starterItems;
        }
    }

    public static class SortMergeProgress
    {
        private const string InitializedKey = "SortFlowKit.Merge.Initialized";
        private const string CoinsKey = "SortFlowKit.Merge.Coins";
        private const string TokensKey = "SortFlowKit.Merge.Tokens";
        private const string InventoryKeyPrefix = "SortFlowKit.Merge.Inventory.Tier";
        private const string RewardStarsKeyPrefix = "SortFlowKit.Merge.LevelRewardStars.";
        private const string BoostersInitializedKey = "SortFlowKit.Boosters.Initialized";
        private const string BoosterCountKeyPrefix = "SortFlowKit.Boosters.Count.";

        public static int Coins
        {
            get
            {
                EnsureInitialized();
                return Mathf.Max(0, PlayerPrefs.GetInt(CoinsKey, 0));
            }
        }

        public static int Tokens
        {
            get
            {
                EnsureInitialized();
                return Mathf.Max(0, PlayerPrefs.GetInt(TokensKey, 0));
            }
        }

        public static int ItemsInTier(int tier)
        {
            ValidateTier(tier);
            EnsureInitialized();
            return Mathf.Max(0, PlayerPrefs.GetInt(InventoryKey(tier), 0));
        }

        public static int BoosterCount(SortBooster booster)
        {
            EnsureBoostersInitialized();
            return Mathf.Max(0, PlayerPrefs.GetInt(BoosterCountKey(booster), 0));
        }

        public static bool TryConsumeBooster(SortBooster booster)
        {
            int count = BoosterCount(booster);
            if (count < 1)
            {
                return false;
            }

            PlayerPrefs.SetInt(BoosterCountKey(booster), count - 1);
            PlayerPrefs.Save();
            return true;
        }

        public static bool TryPurchaseBoosterForCoins(SortBooster booster)
        {
            int price = SortMergeConfig.BoosterCoinPrice(booster);
            int currentCoins = Coins;
            if (currentCoins < price)
            {
                return false;
            }

            PlayerPrefs.SetInt(CoinsKey, currentCoins - price);
            PlayerPrefs.SetInt(BoosterCountKey(booster), BoosterCount(booster) + 1);
            PlayerPrefs.Save();
            return true;
        }

        public static bool TryPurchaseBoosterBundleForTokens()
        {
            EnsureBoostersInitialized();
            int currentTokens = Tokens;
            if (currentTokens < SortMergeConfig.TokenBoosterBundleCost)
            {
                return false;
            }

            PlayerPrefs.SetInt(TokensKey, currentTokens - SortMergeConfig.TokenBoosterBundleCost);
            PlayerPrefs.SetInt(
                BoosterCountKey(SortBooster.SlowBelt),
                BoosterCount(SortBooster.SlowBelt) + SortMergeConfig.TokenBundleBoosterCount(SortBooster.SlowBelt));
            PlayerPrefs.SetInt(
                BoosterCountKey(SortBooster.ClearColour),
                BoosterCount(SortBooster.ClearColour) + SortMergeConfig.TokenBundleBoosterCount(SortBooster.ClearColour));
            PlayerPrefs.SetInt(
                BoosterCountKey(SortBooster.ShuffleBelt),
                BoosterCount(SortBooster.ShuffleBelt) + SortMergeConfig.TokenBundleBoosterCount(SortBooster.ShuffleBelt));
            PlayerPrefs.Save();
            return true;
        }

        public static SortMergeReward ClaimLevelRewards(int levelNumber, int stars)
        {
            if (levelNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(levelNumber), levelNumber, null);
            }

            EnsureInitialized();
            int earnedStars = Mathf.Clamp(stars, 0, 3);
            string rewardKey = RewardStarsKeyPrefix + levelNumber;
            int previouslyRewardedStars = Mathf.Clamp(PlayerPrefs.GetInt(rewardKey, 0), 0, 3);
            int newStars = Mathf.Max(0, earnedStars - previouslyRewardedStars);
            if (newStars == 0)
            {
                return new SortMergeReward(0, 0, 0);
            }

            int coins = newStars * SortMergeConfig.CoinsPerStar;
            int tokens = newStars * SortMergeConfig.TokensPerStar;
            int starterItems = newStars * SortMergeConfig.StarterItemsPerStar;

            PlayerPrefs.SetInt(CoinsKey, Coins + coins);
            PlayerPrefs.SetInt(TokensKey, Tokens + tokens);
            PlayerPrefs.SetInt(InventoryKey(1), ItemsInTier(1) + starterItems);
            PlayerPrefs.SetInt(rewardKey, earnedStars);
            PlayerPrefs.Save();

            return new SortMergeReward(coins, tokens, starterItems);
        }

        public static bool TryMerge(int tier, out int coinsEarned)
        {
            ValidateTier(tier);
            EnsureInitialized();
            coinsEarned = 0;
            if (tier >= SortMergeConfig.MaxTier || ItemsInTier(tier) < 2)
            {
                return false;
            }

            int nextTier = tier + 1;
            coinsEarned = SortMergeConfig.GetTier(nextTier).MergeCoins;
            PlayerPrefs.SetInt(InventoryKey(tier), ItemsInTier(tier) - 2);
            PlayerPrefs.SetInt(InventoryKey(nextTier), ItemsInTier(nextTier) + 1);
            PlayerPrefs.SetInt(CoinsKey, Coins + coinsEarned);
            PlayerPrefs.Save();
            return true;
        }

        private static void EnsureInitialized()
        {
            if (PlayerPrefs.GetInt(InitializedKey, 0) == 1)
            {
                return;
            }

            PlayerPrefs.SetInt(CoinsKey, 0);
            PlayerPrefs.SetInt(TokensKey, 0);
            for (int tier = 1; tier <= SortMergeConfig.MaxTier; tier++)
            {
                PlayerPrefs.SetInt(InventoryKey(tier), tier == 1 ? SortMergeConfig.StartingTierOneItems : 0);
            }

            PlayerPrefs.SetInt(InitializedKey, 1);
            PlayerPrefs.Save();
        }

        private static void EnsureBoostersInitialized()
        {
            if (PlayerPrefs.GetInt(BoostersInitializedKey, 0) == 1)
            {
                return;
            }

            PlayerPrefs.SetInt(BoosterCountKey(SortBooster.SlowBelt), SortMergeConfig.StartingBoosterCount(SortBooster.SlowBelt));
            PlayerPrefs.SetInt(BoosterCountKey(SortBooster.ClearColour), SortMergeConfig.StartingBoosterCount(SortBooster.ClearColour));
            PlayerPrefs.SetInt(BoosterCountKey(SortBooster.ShuffleBelt), SortMergeConfig.StartingBoosterCount(SortBooster.ShuffleBelt));
            PlayerPrefs.SetInt(BoostersInitializedKey, 1);
            PlayerPrefs.Save();
        }

        private static string BoosterCountKey(SortBooster booster)
        {
            switch (booster)
            {
                case SortBooster.SlowBelt:
                case SortBooster.ClearColour:
                case SortBooster.ShuffleBelt:
                    return BoosterCountKeyPrefix + booster;
                default:
                    throw new ArgumentOutOfRangeException(nameof(booster), booster, null);
            }
        }

        private static void ValidateTier(int tier)
        {
            if (tier < 1 || tier > SortMergeConfig.MaxTier)
            {
                throw new ArgumentOutOfRangeException(nameof(tier), tier, null);
            }
        }

        private static string InventoryKey(int tier)
        {
            return InventoryKeyPrefix + tier;
        }
    }
}
