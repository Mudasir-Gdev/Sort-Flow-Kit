using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SortFlowKit
{
    public sealed class SortMergeBoardScreen
    {
        private readonly RectTransform root;
        private readonly TMP_Text coinsText;
        private readonly TMP_Text tokensText;
        private readonly TMP_Text statusText;
        private readonly TMP_Text[] countLabels;
        private readonly TMP_Text[] actionLabels;
        private readonly Button[] tierButtons;
        private readonly float rowWidth;

        public SortMergeBoardScreen(RectTransform parent, UnityEngine.Events.UnityAction onBack)
        {
            root = CreateRect("MergeBoardRoot", parent);
            Stretch(root);
            rowWidth = Mathf.Min(930f, Mathf.Max(320f, parent.rect.width - 48f));

            Image backdrop = root.gameObject.AddComponent<Image>();
            backdrop.color = SortPalette.Background;
            backdrop.raycastTarget = true;

            TMP_Text title = CreateText("MergeBoardTitle", "MERGE BOARD", Vector2.zero, new Vector2(940f, 104f), 64f, SortPalette.Ink, FontStyles.Bold);
            title.transform.SetParent(root, false);
            SetTopInset(title.rectTransform, 220f);

            TMP_Text subtitle = CreateText("MergeBoardSubtitle", "BUILD FOODS BY MERGING MATCHING TIERS", Vector2.zero, new Vector2(940f, 58f), 30f, SortPalette.Accent, FontStyles.Bold);
            subtitle.transform.SetParent(root, false);
            SetTopInset(subtitle.rectTransform, 325f);

            Image coinPanel = CreatePanel("CoinsPanel", new Vector2(-rowWidth * 0.24f, 500f), new Vector2(rowWidth * 0.44f, 78f));
            coinPanel.transform.SetParent(root, false);
            Image tokenPanel = CreatePanel("TokensPanel", new Vector2(rowWidth * 0.24f, 500f), new Vector2(rowWidth * 0.44f, 78f));
            tokenPanel.transform.SetParent(root, false);

            Sprite coinSprite = Resources.Load<Sprite>("KawaiiFood/icon-coin");
            Sprite starSprite = Resources.Load<Sprite>("KawaiiFood/icon-star");
            float coinTextOffset = 0f;
            if (coinSprite != null)
            {
                CreateCurrencyIcon("CoinsIcon", coinSprite, coinPanel.rectTransform.anchoredPosition + new Vector2(-coinPanel.rectTransform.sizeDelta.x * 0.5f + 46f, 0f), 56f);
                coinTextOffset = 24f;
            }
            float tokenTextOffset = 0f;
            if (starSprite != null)
            {
                CreateCurrencyIcon("TokensIcon", starSprite, tokenPanel.rectTransform.anchoredPosition + new Vector2(-tokenPanel.rectTransform.sizeDelta.x * 0.5f + 46f, 0f), 56f);
                tokenTextOffset = 24f;
            }

            coinsText = CreateText("CoinsText", "COINS  0", coinPanel.rectTransform.anchoredPosition + new Vector2(coinTextOffset, 0f), coinPanel.rectTransform.sizeDelta - new Vector2(coinTextOffset * 2f, 0f), 30f, SortPalette.Ink, FontStyles.Bold);
            coinsText.transform.SetParent(root, false);
            tokensText = CreateText("TokensText", "TOKENS  0", tokenPanel.rectTransform.anchoredPosition + new Vector2(tokenTextOffset, 0f), tokenPanel.rectTransform.sizeDelta - new Vector2(tokenTextOffset * 2f, 0f), 30f, SortPalette.Ink, FontStyles.Bold);
            tokensText.transform.SetParent(root, false);

            TMP_Text instructions = CreateText("MergeInstructions", "TAP MERGE WHEN YOU HAVE TWO OF THE SAME TIER", new Vector2(0f, 390f), new Vector2(940f, 54f), 26f, SortPalette.MutedInk, FontStyles.Bold);
            instructions.transform.SetParent(root, false);

            countLabels = new TMP_Text[SortMergeConfig.MaxTier];
            actionLabels = new TMP_Text[SortMergeConfig.MaxTier];
            tierButtons = new Button[SortMergeConfig.MaxTier];
            for (int tier = 1; tier <= SortMergeConfig.MaxTier; tier++)
            {
                CreateTierRow(tier, 268f - (tier - 1) * 162f);
            }

            statusText = CreateText("MergeStatus", "Two matching items become one item of the next tier.", new Vector2(0f, -520f), new Vector2(940f, 58f), 25f, SortPalette.Accent, FontStyles.Bold);
            statusText.transform.SetParent(root, false);
            CreateButton("MergeBoardBackButton", "BACK TO LEVELS", new Vector2(0f, -660f), new Vector2(380f, 92f), SortPalette.Panel, onBack);
            root.gameObject.SetActive(false);
        }

        public void Open()
        {
            root.SetAsLastSibling();
            root.gameObject.SetActive(true);
            statusText.text = "Two matching items become one item of the next tier.";
            Refresh();
        }

        public void Close()
        {
            root.gameObject.SetActive(false);
        }

        public void Refresh()
        {
            coinsText.text = "COINS  " + SortMergeProgress.Coins;
            tokensText.text = "TOKENS  " + SortMergeProgress.Tokens;

            for (int tier = 1; tier <= SortMergeConfig.MaxTier; tier++)
            {
                int index = tier - 1;
                int count = SortMergeProgress.ItemsInTier(tier);
                bool canMerge = tier < SortMergeConfig.MaxTier && count >= 2;
                countLabels[index].text = "x " + count;
                tierButtons[index].interactable = canMerge;
                actionLabels[index].color = canMerge ? SortPalette.Accent : SortPalette.MutedInk;
                actionLabels[index].text = canMerge
                    ? "MERGE\n+" + SortMergeConfig.GetTier(tier + 1).MergeCoins + " COINS"
                    : tier == SortMergeConfig.MaxTier
                        ? "MAX TIER"
                        : "NEED 2";
            }
        }

        private void CreateTierRow(int tier, float y)
        {
            SortMergeTierDefinition definition = SortMergeConfig.GetTier(tier);
            GameObject row = CreateButtonObject(
                "Tier" + tier + "_" + definition.Name + "Button",
                new Vector2(0f, y),
                new Vector2(rowWidth, 142f),
                SortPalette.Panel,
                () => Merge(tier));

            float iconX = -rowWidth * 0.39f;
            float nameX = -rowWidth * 0.14f;
            float countX = rowWidth * 0.16f;
            float actionX = rowWidth * 0.37f;

            Sprite foodSprite = KawaiiFoodSprites.ForMergeTier(tier);
            if (foodSprite != null)
            {
                GameObject iconObject = new GameObject("TierFoodIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                RectTransform iconRect = iconObject.GetComponent<RectTransform>();
                iconRect.SetParent(row.transform, false);
                iconRect.sizeDelta = new Vector2(96f, 96f);
                iconRect.anchoredPosition = new Vector2(iconX, 0f);
                Image iconImage = iconObject.GetComponent<Image>();
                iconImage.sprite = foodSprite;
                iconImage.preserveAspect = true;
                iconImage.raycastTarget = false;
            }
            else
            {
                GameObject iconObject = new GameObject("TierShape", typeof(RectTransform), typeof(CanvasRenderer), typeof(ProceduralShapeGraphic));
                RectTransform iconRect = iconObject.GetComponent<RectTransform>();
                iconRect.SetParent(row.transform, false);
                iconRect.sizeDelta = new Vector2(78f, 78f);
                iconRect.anchoredPosition = new Vector2(iconX, 0f);
                ProceduralShapeGraphic icon = iconObject.GetComponent<ProceduralShapeGraphic>();
                icon.Shape = ToGraphicShape(definition.Shape);
                icon.FillColor = SortPalette.For(definition.Color);
                icon.OutlineColor = SortPalette.Ink;
                icon.raycastTarget = false;
            }

            TMP_Text tierLabel = CreateText(
                "TierName",
                "TIER " + tier + "\n" + definition.Name.ToUpperInvariant(),
                new Vector2(nameX, 0f),
                new Vector2(rowWidth * 0.38f, 100f),
                26f,
                SortPalette.Ink,
                FontStyles.Bold);
            tierLabel.transform.SetParent(row.transform, false);

            countLabels[tier - 1] = CreateText(
                "TierCount",
                "x 0",
                new Vector2(countX, 0f),
                new Vector2(rowWidth * 0.18f, 90f),
                34f,
                SortPalette.Ink,
                FontStyles.Bold);
            countLabels[tier - 1].transform.SetParent(row.transform, false);

            actionLabels[tier - 1] = CreateText(
                "TierAction",
                "NEED 2",
                new Vector2(actionX, 0f),
                new Vector2(rowWidth * 0.19f, 100f),
                22f,
                SortPalette.Accent,
                FontStyles.Bold);
            actionLabels[tier - 1].transform.SetParent(row.transform, false);

            tierButtons[tier - 1] = row.GetComponent<Button>();
        }

        private void Merge(int tier)
        {
            if (SortMergeProgress.TryMerge(tier, out int coinsEarned))
            {
                SortMergeTierDefinition result = SortMergeConfig.GetTier(tier + 1);
                statusText.text = result.Name.ToUpperInvariant() + " CREATED  +" + coinsEarned + " COINS";
                SortFlowAudioManager.Play(SortFlowSfx.Merge);
                SortFlowAudioManager.Play(SortFlowSfx.Coin);
            }
            else
            {
                statusText.text = tier == SortMergeConfig.MaxTier
                    ? "TIER " + tier + " IS THE MAXIMUM."
                    : "YOU NEED TWO TIER " + tier + " ITEMS TO MERGE.";
            }

            Refresh();
        }

        private void CreateCurrencyIcon(string name, Sprite sprite, Vector2 position, float size)
        {
            GameObject iconObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform iconRect = iconObject.GetComponent<RectTransform>();
            iconRect.SetParent(root, false);
            iconRect.sizeDelta = new Vector2(size, size);
            iconRect.anchoredPosition = position;
            Image iconImage = iconObject.GetComponent<Image>();
            iconImage.sprite = sprite;
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
        }

        private Image CreatePanel(string name, Vector2 position, Vector2 size)
        {
            RectTransform rect = CreateRect(name, root);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = SortPalette.Panel;
            image.raycastTarget = false;
            return image;
        }

        private Button CreateButton(
            string name,
            string label,
            Vector2 position,
            Vector2 size,
            Color fill,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = CreateButtonObject(name, position, size, fill, onClick);
            TMP_Text text = CreateText("ButtonLabel", label, Vector2.zero, size, 28f, SortPalette.Ink, FontStyles.Bold);
            text.transform.SetParent(buttonObject.transform, false);
            return buttonObject.GetComponent<Button>();
        }

        private GameObject CreateButtonObject(
            string name,
            Vector2 position,
            Vector2 size,
            Color fill,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(ProceduralShapeGraphic), typeof(Button));
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(root, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;

            ProceduralShapeGraphic graphic = buttonObject.GetComponent<ProceduralShapeGraphic>();
            graphic.Shape = GraphicShape.Rectangle;
            graphic.FillColor = fill;
            graphic.OutlineColor = SortPalette.Ink;
            graphic.InnerScale = 0.96f;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = graphic;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.disabledColor = new Color(0.72f, 0.72f, 0.72f, 1f);
            colors.fadeDuration = 0.1f;
            button.colors = colors;
            button.onClick.AddListener(onClick);
            SortFlowAudioManager.BindButton(button);
            return buttonObject;
        }

        private static TMP_Text CreateText(
            string name,
            string value,
            Vector2 position,
            Vector2 size,
            float fontSize,
            Color color,
            FontStyles style)
        {
            RectTransform rect = CreateRect(name, null);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (TMP_Settings.defaultFontAsset == null)
            {
                throw new InvalidOperationException("TMP Essential Resources must be imported before building the Sort Flow UI.");
            }

            text.font = TMP_Settings.defaultFontAsset;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.raycastTarget = false;
            text.characterSpacing = 1.5f;
            return text;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            if (parent != null)
            {
                rect.SetParent(parent, false);
            }

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetTopInset(RectTransform rect, float inset)
        {
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, -inset);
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
                    throw new ArgumentOutOfRangeException(nameof(shape), shape, null);
            }
        }
    }
}
