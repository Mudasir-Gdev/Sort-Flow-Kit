using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SortFlowKit.Editor
{
    public sealed class SortLevelValidationEntry
    {
        private readonly List<string> issues = new List<string>();

        public string Name { get; }
        public string AssetPath { get; }
        public bool Passed => issues.Count == 0;
        public IReadOnlyList<string> Issues => issues;

        public SortLevelValidationEntry(string name, string assetPath)
        {
            Name = name;
            AssetPath = assetPath;
        }

        public void AddIssue(string issue)
        {
            if (!issues.Contains(issue))
            {
                issues.Add(issue);
            }
        }
    }

    public sealed class SortLevelValidationResult
    {
        public IReadOnlyList<SortLevelValidationEntry> Entries { get; }
        public int PassedCount { get; }
        public int FailedCount { get; }
        public bool Passed => FailedCount == 0;

        public SortLevelValidationResult(List<SortLevelValidationEntry> entries)
        {
            Entries = entries;
            PassedCount = entries.Count(entry => entry.Passed);
            FailedCount = entries.Count - PassedCount;
        }
    }

    public static class SortLevelAssetValidator
    {
        public const string LevelsFolder = "Assets/_Project/Resources/SortLevels/Levels";
        public const string CatalogPath = "Assets/_Project/Resources/SortLevels/SortLevelCatalog.asset";

        public const string LevelOrderNote =
            "Stars use the existing mistake/time rules, not per-level score thresholds. The validator checks those rules are ordered and their score outcomes fit the level's theoretical maximum.";
        public const string RandomSpawnLimit =
            "Validation proves data is well-formed; item shapes and colors spawn randomly, so this does not prove every random run is winnable.";
        public const string RewardNote =
            "Reward validation checks the shared SortMergeConfig values; levels do not currently store per-level coin or token rewards.";

        public static SortLevelValidationResult ValidateAllLevels()
        {
            List<SortLevelDefinition> levels = FindAllLevels();
            List<SortLevelValidationEntry> entries = new List<SortLevelValidationEntry>();
            Dictionary<SortLevelDefinition, SortLevelValidationEntry> entryByLevel =
                new Dictionary<SortLevelDefinition, SortLevelValidationEntry>();

            for (int i = 0; i < levels.Count; i++)
            {
                SortLevelDefinition level = levels[i];
                SortLevelValidationEntry entry = ValidateLevelData(level);
                entries.Add(entry);
                entryByLevel.Add(level, entry);
            }

            AddDuplicateIdIssues(levels, entryByLevel);
            AddCatalogIssues(levels, entryByLevel, entries);
            entries.Add(ValidateSharedRewards());
            return new SortLevelValidationResult(entries);
        }

        public static SortLevelValidationResult ValidateLevel(SortLevelDefinition level)
        {
            List<SortLevelValidationEntry> entries = new List<SortLevelValidationEntry>();
            if (level == null)
            {
                entries.Add(CreateFailure("Selected level", string.Empty, "No level asset is selected."));
                return new SortLevelValidationResult(entries);
            }

            SortLevelValidationEntry selectedEntry = ValidateLevelData(level);
            entries.Add(selectedEntry);

            List<SortLevelDefinition> levels = FindAllLevels();
            Dictionary<SortLevelDefinition, SortLevelValidationEntry> entryByLevel =
                new Dictionary<SortLevelDefinition, SortLevelValidationEntry>();
            for (int i = 0; i < levels.Count; i++)
            {
                entryByLevel.Add(levels[i], ReferenceEquals(levels[i], level) ? selectedEntry : null);
            }

            if (!entryByLevel.ContainsKey(level))
            {
                entryByLevel.Add(level, selectedEntry);
                levels.Add(level);
            }

            AddDuplicateIdIssues(levels, entryByLevel);
            AddSelectedCatalogIssues(level, selectedEntry);
            SortLevelValidationEntry rewards = ValidateSharedRewards();
            entries.Add(rewards);

            return new SortLevelValidationResult(entries);
        }

        public static List<SortLevelDefinition> FindAllLevels()
        {
            string[] guids = AssetDatabase.FindAssets("t:SortLevelDefinition", new[] { LevelsFolder });
            List<string> paths = guids
                .Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();
            List<SortLevelDefinition> levels = new List<SortLevelDefinition>(paths.Count);

            for (int i = 0; i < paths.Count; i++)
            {
                SortLevelDefinition level = AssetDatabase.LoadAssetAtPath<SortLevelDefinition>(paths[i]);
                if (level != null)
                {
                    levels.Add(level);
                }
            }

            return levels;
        }

        private static SortLevelValidationEntry ValidateLevelData(SortLevelDefinition level)
        {
            string assetPath = AssetDatabase.GetAssetPath(level);
            SortLevelValidationEntry entry = new SortLevelValidationEntry(
                level == null ? "Missing level asset" : level.name,
                assetPath);

            if (level == null)
            {
                entry.AddIssue("The level asset reference is missing.");
                return entry;
            }

            if (string.IsNullOrWhiteSpace(assetPath))
            {
                entry.AddIssue("The selected level is not a saved asset.");
            }

            if (level.LevelNumber < 1)
            {
                entry.AddIssue("Level ID must be positive.");
            }

            if (level.TotalItemCount < 1)
            {
                entry.AddIssue("Total item count must be positive.");
            }

            if (level.BeltSpeed <= 0f || float.IsNaN(level.BeltSpeed) || float.IsInfinity(level.BeltSpeed))
            {
                entry.AddIssue("Belt speed must be a finite positive value.");
            }

            if (level.TargetTimeSeconds <= 0f ||
                float.IsNaN(level.TargetTimeSeconds) ||
                float.IsInfinity(level.TargetTimeSeconds))
            {
                entry.AddIssue("Target time must be a finite positive value.");
            }

            SortShape[] shapes = level.ItemShapes;
            SortColor[] itemColors = level.ItemColors;
            SortColor[] binColors = level.BinColors;
            if (shapes == null || shapes.Length == 0)
            {
                entry.AddIssue("At least one item shape is required.");
            }
            else
            {
                for (int i = 0; i < shapes.Length; i++)
                {
                    if (!Enum.IsDefined(typeof(SortShape), shapes[i]))
                    {
                        entry.AddIssue("Item shape at index " + i + " is not a defined shape.");
                    }
                }
            }

            if (itemColors == null || itemColors.Length == 0)
            {
                entry.AddIssue("At least one item color is required.");
            }
            else
            {
                for (int i = 0; i < itemColors.Length; i++)
                {
                    if (!Enum.IsDefined(typeof(SortColor), itemColors[i]))
                    {
                        entry.AddIssue("Item color at index " + i + " is not a defined color.");
                    }
                }
            }

            if (binColors == null || binColors.Length == 0)
            {
                entry.AddIssue("At least one matching bin is required.");
            }
            else
            {
                if (binColors.Length > 3)
                {
                    entry.AddIssue("A level can have no more than three bins.");
                }

                for (int i = 0; i < binColors.Length; i++)
                {
                    if (!Enum.IsDefined(typeof(SortColor), binColors[i]))
                    {
                        entry.AddIssue("Bin color at index " + i + " is not a defined color.");
                    }

                    for (int j = i + 1; j < binColors.Length; j++)
                    {
                        if (binColors[i] == binColors[j])
                        {
                            entry.AddIssue("Bin colors must be unique.");
                        }
                    }
                }
            }

            if (itemColors != null && binColors != null)
            {
                for (int i = 0; i < itemColors.Length; i++)
                {
                    if (!Contains(binColors, itemColors[i]))
                    {
                        entry.AddIssue("Item color " + itemColors[i] + " has no matching bin.");
                    }
                }
            }

            string existingDefinitionError = level.ValidateDefinition();
            if (!string.IsNullOrEmpty(existingDefinitionError))
            {
                entry.AddIssue(existingDefinitionError);
            }

            ValidateExistingStarRules(level, entry);
            return entry;
        }

        private static void ValidateExistingStarRules(
            SortLevelDefinition level,
            SortLevelValidationEntry entry)
        {
            if (level.TotalItemCount < 1 || level.TargetTimeSeconds <= 0f ||
                float.IsNaN(level.TargetTimeSeconds) || float.IsInfinity(level.TargetTimeSeconds))
            {
                return;
            }

            double maximumTimeBonus = (double)level.TargetTimeSeconds * 1.5d * 5d;
            double maximumScore = (double)level.TotalItemCount * 100d + maximumTimeBonus;
            if (maximumScore > int.MaxValue)
            {
                entry.AddIssue("Theoretical maximum score exceeds the game's supported integer score range.");
                return;
            }

            int mistakesForTwoStars = Mathf.Max(1, level.TotalItemCount / 5);
            float threeStarTimeLimit = level.TargetTimeSeconds;
            float twoStarTimeLimit = level.TargetTimeSeconds * 1.5f;
            long maximumBaseScore = (long)level.TotalItemCount * 100L +
                                    Mathf.RoundToInt((float)maximumTimeBonus);
            long bestThreeStarScore = (long)level.TotalItemCount * 100L +
                                      Mathf.RoundToInt((twoStarTimeLimit - threeStarTimeLimit) * 5f);
            long twoStarBoundaryScore = (long)level.TotalItemCount * 100L - mistakesForTwoStars * 25L;
            long oneStarBoundaryScore = Math.Max(0L, twoStarBoundaryScore - 25L);

            if (threeStarTimeLimit > twoStarTimeLimit || mistakesForTwoStars < 0 ||
                bestThreeStarScore < twoStarBoundaryScore ||
                twoStarBoundaryScore < oneStarBoundaryScore)
            {
                entry.AddIssue("Existing 1–3 star criteria are not ordered.");
            }

            if (maximumBaseScore < bestThreeStarScore || maximumBaseScore < 0)
            {
                entry.AddIssue("The theoretical maximum score cannot reach all existing star outcomes.");
            }
        }

        private static void AddDuplicateIdIssues(
            List<SortLevelDefinition> levels,
            Dictionary<SortLevelDefinition, SortLevelValidationEntry> entryByLevel)
        {
            Dictionary<int, List<SortLevelDefinition>> levelsById = new Dictionary<int, List<SortLevelDefinition>>();
            for (int i = 0; i < levels.Count; i++)
            {
                SortLevelDefinition level = levels[i];
                if (level == null)
                {
                    continue;
                }

                if (!levelsById.TryGetValue(level.LevelNumber, out List<SortLevelDefinition> matchingLevels))
                {
                    matchingLevels = new List<SortLevelDefinition>();
                    levelsById.Add(level.LevelNumber, matchingLevels);
                }

                matchingLevels.Add(level);
            }

            foreach (KeyValuePair<int, List<SortLevelDefinition>> pair in levelsById)
            {
                if (pair.Value.Count < 2)
                {
                    continue;
                }

                for (int i = 0; i < pair.Value.Count; i++)
                {
                    entryByLevel[pair.Value[i]]?.AddIssue("Level ID " + pair.Key + " is duplicated by another level asset.");
                }
            }
        }

        private static void AddCatalogIssues(
            List<SortLevelDefinition> levels,
            Dictionary<SortLevelDefinition, SortLevelValidationEntry> entryByLevel,
            List<SortLevelValidationEntry> entries)
        {
            SortLevelValidationEntry catalogEntry = new SortLevelValidationEntry("SortLevelCatalog", CatalogPath);
            SortLevelCatalog catalog = AssetDatabase.LoadAssetAtPath<SortLevelCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalogEntry.AddIssue("The level catalog asset is missing.");
                entries.Add(catalogEntry);
                return;
            }

            SortLevelDefinition[] catalogLevels = catalog.Levels;
            if (catalogLevels == null || catalogLevels.Length == 0)
            {
                catalogEntry.AddIssue("The level catalog is empty.");
                entries.Add(catalogEntry);
                return;
            }

            HashSet<SortLevelDefinition> catalogSet = new HashSet<SortLevelDefinition>();
            for (int i = 0; i < catalogLevels.Length; i++)
            {
                SortLevelDefinition level = catalogLevels[i];
                if (level == null)
                {
                    catalogEntry.AddIssue("Catalog entry " + (i + 1) + " is a missing level reference.");
                    continue;
                }

                if (level.LevelNumber != i + 1)
                {
                    catalogEntry.AddIssue(
                        "Catalog entry " + (i + 1) + " must reference level ID " + (i + 1) + ".");
                }

                if (!catalogSet.Add(level))
                {
                    catalogEntry.AddIssue("The catalog references " + level.name + " more than once.");
                }
            }

            if (catalogLevels.Length != levels.Count)
            {
                catalogEntry.AddIssue(
                    "Catalog has " + catalogLevels.Length + " entries but " + levels.Count + " level assets were found.");
            }

            for (int i = 0; i < levels.Count; i++)
            {
                SortLevelDefinition level = levels[i];
                if (catalogSet.Contains(level))
                {
                    continue;
                }

                if (entryByLevel.TryGetValue(level, out SortLevelValidationEntry entry))
                {
                    entry.AddIssue("This level asset is not included in SortLevelCatalog.");
                }
            }

            entries.Add(catalogEntry);
        }

        private static void AddSelectedCatalogIssues(
            SortLevelDefinition level,
            SortLevelValidationEntry selectedEntry)
        {
            SortLevelCatalog catalog = AssetDatabase.LoadAssetAtPath<SortLevelCatalog>(CatalogPath);
            if (catalog == null)
            {
                selectedEntry.AddIssue("The SortLevelCatalog asset is missing.");
                return;
            }

            SortLevelDefinition[] catalogLevels = catalog.Levels;
            if (catalogLevels == null)
            {
                selectedEntry.AddIssue("The SortLevelCatalog level array is missing.");
                return;
            }

            int foundIndex = Array.IndexOf(catalogLevels, level);
            if (foundIndex < 0)
            {
                selectedEntry.AddIssue("This level asset is not included in SortLevelCatalog.");
            }
            else if (level.LevelNumber != foundIndex + 1)
            {
                selectedEntry.AddIssue("Catalog order must match consecutive level IDs starting at 1.");
            }
        }

        private static SortLevelValidationEntry ValidateSharedRewards()
        {
            SortLevelValidationEntry entry = new SortLevelValidationEntry("SortMergeConfig rewards", string.Empty);
            AddNonNegativeIssue(entry, SortMergeConfig.CoinsPerStar, "Coins per star cannot be negative.");
            AddNonNegativeIssue(entry, SortMergeConfig.TokensPerStar, "Tokens per star cannot be negative.");
            AddNonNegativeIssue(entry, SortMergeConfig.StarterItemsPerStar, "Starter items per star cannot be negative.");

            for (int tier = 1; tier <= SortMergeConfig.MaxTier; tier++)
            {
                if (SortMergeConfig.GetTier(tier).MergeCoins < 0)
                {
                    entry.AddIssue("Merge rewards cannot be negative (tier " + tier + ").");
                }
            }

            return entry;
        }

        private static void AddNonNegativeIssue(
            SortLevelValidationEntry entry,
            int value,
            string issue)
        {
            if (value < 0)
            {
                entry.AddIssue(issue);
            }
        }

        private static SortLevelValidationEntry CreateFailure(string name, string path, string issue)
        {
            SortLevelValidationEntry entry = new SortLevelValidationEntry(name, path);
            entry.AddIssue(issue);
            return entry;
        }

        private static bool Contains(SortColor[] colors, SortColor color)
        {
            for (int i = 0; i < colors.Length; i++)
            {
                if (colors[i] == color)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
