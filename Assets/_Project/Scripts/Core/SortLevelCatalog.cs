using UnityEngine;

namespace SortFlowKit
{
    [CreateAssetMenu(menuName = "Sort Flow Kit/Level Catalog", fileName = "SortLevelCatalog")]
    public sealed class SortLevelCatalog : ScriptableObject
    {
        [SerializeField] private SortLevelDefinition[] levels;

        public SortLevelDefinition[] Levels => levels;

        public string ValidateCatalog()
        {
            if (levels == null || levels.Length == 0)
            {
                return "The level catalog is empty.";
            }

            for (int i = 0; i < levels.Length; i++)
            {
                if (levels[i] == null)
                {
                    return "The level catalog contains a missing level at index " + i + ".";
                }

                if (levels[i].LevelNumber != i + 1)
                {
                    return "Level assets must be ordered and numbered consecutively from 1.";
                }

                string error = levels[i].ValidateDefinition();
                if (error != null)
                {
                    return "Level " + levels[i].LevelNumber + ": " + error;
                }
            }

            return null;
        }

        public void Configure(SortLevelDefinition[] definitions)
        {
            levels = (SortLevelDefinition[])definitions.Clone();
        }
    }
}
