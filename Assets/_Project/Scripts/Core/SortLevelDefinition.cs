using System;
using UnityEngine;

namespace SortFlowKit
{
    [CreateAssetMenu(menuName = "Sort Flow Kit/Level Definition", fileName = "SortLevel")]
    public sealed class SortLevelDefinition : ScriptableObject
    {
        [SerializeField, Min(1)] private int levelNumber = 1;
        [SerializeField] private SortShape[] itemShapes = { SortShape.Circle };
        [SerializeField] private SortColor[] itemColors = { SortColor.Coral };
        [SerializeField, Min(1)] private int totalItemCount = 8;
        [SerializeField, Min(0.1f)] private float beltSpeed = 1f;
        [SerializeField] private SortColor[] binColors = { SortColor.Coral };
        [SerializeField, Min(1f)] private float targetTimeSeconds = 30f;

        public int LevelNumber => levelNumber;
        public SortShape[] ItemShapes => itemShapes;
        public SortColor[] ItemColors => itemColors;
        public int TotalItemCount => totalItemCount;
        public float BeltSpeed => beltSpeed;
        public SortColor[] BinColors => binColors;
        public int BinCount => binColors == null ? 0 : binColors.Length;
        public float TargetTimeSeconds => targetTimeSeconds;

        public string ValidateDefinition()
        {
            if (levelNumber < 1 || totalItemCount < 1 || beltSpeed <= 0f || targetTimeSeconds <= 0f)
            {
                return "Level number, item count, belt speed, and target time must be positive.";
            }

            if (itemShapes == null || itemShapes.Length == 0 || itemColors == null || itemColors.Length == 0 ||
                binColors == null || binColors.Length == 0 || binColors.Length > 3)
            {
                return "A level needs at least one shape, item color, and bin, and no more than three bins.";
            }

            for (int i = 0; i < binColors.Length; i++)
            {
                for (int j = i + 1; j < binColors.Length; j++)
                {
                    if (binColors[i] == binColors[j])
                    {
                        return "A level cannot define duplicate color bins.";
                    }
                }
            }

            for (int i = 0; i < itemColors.Length; i++)
            {
                bool hasBin = false;
                for (int j = 0; j < binColors.Length; j++)
                {
                    if (itemColors[i] == binColors[j])
                    {
                        hasBin = true;
                        break;
                    }
                }

                if (!hasBin)
                {
                    return "Every item color must have a matching bin.";
                }
            }

            return null;
        }

        public void Configure(
            int number,
            SortShape[] shapes,
            SortColor[] colors,
            int itemCount,
            float speed,
            SortColor[] bins,
            float targetTime)
        {
            levelNumber = number;
            itemShapes = (SortShape[])shapes.Clone();
            itemColors = (SortColor[])colors.Clone();
            totalItemCount = itemCount;
            beltSpeed = speed;
            binColors = (SortColor[])bins.Clone();
            targetTimeSeconds = targetTime;
        }

        private void OnValidate()
        {
            levelNumber = Mathf.Max(1, levelNumber);
            totalItemCount = Mathf.Max(1, totalItemCount);
            beltSpeed = Mathf.Max(0.1f, beltSpeed);
            targetTimeSeconds = Mathf.Max(1f, targetTimeSeconds);
        }
    }
}
