using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SortFlowKit
{
    public sealed class SortBoosterShopScreen
    {
        private static readonly SortBooster[] boosters =
        {
            SortBooster.SlowBelt,
            SortBooster.ClearColour,
            SortBooster.ShuffleBelt
        };

        private readonly RectTransform root;
        private readonly TMP_Text balanceText;
        private readonly TMP_Text statusText;
        private readonly TMP_Text[] ownedLabels = new TMP_Text[3];
        private readonly Button[] buyButtons = new Button[3];
        private readonly Button bundleButton;

        public SortBoosterShopScreen(RectTransform parent, UnityEngine.Events.UnityAction onBack)
        {
            root = CreateRect("BoosterShopRoot", parent);
            Stretch(root);

            Image backdrop = root.gameObject.AddComponent<Image>();
            backdrop.color = SortPalette.Background;
            backdrop.raycastTarget = true;

            TMP_Text title = CreateText("BoosterShopTitle", "BOOSTER SHOP", new Vector2(0f, 860f), new Vector2(940f, 104f), 64f, SortPalette.Ink, FontStyles.Bold);
            title.transform.SetParent(root, false);
            TMP_Text subtitle = CreateText("BoosterShopSubtitle", "BUY BOOSTERS WITH COINS OR TOKENS", new Vector2(0f, 755f), new Vector2(940f, 58f), 30f, SortPalette.Accent, FontStyles.Bold);
            subtitle.transform.SetParent(root, false);
            balanceText = CreateText("BoosterShopBalance", "COINS  0     TOKENS  0", new Vector2(0f, 620f), new Vector2(900f, 64f), 30f, SortPalette.Ink, FontStyles.Bold);
            balanceText.transform.SetParent(root, false);

            CreateBoosterRow(0, 400f, "HALF SPEED FOR 10 SECONDS");
            CreateBoosterRow(1, 180f, "REMOVE MOST COMMON COLOUR; +100 EACH");
            CreateBoosterRow(2, -40f, "SHUFFLE THE ITEMS ON THE BELT");

            Image bundlePanel = CreatePanel("TokenBundlePanel", new Vector2(0f, -300f), new Vector2(930f, 170f));
            bundlePanel.transform.SetParent(root, false);
            TMP_Text bundleTitle = CreateText("TokenBundleTitle", "STARTER BOOSTER BUNDLE", new Vector2(-155f, -272f), new Vector2(570f, 48f), 25f, SortPalette.Ink, FontStyles.Bold);
            bundleTitle.transform.SetParent(root, false);
            TMP_Text bundleDescription = CreateText(
                "TokenBundleDescription",
                "3 SLOW BELT  +  3 CLEAR COLOUR  +  3 SHUFFLE",
                new Vector2(-155f, -326f),
                new Vector2(570f, 42f),
                18f,
                SortPalette.MutedInk,
                FontStyles.Bold);
            bundleDescription.transform.SetParent(root, false);
            bundleButton = CreatePurchaseButton(
                "BuyTokenBundleButton",
                "BUY " + SortMergeConfig.TokenBoosterBundleCost + " TOKENS",
                new Vector2(310f, -300f),
                new Vector2(230f, 88f),
                PurchaseBundle);

            statusText = CreateText("BoosterShopStatus", "Purchases save immediately.", new Vector2(0f, -470f), new Vector2(940f, 60f), 25f, SortPalette.Accent, FontStyles.Bold);
            statusText.transform.SetParent(root, false);
            CreateButton("BoosterShopBackButton", "BACK TO LEVELS", new Vector2(0f, -650f), new Vector2(380f, 92f), SortPalette.Panel, onBack);
            root.gameObject.SetActive(false);
        }

        public void Open()
        {
            root.SetAsLastSibling();
            root.gameObject.SetActive(true);
            statusText.text = "Purchases save immediately.";
            Refresh();
        }

        public void Close()
        {
            root.gameObject.SetActive(false);
        }

        public void Refresh()
        {
            balanceText.text = "COINS  " + SortMergeProgress.Coins + "     TOKENS  " + SortMergeProgress.Tokens;
            for (int i = 0; i < boosters.Length; i++)
            {
                SortBooster booster = boosters[i];
                ownedLabels[i].text = SortMergeConfig.BoosterName(booster).ToUpperInvariant() + "  x" + SortMergeProgress.BoosterCount(booster);
                buyButtons[i].interactable = true;
            }

            bundleButton.interactable = true;
        }

        private void CreateBoosterRow(int index, float y, string description)
        {
            SortBooster booster = boosters[index];
            Image panel = CreatePanel("BoosterRow" + booster, new Vector2(0f, y), new Vector2(930f, 170f));
            panel.transform.SetParent(root, false);

            Sprite boosterSprite = KawaiiFoodSprites.ForBooster(booster);
            float textX = boosterSprite != null ? -75f : -155f;
            float textWidth = boosterSprite != null ? 450f : 570f;
            if (boosterSprite != null)
            {
                GameObject iconGo = new GameObject("BoosterIcon" + booster, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                RectTransform iconRect = iconGo.GetComponent<RectTransform>();
                iconRect.SetParent(root, false);
                iconRect.sizeDelta = new Vector2(104f, 104f);
                iconRect.anchoredPosition = new Vector2(-375f, y);
                Image iconImage = iconGo.GetComponent<Image>();
                iconImage.sprite = boosterSprite;
                iconImage.preserveAspect = true;
                iconImage.raycastTarget = false;
            }

            ownedLabels[index] = CreateText(
                "BoosterOwned" + booster,
                SortMergeConfig.BoosterName(booster).ToUpperInvariant() + "  x0",
                new Vector2(textX, y + 28f),
                new Vector2(textWidth, 48f),
                25f,
                SortPalette.Ink,
                FontStyles.Bold);
            ownedLabels[index].transform.SetParent(root, false);

            TMP_Text detail = CreateText(
                "BoosterDescription" + booster,
                description,
                new Vector2(textX, y - 28f),
                new Vector2(textWidth, 42f),
                18f,
                SortPalette.MutedInk,
                FontStyles.Bold);
            detail.transform.SetParent(root, false);

            buyButtons[index] = CreatePurchaseButton(
                "Buy" + booster + "Button",
                "BUY " + SortMergeConfig.BoosterCoinPrice(booster) + " COINS",
                new Vector2(310f, y),
                new Vector2(230f, 88f),
                () => PurchaseBooster(booster));
        }

        private void PurchaseBooster(SortBooster booster)
        {
            if (SortMergeProgress.TryPurchaseBoosterForCoins(booster))
            {
                statusText.text = SortMergeConfig.BoosterName(booster) + " purchased.";
            }
            else
            {
                statusText.text = "NOT ENOUGH COINS FOR " + SortMergeConfig.BoosterName(booster).ToUpperInvariant() + ".";
            }

            Refresh();
        }

        private void PurchaseBundle()
        {
            if (SortMergeProgress.TryPurchaseBoosterBundleForTokens())
            {
                statusText.text = "BOOSTER BUNDLE PURCHASED.";
            }
            else
            {
                statusText.text = "NOT ENOUGH TOKENS FOR THE BUNDLE.";
            }

            Refresh();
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

        private Button CreatePurchaseButton(string name, string label, Vector2 position, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(ProceduralShapeGraphic), typeof(Button));
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(root, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;

            ProceduralShapeGraphic graphic = buttonObject.GetComponent<ProceduralShapeGraphic>();
            graphic.Shape = GraphicShape.Rectangle;
            graphic.FillColor = SortPalette.Accent;
            graphic.OutlineColor = SortPalette.Ink;
            graphic.InnerScale = 0.94f;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = graphic;
            button.transition = Selectable.Transition.ColorTint;
            button.onClick.AddListener(onClick);

            TMP_Text text = CreateText("ButtonLabel", label, Vector2.zero, size, 21f, SortPalette.Ink, FontStyles.Bold);
            text.transform.SetParent(buttonObject.transform, false);
            return button;
        }

        private Button CreateButton(
            string name,
            string label,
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
            graphic.InnerScale = 0.94f;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = graphic;
            button.transition = Selectable.Transition.ColorTint;
            button.onClick.AddListener(onClick);

            TMP_Text text = CreateText("ButtonLabel", label, Vector2.zero, size, 28f, SortPalette.Ink, FontStyles.Bold);
            text.transform.SetParent(buttonObject.transform, false);
            return button;
        }

        private TMP_Text CreateText(
            string name,
            string value,
            Vector2 position,
            Vector2 size,
            float fontSize,
            Color color,
            FontStyles style)
        {
            RectTransform rect = CreateRect(name, root);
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
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            text.characterSpacing = 1.5f;
            return text;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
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
    }
}
