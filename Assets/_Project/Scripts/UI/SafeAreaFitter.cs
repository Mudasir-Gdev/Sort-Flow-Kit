using System;
using UnityEngine;

namespace SortFlowKit
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;
        private bool hasAppliedSafeArea;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            ApplySafeArea(Screen.safeArea);
        }

        private void Update()
        {
            Vector2Int screenSize = new Vector2Int(Screen.width, Screen.height);
            Rect safeArea = Screen.safeArea;
            if (!hasAppliedSafeArea || screenSize != lastScreenSize || safeArea != lastSafeArea)
            {
                ApplySafeArea(safeArea);
            }
        }

        public void ApplySafeArea(Rect safeArea)
        {
            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }

            if (Screen.width <= 0 || Screen.height <= 0)
            {
                throw new InvalidOperationException("The screen must have a positive width and height before applying a safe area.");
            }

            if (safeArea.width <= 0f || safeArea.height <= 0f ||
                safeArea.xMin < 0f || safeArea.yMin < 0f ||
                safeArea.xMax > Screen.width || safeArea.yMax > Screen.height)
            {
                throw new ArgumentOutOfRangeException(nameof(safeArea), safeArea, "The safe area must be a non-empty rectangle inside the screen.");
            }

            rectTransform.anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.yMin / Screen.height);
            rectTransform.anchorMax = new Vector2(safeArea.xMax / Screen.width, safeArea.yMax / Screen.height);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            lastSafeArea = safeArea;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
            hasAppliedSafeArea = true;
        }
    }
}
