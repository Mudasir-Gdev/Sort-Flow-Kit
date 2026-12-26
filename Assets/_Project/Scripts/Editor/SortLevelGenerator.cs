using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SortFlowKit.Editor
{
    public enum SortDifficultyBand
    {
        Easy,
        Medium,
        Hard
    }

    [Serializable]
    public struct SortDifficultyBandProfile
    {
        public string DisplayName;
        public int MinColors;
        public int MaxColors;
        public int MinShapes;
        public int MaxShapes;
        public int MinItems;
        public int MaxItems;
        public float MinBeltSpeed;
        public float MaxBeltSpeed;
        public float MinSecondsPerItem;
        public float MaxSecondsPerItem;
    }

    public readonly struct SortGeneratedLevelSpec
    {
        public int Seed { get; }
        public SortDifficultyBand Band { get; }
        public int LevelNumber { get; }
        public SortShape[] Shapes { get; }
        public SortColor[] Colors { get; }
        public SortColor[] BinColors { get; }
        public int TotalItemCount { get; }
        public float BeltSpeed { get; }
        public float TargetTimeSeconds { get; }

        public SortGeneratedLevelSpec(
            int seed,
            SortDifficultyBand band,
            int levelNumber,
            SortShape[] shapes,
            SortColor[] colors,
            SortColor[] binColors,
            int totalItemCount,
            float beltSpeed,
            float targetTimeSeconds)
        {
            Seed = seed;
            Band = band;
            LevelNumber = levelNumber;
            Shapes = shapes;
            Colors = colors;
            BinColors = binColors;
            TotalItemCount = totalItemCount;
            BeltSpeed = beltSpeed;
            TargetTimeSeconds = targetTimeSeconds;
        }

        public string Summary()
        {
            return "Level " + LevelNumber + " [" + Band + ", seed " + Seed + "] — " +
                   TotalItemCount + " items, " + Colors.Length + " colors/bins (" +
                   string.Join("/", Colors) + "), " + Shapes.Length + " shapes (" +
                   string.Join("/", Shapes) + "), speed " + BeltSpeed.ToString("0.00") +
                   ", target " + TargetTimeSeconds.ToString("0") + "s";
        }
    }

    public sealed class SortGenerationReport
    {
        public List<SortGeneratedLevelSpec> Accepted { get; } = new List<SortGeneratedLevelSpec>();
        public List<string> AcceptedPaths { get; } = new List<string>();
        public List<string> Rejections { get; } = new List<string>();
        public bool AllPassed => Rejections.Count == 0;
    }

    public static class SortLevelGenerator
    {
        public const string SolvabilityLimitNote =
            "Generator + Task 6A validator prove well-formed data, unique sequential IDs, matching bins for every item color, " +
            "and positive completable counts without requiring boosters. Because ConveyorGameController spawns shapes/colors " +
            "randomly at runtime, this does NOT mathematically prove every random spawn sequence is winnable.";

        private static readonly SortShape[] AllShapes =
        {
            SortShape.Circle,
            SortShape.Square,
            SortShape.Triangle
        };

        private static readonly SortColor[] AllColors =
        {
            SortColor.Coral,
            SortColor.Blue,
            SortColor.Yellow
        };

        // Single obvious place for Easy / Medium / Hard difficulty band values.
        public static SortDifficultyBandProfile GetDefaultProfile(SortDifficultyBand band)
        {
            switch (band)
            {
                case SortDifficultyBand.Easy:
                    return new SortDifficultyBandProfile
                    {
                        DisplayName = "Easy",
                        MinColors = 2,
                        MaxColors = 2,
                        MinShapes = 2,
                        MaxShapes = 2,
                        MinItems = 8,
                        MaxItems = 12,
                        MinBeltSpeed = 0.65f,
                        MaxBeltSpeed = 0.85f,
                        MinSecondsPerItem = 2.2f,
                        MaxSecondsPerItem = 2.5f
                    };
                case SortDifficultyBand.Medium:
                    return new SortDifficultyBandProfile
                    {
                        DisplayName = "Medium",
                        MinColors = 3,
                        MaxColors = 3,
                        MinShapes = 3,
                        MaxShapes = 3,
                        MinItems = 25,
                        MaxItems = 28,
                        MinBeltSpeed = 1.24f,
                        MaxBeltSpeed = 1.32f,
                        MinSecondsPerItem = 1.95f,
                        MaxSecondsPerItem = 2.10f
                    };
                case SortDifficultyBand.Hard:
                    return new SortDifficultyBandProfile
                    {
                        DisplayName = "Hard",
                        MinColors = 3,
                        MaxColors = 3,
                        MinShapes = 3,
                        MaxShapes = 3,
                        MinItems = 32,
                        MaxItems = 38,
                        MinBeltSpeed = 1.42f,
                        MaxBeltSpeed = 1.55f,
                        MinSecondsPerItem = 1.65f,
                        MaxSecondsPerItem = 1.80f
                    };
                default:
                    throw new ArgumentOutOfRangeException(nameof(band), band, null);
            }
        }

        public static SortGeneratedLevelSpec BuildSpec(
            int seed,
            SortDifficultyBand band,
            int levelNumber,
            SortDifficultyBandProfile profile)
        {
            System.Random rng = new System.Random(seed);

            int minColors = Mathf.Clamp(profile.MinColors, 1, AllColors.Length);
            int maxColors = Mathf.Clamp(profile.MaxColors, minColors, AllColors.Length);
            int colorCount = rng.Next(minColors, maxColors + 1);

            int minShapes = Mathf.Clamp(profile.MinShapes, 1, AllShapes.Length);
            int maxShapes = Mathf.Clamp(profile.MaxShapes, minShapes, AllShapes.Length);
            int shapeCount = rng.Next(minShapes, maxShapes + 1);

            SortColor[] colors = PickSubset(AllColors, colorCount, rng);
            SortColor[] bins = (SortColor[])colors.Clone();
            SortShape[] shapes = PickSubset(AllShapes, shapeCount, rng);

            int minItems = Mathf.Max(1, profile.MinItems);
            int maxItems = Mathf.Max(minItems, profile.MaxItems);
            int totalItems = rng.Next(minItems, maxItems + 1);

            float minSpeed = Mathf.Max(0.1f, profile.MinBeltSpeed);
            float maxSpeed = Mathf.Max(minSpeed, profile.MaxBeltSpeed);
            float beltSpeed = (float)Math.Round(
                minSpeed + rng.NextDouble() * (maxSpeed - minSpeed),
                2);

            float minSecPerItem = Mathf.Max(0.5f, profile.MinSecondsPerItem);
            float maxSecPerItem = Mathf.Max(minSecPerItem, profile.MaxSecondsPerItem);
            float secPerItem = (float)(minSecPerItem + rng.NextDouble() * (maxSecPerItem - minSecPerItem));
            float targetTime = Mathf.Max(1f, Mathf.Round(totalItems * secPerItem));

            return new SortGeneratedLevelSpec(
                seed,
                band,
                levelNumber,
                shapes,
                colors,
                bins,
                totalItems,
                beltSpeed,
                targetTime);
        }

        public static SortGenerationReport GenerateAndSaveLevels(
            int baseSeed,
            SortDifficultyBand band,
            int count,
            SortDifficultyBandProfile profile)
        {
            SortGenerationReport report = new SortGenerationReport();
            if (count < 1)
            {
                report.Rejections.Add("Count must be at least 1.");
                return report;
            }

            SortLevelCatalog catalog = AssetDatabase.LoadAssetAtPath<SortLevelCatalog>(SortLevelAssetValidator.CatalogPath);
            if (catalog == null)
            {
                report.Rejections.Add("Cannot generate: SortLevelCatalog is missing at " + SortLevelAssetValidator.CatalogPath + ".");
                return report;
            }

            for (int i = 0; i < count; i++)
            {
                int seed = baseSeed + i;
                int nextLevelNumber = GetNextLevelNumber();
                SortGeneratedLevelSpec spec = BuildSpec(seed, band, nextLevelNumber, profile);
                TrySaveValidatedSpec(spec, catalog, report);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return report;
        }

        public static bool TrySaveValidatedSpec(
            SortGeneratedLevelSpec spec,
            SortLevelCatalog catalog,
            SortGenerationReport report)
        {
            if (catalog == null)
            {
                report.Rejections.Add("Level " + spec.LevelNumber + " rejected: SortLevelCatalog is missing.");
                return false;
            }

            string desiredPath = SortLevelAssetValidator.LevelsFolder + "/Level" + spec.LevelNumber.ToString("00") + ".asset";
            string assetPath = AssetDatabase.GenerateUniqueAssetPath(desiredPath);

            SortLevelDefinition asset = ScriptableObject.CreateInstance<SortLevelDefinition>();
            asset.name = Path.GetFileNameWithoutExtension(assetPath);
            asset.Configure(
                spec.LevelNumber,
                spec.Shapes,
                spec.Colors,
                spec.TotalItemCount,
                spec.BeltSpeed,
                spec.BinColors,
                spec.TargetTimeSeconds);

            AssetDatabase.CreateAsset(asset, assetPath);
            EditorUtility.SetDirty(asset);

            List<SortLevelDefinition> originalCatalog = new List<SortLevelDefinition>();
            if (catalog.Levels != null)
            {
                originalCatalog.AddRange(catalog.Levels);
            }

            List<SortLevelDefinition> updatedCatalog = new List<SortLevelDefinition>(originalCatalog) { asset };
            catalog.Configure(updatedCatalog.ToArray());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();

            SortLevelValidationResult validation = SortLevelAssetValidator.ValidateLevel(asset);
            if (!validation.Passed)
            {
                List<string> reasons = new List<string>();
                for (int i = 0; i < validation.Entries.Count; i++)
                {
                    if (validation.Entries[i].Passed)
                    {
                        continue;
                    }

                    for (int j = 0; j < validation.Entries[i].Issues.Count; j++)
                    {
                        reasons.Add(validation.Entries[i].Issues[j]);
                    }
                }

                // Roll back catalog and delete rejected asset so invalid data is never kept.
                catalog.Configure(originalCatalog.ToArray());
                EditorUtility.SetDirty(catalog);
                AssetDatabase.DeleteAsset(assetPath);
                AssetDatabase.SaveAssets();

                string reasonText = reasons.Count > 0 ? string.Join("; ", reasons) : "Unknown validation failure.";
                report.Rejections.Add("Level " + spec.LevelNumber + " (seed " + spec.Seed + ") REJECTED: " + reasonText);
                return false;
            }

            report.Accepted.Add(spec);
            report.AcceptedPaths.Add(assetPath);
            return true;
        }

        public static int GetNextLevelNumber()
        {
            List<SortLevelDefinition> levels = SortLevelAssetValidator.FindAllLevels();
            int highest = 0;
            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i] != null)
                {
                    highest = Mathf.Max(highest, levels[i].LevelNumber);
                }
            }

            return highest + 1;
        }

        private static T[] PickSubset<T>(T[] pool, int count, System.Random rng)
        {
            List<T> copy = new List<T>(pool);
            for (int i = copy.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                T temp = copy[i];
                copy[i] = copy[j];
                copy[j] = temp;
            }

            T[] result = new T[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = copy[i];
            }

            return result;
        }
    }
}
