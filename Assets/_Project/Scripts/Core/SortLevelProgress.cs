using UnityEngine;

namespace SortFlowKit
{
    public static class SortLevelProgress
    {
        private const string UnlockedLevelKey = "SortFlowKit.Progress.UnlockedLevel";
        private const string LevelKeyPrefix = "SortFlowKit.Progress.Level.";

        public static int HighestUnlockedLevel => Mathf.Max(1, PlayerPrefs.GetInt(UnlockedLevelKey, 1));

        public static bool IsUnlocked(int levelNumber)
        {
            return levelNumber > 0 && levelNumber <= HighestUnlockedLevel;
        }

        public static int StarsFor(int levelNumber)
        {
            return PlayerPrefs.GetInt(LevelKeyPrefix + levelNumber + ".Stars", 0);
        }

        public static int BestScoreFor(int levelNumber)
        {
            return PlayerPrefs.GetInt(LevelKeyPrefix + levelNumber + ".BestScore", 0);
        }

        public static void RecordCompletion(int levelNumber, int stars, int score)
        {
            string levelKey = LevelKeyPrefix + levelNumber + ".";
            PlayerPrefs.SetInt(levelKey + "Stars", Mathf.Max(stars, StarsFor(levelNumber)));
            PlayerPrefs.SetInt(levelKey + "BestScore", Mathf.Max(score, BestScoreFor(levelNumber)));
            PlayerPrefs.SetInt(UnlockedLevelKey, Mathf.Max(HighestUnlockedLevel, levelNumber + 1));
            PlayerPrefs.Save();
        }
    }
}
