using UnityEngine;
using UnityEngine.UI;

namespace SortFlowKit
{
    public sealed class ConveyorItemView : MonoBehaviour
    {
        private ConveyorGameController owner;
        private bool hasClickHandler;
        private int animationVersion;
        private Image spriteImage;
        private bool usingSprite;

        public RectTransform RectTransform { get; private set; }
        public ProceduralShapeGraphic ShapeGraphic { get; private set; }
        public Button Button { get; private set; }
        public CanvasGroup CanvasGroup { get; private set; }
        public SortShape Shape { get; private set; }
        public SortColor ItemColor { get; private set; }
        public int SlotIndex { get; private set; }
        public bool IsResolving { get; private set; }

        public void Configure(ConveyorGameController controller)
        {
            owner = controller;
            RectTransform = GetComponent<RectTransform>();
            ShapeGraphic = GetComponent<ProceduralShapeGraphic>();
            Button = GetComponent<Button>();
            CanvasGroup = GetComponent<CanvasGroup>();

            if (RectTransform == null || ShapeGraphic == null || Button == null || CanvasGroup == null)
            {
                throw new MissingComponentException("A pooled conveyor item is missing a required UI component.");
            }

            Button.targetGraphic = ShapeGraphic;
            Button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = Button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.disabledColor = SortPalette.Panel;
            colors.fadeDuration = 0.1f;
            Button.colors = colors;

            if (!hasClickHandler)
            {
                Button.onClick.AddListener(HandleClicked);
                hasClickHandler = true;
            }
        }

        public void SetItem(SortShape shape, SortColor itemColor, int slotIndex, float size)
        {
            CancelAnimations();
            Shape = shape;
            ItemColor = itemColor;
            SlotIndex = slotIndex;
            IsResolving = false;
            ResetVisualTransform();
            RectTransform.sizeDelta = new Vector2(size, size);
            CanvasGroup.alpha = 1f;
            ShapeGraphic.Shape = ToGraphicShape(shape);
            ShapeGraphic.OutlineColor = SortPalette.Ink;

            Sprite foodSprite = KawaiiFoodSprites.ForItem(itemColor, shape);
            usingSprite = foodSprite != null;
            if (usingSprite)
            {
                EnsureSpriteImage();
                spriteImage.sprite = foodSprite;
                spriteImage.color = Color.white;
                spriteImage.enabled = true;
                spriteImage.rectTransform.anchorMin = Vector2.zero;
                spriteImage.rectTransform.anchorMax = Vector2.one;
                spriteImage.rectTransform.offsetMin = new Vector2(4f, 4f);
                spriteImage.rectTransform.offsetMax = new Vector2(-4f, -4f);
                spriteImage.rectTransform.localRotation = Quaternion.identity;
                spriteImage.rectTransform.localEulerAngles = Vector3.zero;
                spriteImage.rectTransform.localScale = Vector3.one;
                ShapeGraphic.FillColor = new Color32(255, 255, 255, 0);
                ShapeGraphic.OutlineColor = new Color32(255, 255, 255, 0);
            }
            else
            {
                if (spriteImage != null)
                {
                    spriteImage.enabled = false;
                }
                ShapeGraphic.FillColor = SortPalette.For(itemColor);
            }
        }

        private void ResetVisualTransform()
        {
            RectTransform.localRotation = Quaternion.identity;
            RectTransform.localEulerAngles = Vector3.zero;
            RectTransform.localScale = Vector3.one;
            if (spriteImage != null)
            {
                spriteImage.rectTransform.localRotation = Quaternion.identity;
                spriteImage.rectTransform.localEulerAngles = Vector3.zero;
                spriteImage.rectTransform.localScale = Vector3.one;
            }
        }

        private void EnsureSpriteImage()
        {
            if (spriteImage != null)
            {
                return;
            }

            GameObject go = new GameObject("FoodSprite", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(RectTransform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(4f, 4f);
            rt.offsetMax = new Vector2(-4f, -4f);
            spriteImage = go.GetComponent<Image>();
            spriteImage.preserveAspect = true;
            spriteImage.raycastTarget = false;
        }

        public void SetSlotIndex(int slotIndex)
        {
            SlotIndex = slotIndex;
        }

        public void SetResolving(bool resolving)
        {
            IsResolving = resolving;
            Button.interactable = !resolving;
        }

        public void SetSelected(bool selected)
        {
            RectTransform.localRotation = Quaternion.identity;
            RectTransform.localEulerAngles = Vector3.zero;
            if (usingSprite)
            {
                ShapeGraphic.OutlineColor = new Color32(255, 255, 255, 0);
                RectTransform.localScale = selected ? Vector3.one * 1.14f : Vector3.one;
            }
            else
            {
                ShapeGraphic.OutlineColor = selected ? SortPalette.Accent : SortPalette.Ink;
                RectTransform.localScale = selected ? Vector3.one * 1.08f : Vector3.one;
            }
        }

        public int BeginAnimation()
        {
            return ++animationVersion;
        }

        public bool IsAnimationCurrent(int version)
        {
            return animationVersion == version;
        }

        public void CancelAnimations()
        {
            animationVersion++;
        }

        public void PrepareForPool()
        {
            CancelAnimations();
            IsResolving = false;
            Button.interactable = true;
            CanvasGroup.alpha = 1f;
            ResetVisualTransform();
            RectTransform.anchoredPosition = Vector2.zero;
            ShapeGraphic.OutlineColor = SortPalette.Ink;
        }

        private void HandleClicked()
        {
            if (owner != null)
            {
                owner.SelectItem(this);
            }
        }

        private static GraphicShape ToGraphicShape(SortShape shape)
        {
            switch (shape)
            {
                case SortShape.Circle:
                    return GraphicShape.Circle;
                case SortShape.Square:
                    return GraphicShape.Square;
                case SortShape.Triangle:
                    return GraphicShape.Triangle;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(shape), shape, null);
            }
        }
    }
}
