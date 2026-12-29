using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace SortFlowKit
{
    public sealed class ConveyorGameController : MonoBehaviour
    {
        private const float BeltCenterY = 10f;
        private const float BinRowY = -225f;
        private const float TitleY = 860f;
        private const string CatalogResourcePath = "SortLevels/SortLevelCatalog";

        private static readonly SortBooster[] availableBoosters =
        {
            SortBooster.SlowBelt,
            SortBooster.ClearColour,
            SortBooster.ShuffleBelt
        };

        [SerializeField] private Canvas targetCanvas;
        [SerializeField, Min(3)] private int beltCapacity = 6;
        [SerializeField, Min(0.25f)] private float spawnInterval = 1.15f;
        [SerializeField, Min(0.25f)] private float advanceInterval = 0.78f;
        [SerializeField, Min(0.05f)] private float travelDuration = 0.18f;
        [SerializeField, Min(0.05f)] private float wrongBinShakeDuration = 0.24f;

        private RectTransform safeAreaRoot;
        private RectTransform gameplayRoot;
        private RectTransform levelSelectRoot;
        private RectTransform levelGridContent;
        private RectTransform binRoot;
        private RectTransform[] binTargets;
        private SortColor[] activeBinColors;
        private TMP_Text scoreText;
        private TMP_Text statusText;
        private TMP_Text levelTitleText;
        private TMP_Text runDetailsText;
        private TMP_Text lostScoreText;
        private TMP_Text wonDetailsText;
        private TMP_Text wonStarsText;
        private TMP_Text muteToggleText;
        private GameObject lostOverlay;
        private GameObject wonOverlay;
        private GameObject nextLevelButton;
        private GameObject gameplayLevelSelectButton;
        private Button muteToggleButton;
        private SortLevelCatalog levelCatalog;
        private SortLevelDefinition currentLevel;
        private SortMergeBoardScreen mergeBoardScreen;
        private SortBoosterShopScreen boosterShopScreen;
        private readonly Button[] boosterButtons = new Button[3];
        private readonly TMP_Text[] boosterLabels = new TMP_Text[3];
        private ConveyorItemView[] beltSlots;
        private Queue<ConveyorItemView> itemPool;
        private ConveyorItemView selectedItem;
        private float spawnTimer;
        private float advanceTimer;
        private float elapsedSeconds;
        private float baseAdvanceInterval;
        private float slowBeltRemaining;
        private float slotSpacing;
        private float firstSlotX;
        private float itemSize;
        private int activeItemCount;
        private int currentLevelNumber;
        private int spawnedItems;
        private int currentScore;
        private int runBonusScore;
        private int lastSlowBeltDisplaySeconds = -1;
        private bool initialized;

        public SortRunState State { get; private set; } = SortRunState.Menu;
        public int SortedItems { get; private set; }
        public int WrongSorts { get; private set; }
        public int ActiveItemCount => activeItemCount;
        public int AvailablePooledItems => itemPool == null ? 0 : itemPool.Count;
        public int BeltCapacity => beltCapacity;
        public int CurrentLevelNumber => currentLevelNumber;
        public int SpawnedItems => spawnedItems;
        public float ElapsedSeconds => elapsedSeconds;
        public int CurrentScore => currentScore;

        public event Action<SortRunState> StateChanged;
        public event Action<int> ScoreChanged;

        private void OnValidate()
        {
            beltCapacity = Mathf.Max(3, beltCapacity);
            spawnInterval = Mathf.Max(0.25f, spawnInterval);
            advanceInterval = Mathf.Max(0.25f, advanceInterval);
            travelDuration = Mathf.Max(0.05f, travelDuration);
            wrongBinShakeDuration = Mathf.Max(0.05f, wrongBinShakeDuration);
        }

        private void Start()
        {
            SortFlowAudioManager.EnsureCreated();
            InitializeSceneReferences();
            levelCatalog = Resources.Load<SortLevelCatalog>(CatalogResourcePath);
            if (levelCatalog == null)
            {
                throw new InvalidOperationException("Missing level catalog at Resources/" + CatalogResourcePath + ".");
            }

            string catalogError = levelCatalog.ValidateCatalog();
            if (catalogError != null)
            {
                throw new InvalidOperationException(catalogError);
            }

            BuildUi();
            CreateItemPool();
            CreateLostOverlay();
            CreateWonOverlay();
            mergeBoardScreen = new SortMergeBoardScreen(safeAreaRoot, OpenLevelSelect);
            boosterShopScreen = new SortBoosterShopScreen(safeAreaRoot, OpenLevelSelect);
            CreateMuteToggleButton();
            initialized = true;
            OpenLevelSelect();
        }

        private void Update()
        {
            if (!initialized || State != SortRunState.Playing)
            {
                return;
            }

            elapsedSeconds += Time.deltaTime;
            UpdateRunDetails();
            UpdateSlowBeltTimer();
            spawnTimer += Time.deltaTime;
            advanceTimer += Time.deltaTime;

            while (spawnTimer >= spawnInterval && State == SortRunState.Playing &&
                   currentLevel != null && spawnedItems < currentLevel.TotalItemCount)
            {
                spawnTimer -= spawnInterval;
                SpawnRandomItem();
            }

            while (advanceTimer >= advanceInterval && State == SortRunState.Playing)
            {
                advanceTimer -= advanceInterval;
                AdvanceItems();
            }
        }

        public ConveyorItemView GetItemAtSlot(int slotIndex)
        {
            if (beltSlots == null)
            {
                throw new InvalidOperationException("The conveyor has not been initialized.");
            }

            if (slotIndex < 0 || slotIndex >= beltSlots.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(slotIndex), slotIndex, null);
            }

            return beltSlots[slotIndex];
        }

        public ConveyorItemView FindFirstActiveItem()
        {
            if (beltSlots == null)
            {
                return null;
            }

            for (int i = 0; i < beltSlots.Length; i++)
            {
                if (beltSlots[i] != null && !beltSlots[i].IsResolving)
                {
                    return beltSlots[i];
                }
            }

            return null;
        }

        public bool TrySpawnItem(SortShape shape, SortColor itemColor)
        {
            if (State != SortRunState.Playing || currentLevel == null || spawnedItems >= currentLevel.TotalItemCount)
            {
                return false;
            }

            if (!Contains(currentLevel.ItemShapes, shape) || !Contains(currentLevel.ItemColors, itemColor))
            {
                return false;
            }

            if (beltSlots[0] != null)
            {
                if (activeItemCount == beltSlots.Length)
                {
                    SetState(SortRunState.Lost);
                }

                return false;
            }

            ConveyorItemView item = RentItem();
            item.SetItem(shape, itemColor, 0, itemSize);
            item.RectTransform.anchoredPosition = GetSlotPosition(0);
            beltSlots[0] = item;
            activeItemCount++;
            spawnedItems++;
            item.gameObject.SetActive(true);
            StartCoroutine(SpawnPop(item));

            UpdateRunDetails();
            if (activeItemCount >= beltSlots.Length)
            {
                SetState(SortRunState.Lost);
            }

            return true;
        }

        public void SelectItem(ConveyorItemView item)
        {
            if (State != SortRunState.Playing || item == null || item.IsResolving || !item.gameObject.activeInHierarchy)
            {
                return;
            }

            if (selectedItem == item)
            {
                selectedItem.SetSelected(false);
                selectedItem = null;
                statusText.text = "Tap a food item, then choose its crate.";
                return;
            }

            if (selectedItem != null)
            {
                selectedItem.SetSelected(false);
            }

            selectedItem = item;
            selectedItem.SetSelected(true);
            SortFlowAudioManager.Play(SortFlowSfx.Tap);
            statusText.text = "Choose the " + SortPalette.NameOf(item.ItemColor) + " bin.";
        }

        public void SelectBin(SortColor binColor)
        {
            if (State != SortRunState.Playing)
            {
                return;
            }

            if (selectedItem == null)
            {
                statusText.text = "Tap a food item first.";
                return;
            }

            ConveyorItemView item = selectedItem;
            selectedItem = null;
            item.SetSelected(false);
            item.SetResolving(true);
            StartCoroutine(SortItem(item, binColor));
        }

        public bool UseSlowBeltBooster()
        {
            if (State != SortRunState.Playing || !SortMergeProgress.TryConsumeBooster(SortBooster.SlowBelt))
            {
                if (State == SortRunState.Playing)
                {
                    statusText.text = "No Slow Belt boosters left.";
                }

                RefreshBoosterHud();
                return false;
            }

            slowBeltRemaining = SortMergeConfig.SlowBeltDurationSeconds;
            advanceInterval = baseAdvanceInterval * 2f;
            lastSlowBeltDisplaySeconds = -1;
            SortFlowAudioManager.Play(SortFlowSfx.Booster);
            UpdateSlowBeltTimer();
            RefreshBoosterHud();
            return true;
        }

        public bool UseClearColourBooster()
        {
            if (State != SortRunState.Playing)
            {
                return false;
            }

            int[] colourCounts = new int[Enum.GetValues(typeof(SortColor)).Length];
            int availableItems = 0;
            for (int i = 0; i < beltSlots.Length; i++)
            {
                ConveyorItemView item = beltSlots[i];
                if (item != null && !item.IsResolving)
                {
                    colourCounts[(int)item.ItemColor]++;
                    availableItems++;
                }
            }

            if (availableItems == 0)
            {
                statusText.text = "No belt items are ready to clear.";
                return false;
            }

            int mostCommonCount = 0;
            for (int i = 0; i < colourCounts.Length; i++)
            {
                mostCommonCount = Mathf.Max(mostCommonCount, colourCounts[i]);
            }

            SortColor mostCommonColour = SortColor.Coral;
            for (int i = 0; i < beltSlots.Length; i++)
            {
                ConveyorItemView item = beltSlots[i];
                if (item != null && !item.IsResolving && colourCounts[(int)item.ItemColor] == mostCommonCount)
                {
                    mostCommonColour = item.ItemColor;
                    break;
                }
            }

            List<ConveyorItemView> itemsToClear = new List<ConveyorItemView>(mostCommonCount);
            for (int i = 0; i < beltSlots.Length; i++)
            {
                ConveyorItemView item = beltSlots[i];
                if (item != null && !item.IsResolving && item.ItemColor == mostCommonColour)
                {
                    itemsToClear.Add(item);
                }
            }

            if (!SortMergeProgress.TryConsumeBooster(SortBooster.ClearColour))
            {
                statusText.text = "No Clear Colour boosters left.";
                RefreshBoosterHud();
                return false;
            }

            SortFlowAudioManager.Play(SortFlowSfx.Booster);
            for (int i = 0; i < itemsToClear.Count; i++)
            {
                ConveyorItemView item = itemsToClear[i];
                int slot = item.SlotIndex;
                if (selectedItem == item)
                {
                    selectedItem = null;
                }

                item.SetSelected(false);
                item.SetResolving(true);
                item.CancelAnimations();
                beltSlots[slot] = null;
                activeItemCount--;
                SortedItems++;
                ReturnItem(item);
            }

            int pointsAwarded = itemsToClear.Count * SortMergeConfig.ClearColourScorePerItem;
            runBonusScore += pointsAwarded;
            UpdateScoreText();
            ScoreChanged?.Invoke(SortedItems);
            statusText.text = "Cleared " + itemsToClear.Count + " " + SortPalette.NameOf(mostCommonColour) + " items  +" + pointsAwarded + " SCORE.";
            RefreshBoosterHud();

            if (SortedItems >= currentLevel.TotalItemCount)
            {
                CompleteLevel();
            }

            return true;
        }

        public bool UseShuffleBeltBooster()
        {
            if (State != SortRunState.Playing)
            {
                return false;
            }

            List<int> occupiedSlots = new List<int>();
            List<ConveyorItemView> items = new List<ConveyorItemView>();
            for (int i = 0; i < beltSlots.Length; i++)
            {
                if (beltSlots[i] != null && !beltSlots[i].IsResolving)
                {
                    occupiedSlots.Add(i);
                    items.Add(beltSlots[i]);
                }
            }

            if (items.Count < 2)
            {
                statusText.text = "At least two belt items are needed to shuffle.";
                return false;
            }

            if (!SortMergeProgress.TryConsumeBooster(SortBooster.ShuffleBelt))
            {
                statusText.text = "No Shuffle Belt boosters left.";
                RefreshBoosterHud();
                return false;
            }

            SortFlowAudioManager.Play(SortFlowSfx.Booster);
            for (int i = items.Count - 1; i > 0; i--)
            {
                int swapIndex = UnityEngine.Random.Range(0, i + 1);
                ConveyorItemView item = items[i];
                items[i] = items[swapIndex];
                items[swapIndex] = item;
            }

            bool orderChanged = false;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != beltSlots[occupiedSlots[i]])
                {
                    orderChanged = true;
                    break;
                }
            }

            if (!orderChanged)
            {
                ConveyorItemView item = items[0];
                items[0] = items[1];
                items[1] = item;
            }

            for (int i = 0; i < items.Count; i++)
            {
                int slot = occupiedSlots[i];
                ConveyorItemView item = items[i];
                beltSlots[slot] = item;
                item.SetSlotIndex(slot);
                StartCoroutine(MoveTo(item, GetSlotPosition(slot), travelDuration));
            }

            statusText.text = "Belt shuffled.";
            RefreshBoosterHud();
            return true;
        }

        public void RestartRun()
        {
            if (!initialized || currentLevelNumber < 1)
            {
                return;
            }

            StartLevel(currentLevelNumber);
        }

        public bool StartLevel(int levelNumber)
        {
            if (!initialized)
            {
                return false;
            }

            if (levelNumber < 1 || levelNumber > levelCatalog.Levels.Length || !SortLevelProgress.IsUnlocked(levelNumber))
            {
                return false;
            }

            mergeBoardScreen?.Close();
            boosterShopScreen?.Close();
            StopAllCoroutines();
            for (int i = 0; i < beltSlots.Length; i++)
            {
                if (beltSlots[i] != null)
                {
                    ReturnItem(beltSlots[i]);
                    beltSlots[i] = null;
                }
            }

            selectedItem = null;
            activeItemCount = 0;
            currentLevelNumber = levelNumber;
            currentLevel = levelCatalog.Levels[levelNumber - 1];
            SortedItems = 0;
            WrongSorts = 0;
            spawnedItems = 0;
            currentScore = 0;
            runBonusScore = 0;
            spawnTimer = 0f;
            advanceTimer = 0f;
            elapsedSeconds = 0f;
            baseAdvanceInterval = 1f / currentLevel.BeltSpeed;
            advanceInterval = baseAdvanceInterval;
            slowBeltRemaining = 0f;
            lastSlowBeltDisplaySeconds = -1;
            activeBinColors = currentLevel.BinColors;
            CreateBins();
            levelTitleText.text = "LEVEL " + currentLevelNumber.ToString("00");
            scoreText.text = "SORTED  00 / " + currentLevel.TotalItemCount.ToString("00");
            lostOverlay.SetActive(false);
            wonOverlay.SetActive(false);
            levelSelectRoot.gameObject.SetActive(false);
            gameplayRoot.gameObject.SetActive(true);
            statusText.text = "Tap a food, then choose its matching crate.";
            UpdateRunDetails();
            ScoreChanged?.Invoke(SortedItems);
            SetState(SortRunState.Playing);
            RefreshBoosterHud();
            KeepMuteToggleVisible();
            return true;
        }

        public void OpenLevelSelect()
        {
            if (!initialized)
            {
                return;
            }

            mergeBoardScreen?.Close();
            boosterShopScreen?.Close();
            StopAllCoroutines();
            for (int i = 0; i < beltSlots.Length; i++)
            {
                if (beltSlots[i] != null)
                {
                    ReturnItem(beltSlots[i]);
                    beltSlots[i] = null;
                }
            }

            selectedItem = null;
            activeItemCount = 0;
            currentLevel = null;
            gameplayRoot.gameObject.SetActive(false);
            levelSelectRoot.gameObject.SetActive(true);
            UpdateLevelSelect();
            SetState(SortRunState.Menu);
            KeepMuteToggleVisible();
        }

        public void OpenMergeBoard()
        {
            if (!initialized || State != SortRunState.Menu || mergeBoardScreen == null)
            {
                return;
            }

            boosterShopScreen?.Close();
            levelSelectRoot.gameObject.SetActive(false);
            mergeBoardScreen.Open();
            KeepMuteToggleVisible();
        }

        public void OpenBoosterShop()
        {
            if (!initialized || State != SortRunState.Menu || boosterShopScreen == null)
            {
                return;
            }

            mergeBoardScreen?.Close();
            levelSelectRoot.gameObject.SetActive(false);
            boosterShopScreen.Open();
            KeepMuteToggleVisible();
        }

        public void StartNextLevel()
        {
            int nextLevel = currentLevelNumber + 1;
            if (nextLevel <= levelCatalog.Levels.Length)
            {
                StartLevel(nextLevel);
            }
            else
            {
                OpenLevelSelect();
            }
        }

        private void InitializeSceneReferences()
        {
            if (targetCanvas == null)
            {
                targetCanvas = FindAnyObjectByType<Canvas>();
            }

            if (targetCanvas == null)
            {
                throw new InvalidOperationException("ConveyorGameController requires a Canvas in the active scene.");
            }

            targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

            if (targetCanvas.GetComponent<GraphicRaycaster>() == null)
            {
                targetCanvas.gameObject.AddComponent<GraphicRaycaster>();
            }

            EventSystem eventSystem = FindAnyObjectByType<EventSystem>();
            if (eventSystem == null)
            {
                GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventSystem = eventSystemObject.GetComponent<EventSystem>();
            }

            InputSystemUIInputModule inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
            if (inputModule == null)
            {
                inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            }

            inputModule.AssignDefaultActions();

            CanvasScaler scaler = targetCanvas.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = targetCanvas.gameObject.AddComponent<CanvasScaler>();
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 1f;
        }

        private void BuildUi()
        {
            CreateImage("SortFlowBackground", targetCanvas.transform, SortPalette.Background, true, true);

            safeAreaRoot = CreateRect("SafeAreaRoot", targetCanvas.transform);
            Stretch(safeAreaRoot);
            safeAreaRoot.gameObject.AddComponent<SafeAreaFitter>().ApplySafeArea(Screen.safeArea);
            Canvas.ForceUpdateCanvases();

            gameplayRoot = CreateRect("GameplayRoot", safeAreaRoot);
            Stretch(gameplayRoot);
            levelSelectRoot = CreateRect("LevelSelect", safeAreaRoot);
            Stretch(levelSelectRoot);
            BuildLevelSelect();

            CreateText("GameTitle", gameplayRoot, "SORT FLOW", new Vector2(0f, TitleY), new Vector2(900f, 100f), 58f, SortPalette.Ink, FontStyles.Bold);
            levelTitleText = CreateText("LevelTitle", gameplayRoot, "LEVEL 01", new Vector2(0f, 715f), new Vector2(560f, 72f), 42f, SortPalette.Accent, FontStyles.Bold);
            scoreText = CreateText("Score", gameplayRoot, "SORTED  00 / 00", new Vector2(0f, 625f), new Vector2(720f, 68f), 38f, SortPalette.Ink, FontStyles.Bold);
            runDetailsText = CreateText("RunDetails", gameplayRoot, "MISTAKES  0     TIME  0s", new Vector2(0f, 555f), new Vector2(800f, 52f), 27f, SortPalette.MutedInk, FontStyles.Bold);
            CreateText("Instructions", gameplayRoot, "TAP A FOOD ITEM, THEN MATCH ITS CRATE BELOW", new Vector2(0f, 470f), new Vector2(940f, 54f), 28f, SortPalette.MutedInk, FontStyles.Normal);
            CreateBoosterHud();

            ConfigureBeltLayout();
            CreateBeltVisuals();
            binRoot = CreateRect("BinRow", gameplayRoot);
            statusText = CreateText("Status", gameplayRoot, "Tap a food item, then choose its crate.", new Vector2(0f, -475f), new Vector2(940f, 60f), 28f, SortPalette.MutedInk, FontStyles.Bold);
            gameplayLevelSelectButton = CreateButton(gameplayRoot, "LevelSelectButton", "LEVEL SELECT", new Vector2(0f, -600f), new Vector2(360f, 96f), SortPalette.Panel, OpenLevelSelect);
            levelSelectRoot.gameObject.SetActive(true);
            gameplayRoot.gameObject.SetActive(false);
        }

        private void CreateBoosterHud()
        {
            const float buttonWidth = 300f;
            const float buttonHeight = 82f;
            for (int i = 0; i < availableBoosters.Length; i++)
            {
                SortBooster booster = availableBoosters[i];
                float x = (i - 1) * 320f;
                GameObject buttonObject = CreateProceduralButton(
                    booster + "BoosterButton",
                    gameplayRoot,
                    SortPalette.Panel,
                    new Vector2(x, 370f),
                    new Vector2(buttonWidth, buttonHeight));
                Button button = buttonObject.GetComponent<Button>();
                button.onClick.AddListener(() => UseBooster(booster));
                SortFlowAudioManager.BindButton(button);
                boosterButtons[i] = button;
                Sprite boosterSprite = KawaiiFoodSprites.ForBooster(booster);
                if (boosterSprite != null)
                {
                    GameObject iconObject = new GameObject("BoosterHudIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    RectTransform iconRect = iconObject.GetComponent<RectTransform>();
                    iconRect.SetParent(buttonObject.transform, false);
                    iconRect.sizeDelta = new Vector2(54f, 54f);
                    iconRect.anchoredPosition = new Vector2(-98f, 0f);
                    Image iconImage = iconObject.GetComponent<Image>();
                    iconImage.sprite = boosterSprite;
                    iconImage.preserveAspect = true;
                    iconImage.raycastTarget = false;
                }
                boosterLabels[i] = CreateText(
                    "BoosterLabel",
                    buttonObject.transform,
                    SortMergeConfig.BoosterName(booster).ToUpperInvariant() + "  x0",
                    new Vector2(30f, 0f),
                    new Vector2(buttonWidth - 104f, buttonHeight - 8f),
                    17f,
                    SortPalette.Ink,
                    FontStyles.Bold);
            }

            RefreshBoosterHud();
        }

        private void UseBooster(SortBooster booster)
        {
            switch (booster)
            {
                case SortBooster.SlowBelt:
                    UseSlowBeltBooster();
                    break;
                case SortBooster.ClearColour:
                    UseClearColourBooster();
                    break;
                case SortBooster.ShuffleBelt:
                    UseShuffleBeltBooster();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(booster), booster, null);
            }
        }

        private void RefreshBoosterHud()
        {
            for (int i = 0; i < availableBoosters.Length; i++)
            {
                if (boosterButtons[i] == null)
                {
                    continue;
                }

                int count = SortMergeProgress.BoosterCount(availableBoosters[i]);
                boosterLabels[i].text = SortMergeConfig.BoosterName(availableBoosters[i]).ToUpperInvariant() + "  x" + count;
                boosterButtons[i].interactable = count > 0 && State == SortRunState.Playing;
            }
        }

        private void UpdateSlowBeltTimer()
        {
            if (slowBeltRemaining <= 0f)
            {
                return;
            }

            slowBeltRemaining = Mathf.Max(0f, slowBeltRemaining - Time.deltaTime);
            int remainingSeconds = Mathf.CeilToInt(slowBeltRemaining);
            if (remainingSeconds == 0)
            {
                advanceInterval = baseAdvanceInterval;
                lastSlowBeltDisplaySeconds = -1;
                statusText.text = "Slow Belt ended.";
            }
            else if (remainingSeconds != lastSlowBeltDisplaySeconds)
            {
                lastSlowBeltDisplaySeconds = remainingSeconds;
                statusText.text = "SLOW BELT  " + remainingSeconds + "s";
            }
        }

        private void ConfigureBeltLayout()
        {
            float safeWidth = gameplayRoot.rect.width;
            if (safeWidth <= 0f)
            {
                throw new InvalidOperationException("SafeAreaRoot must have a positive width before laying out the conveyor.");
            }

            float maxTrackWidth = Mathf.Max(420f, safeWidth - 80f);
            slotSpacing = Mathf.Min(136f, maxTrackWidth / (beltCapacity + 0.25f));
            itemSize = Mathf.Min(112f, slotSpacing * 0.78f);
            firstSlotX = -slotSpacing * (beltCapacity - 1) * 0.5f;
        }

        private void CreateBeltVisuals()
        {
            float trackWidth = slotSpacing * (beltCapacity - 1) + itemSize + 90f;
            RectTransform frame = CreateImage("ConveyorFrame", gameplayRoot, SortPalette.Panel, false, false).rectTransform;
            frame.sizeDelta = new Vector2(trackWidth + 36f, 228f);
            frame.anchoredPosition = new Vector2(0f, BeltCenterY);

            RectTransform track = CreateImage("ConveyorTrack", gameplayRoot, SortPalette.Belt, false, false).rectTransform;
            track.sizeDelta = new Vector2(trackWidth, 192f);
            track.anchoredPosition = new Vector2(0f, BeltCenterY);

            float separatorY = BeltCenterY;
            for (int i = 0; i < beltCapacity - 1; i++)
            {
                float x = firstSlotX + slotSpacing * (i + 0.5f);
                RectTransform separator = CreateImage("BeltDivider" + i, gameplayRoot, SortPalette.BeltDetail, false, false).rectTransform;
                separator.sizeDelta = new Vector2(4f, 122f);
                separator.anchoredPosition = new Vector2(x, separatorY);

                CreateText("BeltArrow" + i, gameplayRoot, ">", new Vector2(x, separatorY + 68f), new Vector2(34f, 40f), 27f, SortPalette.Panel, FontStyles.Bold);
            }

            CreateText("BeltEntry", gameplayRoot, "IN", new Vector2(-trackWidth * 0.5f + 36f, BeltCenterY), new Vector2(56f, 42f), 22f, SortPalette.MutedInk, FontStyles.Bold);
            CreateText("BeltEnd", gameplayRoot, "OUT", new Vector2(trackWidth * 0.5f - 40f, BeltCenterY), new Vector2(68f, 42f), 22f, SortPalette.MutedInk, FontStyles.Bold);
        }

        private void CreateBins()
        {
            for (int i = binRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(binRoot.GetChild(i).gameObject);
            }

            CreateText("BinHeading", binRoot, "MATCHING CRATES", new Vector2(0f, BinRowY + 105f), new Vector2(800f, 44f), 26f, SortPalette.MutedInk, FontStyles.Bold);
            int count = activeBinColors.Length;
            binTargets = new RectTransform[count];
            float binWidth = Mathf.Min(236f, (gameplayRoot.rect.width - 120f - 28f * (count - 1)) / count);
            float gap = count > 1 ? Mathf.Min(46f, Mathf.Max(18f, (gameplayRoot.rect.width - count * binWidth) / (count + 1f))) : 0f;
            float rowWidth = binWidth * count + gap * (count - 1);

            for (int i = 0; i < count; i++)
            {
                SortColor color = activeBinColors[i];
                float x = -rowWidth * 0.5f + binWidth * 0.5f + i * (binWidth + gap);
                GameObject buttonObject = new GameObject(SortPalette.NameOf(color) + "Bin", typeof(RectTransform), typeof(CanvasRenderer), typeof(ProceduralShapeGraphic), typeof(Button));
                RectTransform rect = buttonObject.GetComponent<RectTransform>();
                rect.SetParent(binRoot, false);
                rect.sizeDelta = new Vector2(binWidth, 150f);
                rect.anchoredPosition = new Vector2(x, BinRowY);

                ProceduralShapeGraphic graphic = buttonObject.GetComponent<ProceduralShapeGraphic>();
                graphic.Shape = GraphicShape.Rectangle;
                Sprite binSprite = KawaiiFoodSprites.ForBin(color);
                if (binSprite != null)
                {
                    graphic.FillColor = new Color32(255, 255, 255, 0);
                    graphic.OutlineColor = new Color32(255, 255, 255, 0);
                    GameObject spriteGo = new GameObject("BinSprite", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    RectTransform spriteRect = spriteGo.GetComponent<RectTransform>();
                    spriteRect.SetParent(rect, false);
                    spriteRect.anchorMin = new Vector2(0f, 0.22f);
                    spriteRect.anchorMax = new Vector2(1f, 1f);
                    spriteRect.offsetMin = new Vector2(6f, 0f);
                    spriteRect.offsetMax = new Vector2(-6f, 0f);
                    Image spriteImg = spriteGo.GetComponent<Image>();
                    spriteImg.sprite = binSprite;
                    spriteImg.preserveAspect = true;
                    spriteImg.raycastTarget = false;
                }
                else
                {
                    graphic.FillColor = SortPalette.For(color);
                    graphic.OutlineColor = SortPalette.Ink;
                }
                graphic.InnerScale = 0.92f;

                Button button = buttonObject.GetComponent<Button>();
                button.targetGraphic = graphic;
                button.transition = Selectable.Transition.ColorTint;
                ColorBlock colorBlock = button.colors;
                colorBlock.normalColor = Color.white;
                colorBlock.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
                colorBlock.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
                colorBlock.fadeDuration = 0.1f;
                button.colors = colorBlock;
                button.onClick.AddListener(() => SelectBin(color));
                SortFlowAudioManager.BindButton(button);

                Vector2 labelOffset = binSprite != null ? new Vector2(0f, -58f) : Vector2.zero;
                TMP_Text label = CreateText("BinLabel", rect, SortPalette.NameOf(color), labelOffset, new Vector2(rect.sizeDelta.x, 42f), 26f, SortPalette.Ink, FontStyles.Bold);
                label.characterSpacing = 2f;
                binTargets[i] = rect;
            }
        }

        private void BuildLevelSelect()
        {
            TMP_Text title = CreateText("MenuTitle", levelSelectRoot, "SORT FLOW", Vector2.zero, new Vector2(900f, 92f), 64f, SortPalette.Ink, FontStyles.Bold);
            SetTopInset(title.rectTransform, 180f);
            TMP_Text subtitle = CreateText("MenuSubtitle", levelSelectRoot, "CHOOSE A LEVEL", Vector2.zero, new Vector2(840f, 52f), 32f, SortPalette.Accent, FontStyles.Bold);
            SetTopInset(subtitle.rectTransform, 268f);

            // Vertical ScrollRect occupying the space between the header and fixed footer.
            RectTransform scrollRectTransform = CreateRect("LevelScrollView", levelSelectRoot);
            scrollRectTransform.anchorMin = new Vector2(0f, 0f);
            scrollRectTransform.anchorMax = new Vector2(1f, 1f);
            scrollRectTransform.offsetMin = new Vector2(40f, 210f);
            scrollRectTransform.offsetMax = new Vector2(-40f, -340f);

            Image scrollBackground = scrollRectTransform.gameObject.AddComponent<Image>();
            scrollBackground.color = new Color(0f, 0f, 0f, 0f);
            scrollBackground.raycastTarget = true;

            RectTransform viewport = CreateRect("Viewport", scrollRectTransform);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();
            Image viewportImage = viewport.gameObject.AddComponent<Image>();
            viewportImage.color = new Color(0f, 0f, 0f, 0f);
            viewportImage.raycastTarget = true;

            const int columns = 2;
            const float tileWidth = 430f;
            const float tileHeight = 136f;
            const float columnGap = 34f;
            const float rowGap = 24f;
            const float paddingTop = 20f;
            const float paddingBottom = 24f;
            int rows = Mathf.CeilToInt(levelCatalog.Levels.Length / (float)columns);
            float contentHeight = paddingTop + rows * tileHeight + Mathf.Max(0, rows - 1) * rowGap + paddingBottom;

            levelGridContent = CreateRect("Content", viewport);
            levelGridContent.anchorMin = new Vector2(0f, 1f);
            levelGridContent.anchorMax = new Vector2(1f, 1f);
            levelGridContent.pivot = new Vector2(0.5f, 1f);
            levelGridContent.anchoredPosition = Vector2.zero;
            levelGridContent.sizeDelta = new Vector2(0f, contentHeight);

            ScrollRect scrollRect = scrollRectTransform.gameObject.AddComponent<ScrollRect>();
            scrollRect.content = levelGridContent;
            scrollRect.viewport = viewport;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.inertia = true;
            scrollRect.decelerationRate = 0.135f;
            scrollRect.scrollSensitivity = 40f;

            float firstX = -(columns * tileWidth + (columns - 1) * columnGap) * 0.5f + tileWidth * 0.5f;
            for (int i = 0; i < levelCatalog.Levels.Length; i++)
            {
                int levelNumber = i + 1;
                int row = i / columns;
                int column = i % columns;
                float yFromTop = -(paddingTop + tileHeight * 0.5f + row * (tileHeight + rowGap));
                Vector2 position = new Vector2(firstX + column * (tileWidth + columnGap), yFromTop);
                CreateLevelButton(levelGridContent, levelNumber, position, new Vector2(tileWidth, tileHeight));
                RectTransform buttonRect = levelGridContent.Find("Level" + levelNumber.ToString("00") + "Button") as RectTransform;
                if (buttonRect != null)
                {
                    buttonRect.anchorMin = new Vector2(0.5f, 1f);
                    buttonRect.anchorMax = new Vector2(0.5f, 1f);
                    buttonRect.anchoredPosition = position;
                }
            }

            // Fixed footer buttons and tagline (never overlap the scrolling level grid).
            GameObject mergeButton = CreateButton(levelSelectRoot, "MergeBoardButton", "MERGE BOARD", Vector2.zero, new Vector2(320f, 88f), SortPalette.Accent, OpenMergeBoard);
            RectTransform mergeRect = mergeButton.GetComponent<RectTransform>();
            mergeRect.anchorMin = new Vector2(0.5f, 0f);
            mergeRect.anchorMax = new Vector2(0.5f, 0f);
            mergeRect.anchoredPosition = new Vector2(-175f, 128f);

            GameObject shopButton = CreateButton(levelSelectRoot, "BoosterShopButton", "BOOSTER SHOP", Vector2.zero, new Vector2(320f, 88f), SortPalette.Panel, OpenBoosterShop);
            RectTransform shopRect = shopButton.GetComponent<RectTransform>();
            shopRect.anchorMin = new Vector2(0.5f, 0f);
            shopRect.anchorMax = new Vector2(0.5f, 0f);
            shopRect.anchoredPosition = new Vector2(175f, 128f);

            TMP_Text footer = CreateText("MenuFooter", levelSelectRoot, "SORT THE FOODS. KEEP THE BELT MOVING.", Vector2.zero, new Vector2(940f, 44f), 24f, SortPalette.MutedInk, FontStyles.Bold);
            footer.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            footer.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            footer.rectTransform.anchoredPosition = new Vector2(0f, 46f);
        }

        private void CreateLevelButton(Transform parent, int levelNumber, Vector2 position, Vector2 size)
        {
            Color panelColor = SortPalette.Panel;
            GameObject buttonObject = CreateProceduralButton("Level" + levelNumber.ToString("00") + "Button", parent, panelColor, position, size);
            Button button = buttonObject.GetComponent<Button>();
            bool unlocked = SortLevelProgress.IsUnlocked(levelNumber);
            button.interactable = unlocked;
            button.onClick.AddListener(() => StartLevel(levelNumber));
            SortFlowAudioManager.BindButton(button);

            int stars = SortLevelProgress.StarsFor(levelNumber);
            int bestScore = SortLevelProgress.BestScoreFor(levelNumber);
            string itemCount = "ITEMS " + levelCatalog.Levels[levelNumber - 1].TotalItemCount.ToString("00");
            string record = unlocked ? "STARS " + stars + "/3  BEST " + bestScore : "LOCKED";
            TMP_Text label = CreateText(
                "LevelLabel",
                buttonObject.transform,
                "LEVEL " + levelNumber.ToString("00") + "\n" + itemCount + "\n" + record,
                Vector2.zero,
                size - new Vector2(24f, 12f),
                22f,
                unlocked ? SortPalette.Ink : SortPalette.MutedInk,
                FontStyles.Bold);
            label.lineSpacing = 2f;
            label.characterSpacing = 0.5f;
        }

        private void UpdateLevelSelect()
        {
            if (levelSelectRoot == null)
            {
                return;
            }

            for (int i = 0; i < levelCatalog.Levels.Length; i++)
            {
                int levelNumber = i + 1;
                Transform searchRoot = levelGridContent != null ? levelGridContent : levelSelectRoot;
                Transform levelButton = searchRoot.Find("Level" + levelNumber.ToString("00") + "Button");
                if (levelButton == null)
                {
                    continue;
                }

                Button button = levelButton.GetComponent<Button>();
                bool unlocked = SortLevelProgress.IsUnlocked(levelNumber);
                button.interactable = unlocked;
                TMP_Text label = levelButton.GetComponentInChildren<TMP_Text>();
                int stars = SortLevelProgress.StarsFor(levelNumber);
                int bestScore = SortLevelProgress.BestScoreFor(levelNumber);
                string itemCount = "ITEMS " + levelCatalog.Levels[levelNumber - 1].TotalItemCount.ToString("00");
                string record = unlocked ? "STARS " + stars + "/3  BEST " + bestScore : "LOCKED";
                label.text = "LEVEL " + levelNumber.ToString("00") + "\n" + itemCount + "\n" + record;
                label.color = unlocked ? SortPalette.Ink : SortPalette.MutedInk;
            }
        }

        private void CreateLostOverlay()
        {
            RectTransform overlayRoot = CreateRect("LostOverlay", gameplayRoot);
            Stretch(overlayRoot);
            lostOverlay = overlayRoot.gameObject;
            CreateImage("LostBackdrop", overlayRoot, new Color32(SortPalette.Ink.r, SortPalette.Ink.g, SortPalette.Ink.b, 255), true, true);

            CreateModalPanel("LostPanel", overlayRoot, new Vector2(900f, 1040f));
            CreateText("LostTitle", overlayRoot, "BELT JAMMED", new Vector2(0f, 280f), new Vector2(900f, 90f), 56f, SortPalette.Coral, FontStyles.Bold);
            lostScoreText = CreateText("LostScore", overlayRoot, "SORTED  00 / 00", new Vector2(0f, 120f), new Vector2(800f, 72f), 38f, SortPalette.Ink, FontStyles.Bold);
            CreateText("LostHint", overlayRoot, "The belt filled up. Clear items before it jams.", new Vector2(0f, 20f), new Vector2(880f, 64f), 26f, SortPalette.MutedInk, FontStyles.Normal);
            CreateButton(overlayRoot, "RestartButton", "TRY AGAIN", new Vector2(0f, -110f), new Vector2(360f, 100f), SortPalette.Accent, RestartRun);
            CreateButton(overlayRoot, "LostLevelSelectButton", "LEVEL SELECT", new Vector2(0f, -250f), new Vector2(360f, 92f), SortPalette.Panel, OpenLevelSelect);

            lostOverlay.SetActive(false);
        }

        private void CreateWonOverlay()
        {
            RectTransform overlayRoot = CreateRect("WonOverlay", gameplayRoot);
            Stretch(overlayRoot);
            wonOverlay = overlayRoot.gameObject;
            CreateImage("WonBackdrop", overlayRoot, new Color32(SortPalette.Ink.r, SortPalette.Ink.g, SortPalette.Ink.b, 255), true, true);

            CreateModalPanel("WonPanel", overlayRoot, new Vector2(920f, 1120f));
            CreateText("WonTitle", overlayRoot, "LEVEL COMPLETE", new Vector2(0f, 430f), new Vector2(900f, 90f), 54f, SortPalette.Accent, FontStyles.Bold);
            wonStarsText = CreateText("WonStars", overlayRoot, "1 STAR", new Vector2(0f, 280f), new Vector2(800f, 84f), 48f, SortPalette.Yellow, FontStyles.Bold);
            wonDetailsText = CreateText("WonDetails", overlayRoot, "SCORE  0\nMISTAKES  0     TIME  0s", new Vector2(0f, 100f), new Vector2(880f, 220f), 25f, SortPalette.Ink, FontStyles.Bold);
            nextLevelButton = CreateButton(overlayRoot, "NextLevelButton", "NEXT LEVEL", new Vector2(0f, -70f), new Vector2(360f, 100f), SortPalette.Accent, StartNextLevel);
            CreateButton(overlayRoot, "WonReplayButton", "PLAY AGAIN", new Vector2(0f, -200f), new Vector2(360f, 92f), SortPalette.Panel, RestartRun);
            CreateButton(overlayRoot, "WonLevelSelectButton", "LEVEL SELECT", new Vector2(0f, -330f), new Vector2(360f, 92f), SortPalette.Panel, OpenLevelSelect);

            wonOverlay.SetActive(false);
        }

        private void CreateItemPool()
        {
            beltSlots = new ConveyorItemView[beltCapacity];
            itemPool = new Queue<ConveyorItemView>(beltCapacity);

            for (int i = 0; i < beltCapacity; i++)
            {
                GameObject itemObject = new GameObject("PooledItem" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(ProceduralShapeGraphic), typeof(Button), typeof(CanvasGroup));
                itemObject.transform.SetParent(gameplayRoot, false);
                ConveyorItemView item = itemObject.AddComponent<ConveyorItemView>();
                item.Configure(this);
                item.gameObject.SetActive(false);
                itemPool.Enqueue(item);
            }
        }

        private void SpawnRandomItem()
        {
            SortShape[] shapes = currentLevel.ItemShapes;
            SortColor[] colors = currentLevel.ItemColors;
            SortShape shape = shapes[UnityEngine.Random.Range(0, shapes.Length)];
            SortColor itemColor = colors[UnityEngine.Random.Range(0, colors.Length)];
            TrySpawnItem(shape, itemColor);
        }

        private void AdvanceItems()
        {
            for (int i = beltSlots.Length - 2; i >= 0; i--)
            {
                ConveyorItemView item = beltSlots[i];
                if (item == null || item.IsResolving || beltSlots[i + 1] != null)
                {
                    continue;
                }

                beltSlots[i] = null;
                beltSlots[i + 1] = item;
                item.SetSlotIndex(i + 1);
                StartCoroutine(MoveTo(item, GetSlotPosition(i + 1), travelDuration));
            }

            if (activeItemCount >= beltSlots.Length)
            {
                SetState(SortRunState.Lost);
            }
        }

        private IEnumerator SortItem(ConveyorItemView item, SortColor binColor)
        {
            RectTransform binTarget = GetBinTarget(binColor);
            Vector2 slotPosition = GetSlotPosition(item.SlotIndex);
            bool correctBin = item.ItemColor == binColor;

            yield return MoveTo(item, binTarget.anchoredPosition, travelDuration);
            if (correctBin)
            {
                SortFlowAudioManager.Play(SortFlowSfx.Correct);
                SortFlowAudioManager.Play(SortFlowSfx.Coin);
                yield return FadeAndShrink(item, 0.12f);
                int slot = item.SlotIndex;
                if (beltSlots[slot] == item)
                {
                    beltSlots[slot] = null;
                }

                activeItemCount--;
                SortedItems++;
                ReturnItem(item);
                UpdateScoreText();
                ScoreChanged?.Invoke(SortedItems);
                if (SortedItems >= currentLevel.TotalItemCount)
                {
                    CompleteLevel();
                }
                else
                {
                    statusText.text = "Sorted! Keep the belt clear.";
                }

                yield break;
            }

            WrongSorts++;
            SortFlowAudioManager.Play(SortFlowSfx.Wrong);
            yield return ShakeAt(item, binTarget.anchoredPosition, wrongBinShakeDuration);
            yield return MoveTo(item, slotPosition, travelDuration);
            item.SetResolving(false);
            item.CanvasGroup.alpha = 1f;
            item.RectTransform.localScale = Vector3.one;
            statusText.text = "Wrong bin - item returned to the belt.";
        }

        private IEnumerator SpawnPop(ConveyorItemView item)
        {
            const float duration = 0.16f;
            int animationVersion = item.BeginAnimation();
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (!item.gameObject.activeInHierarchy || item.IsResolving || !item.IsAnimationCurrent(animationVersion))
                {
                    yield break;
                }

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                item.RectTransform.localScale = Vector3.one * Mathf.Lerp(0.75f, 1f, eased);
                yield return null;
            }

            if (item.gameObject.activeInHierarchy && !item.IsResolving && item.IsAnimationCurrent(animationVersion))
            {
                item.RectTransform.localScale = Vector3.one;
            }
        }

        private IEnumerator MoveTo(ConveyorItemView item, Vector2 target, float duration)
        {
            int animationVersion = item.BeginAnimation();
            Vector2 start = item.RectTransform.anchoredPosition;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (!item.gameObject.activeInHierarchy || !item.IsAnimationCurrent(animationVersion))
                {
                    yield break;
                }

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                item.RectTransform.anchoredPosition = Vector2.LerpUnclamped(start, target, eased);
                yield return null;
            }

            if (item.gameObject.activeInHierarchy && item.IsAnimationCurrent(animationVersion))
            {
                item.RectTransform.anchoredPosition = target;
            }
        }

        private IEnumerator ShakeAt(ConveyorItemView item, Vector2 center, float duration)
        {
            int animationVersion = item.BeginAnimation();
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (!item.gameObject.activeInHierarchy || !item.IsAnimationCurrent(animationVersion))
                {
                    yield break;
                }

                elapsed += Time.deltaTime;
                float strength = 1f - Mathf.Clamp01(elapsed / duration);
                float offset = Mathf.Sin(elapsed * 75f) * 16f * strength;
                item.RectTransform.anchoredPosition = center + new Vector2(offset, 0f);
                yield return null;
            }

            if (item.gameObject.activeInHierarchy && item.IsAnimationCurrent(animationVersion))
            {
                item.RectTransform.anchoredPosition = center;
            }
        }

        private IEnumerator FadeAndShrink(ConveyorItemView item, float duration)
        {
            int animationVersion = item.BeginAnimation();
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (!item.gameObject.activeInHierarchy || !item.IsAnimationCurrent(animationVersion))
                {
                    yield break;
                }

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                item.CanvasGroup.alpha = 1f - t;
                item.RectTransform.localScale = Vector3.one * (1f - 0.8f * t);
                yield return null;
            }

            if (item.gameObject.activeInHierarchy && item.IsAnimationCurrent(animationVersion))
            {
                item.CanvasGroup.alpha = 0f;
                item.RectTransform.localScale = Vector3.one * 0.2f;
            }
        }

        private Vector2 GetSlotPosition(int slotIndex)
        {
            return new Vector2(firstSlotX + slotSpacing * slotIndex, BeltCenterY);
        }

        private RectTransform GetBinTarget(SortColor color)
        {
            if (binTargets != null)
            {
                for (int i = 0; i < activeBinColors.Length; i++)
                {
                    if (activeBinColors[i] == color && binTargets[i] != null)
                    {
                        return binTargets[i];
                    }
                }
            }

            throw new InvalidOperationException("The requested color bin has not been created.");
        }

        private ConveyorItemView RentItem()
        {
            if (itemPool.Count == 0)
            {
                throw new InvalidOperationException("The conveyor item pool is empty while a belt slot is available.");
            }

            return itemPool.Dequeue();
        }

        private void ReturnItem(ConveyorItemView item)
        {
            item.PrepareForPool();
            item.gameObject.SetActive(false);
            itemPool.Enqueue(item);
        }

        private void SetState(SortRunState newState)
        {
            if (State == newState)
            {
                return;
            }

            State = newState;
            if (gameplayLevelSelectButton != null)
            {
                gameplayLevelSelectButton.SetActive(State != SortRunState.Lost && State != SortRunState.Won);
            }

            RefreshBoosterHud();
            StateChanged?.Invoke(State);
            if (State == SortRunState.Lost)
            {
                SortFlowAudioManager.Play(SortFlowSfx.Jam);
                lostScoreText.text = "SORTED  " + SortedItems.ToString("00") + " / " + currentLevel.TotalItemCount.ToString("00");
                lostOverlay.SetActive(true);
            }
            else if (State == SortRunState.Won)
            {
                SortFlowAudioManager.Play(SortFlowSfx.Win);
                SortFlowAudioManager.Play(SortFlowSfx.Star);
                wonOverlay.SetActive(true);
            }

            KeepMuteToggleVisible();
        }

        private void UpdateScoreText()
        {
            scoreText.text = "SORTED  " + SortedItems.ToString("00") + " / " + currentLevel.TotalItemCount.ToString("00");
        }

        private void UpdateRunDetails()
        {
            if (runDetailsText != null && currentLevel != null)
            {
                runDetailsText.text = "MISTAKES  " + WrongSorts + "     TIME  " + Mathf.FloorToInt(elapsedSeconds) + "s";
            }
        }

        private void CompleteLevel()
        {
            float completedIn = elapsedSeconds;
            int mistakesForTwoStars = Mathf.Max(1, currentLevel.TotalItemCount / 5);
            int stars = WrongSorts == 0 && completedIn <= currentLevel.TargetTimeSeconds
                ? 3
                : WrongSorts <= mistakesForTwoStars && completedIn <= currentLevel.TargetTimeSeconds * 1.5f
                    ? 2
                    : 1;
            int levelScore = Mathf.Max(
                0,
                currentLevel.TotalItemCount * 100 - WrongSorts * 25 +
                Mathf.Max(0, Mathf.RoundToInt((currentLevel.TargetTimeSeconds * 1.5f - completedIn) * 5f)));
            currentScore = levelScore + runBonusScore;

            SortLevelProgress.RecordCompletion(currentLevelNumber, stars, currentScore);
            SortMergeReward reward = SortMergeProgress.ClaimLevelRewards(currentLevelNumber, stars);
            wonStarsText.text = stars + (stars == 1 ? " STAR" : " STARS");
            string rewardSummary = reward.HasRewards
                ? "+" + reward.Coins + " COINS  +" + reward.Tokens + " TOKENS  +" + reward.StarterItems + " STARTER ITEMS"
                : "REWARDS ALREADY CLAIMED";
            string bonusSummary = runBonusScore > 0 ? "\nBOOSTER BONUS  +" + runBonusScore : string.Empty;
            wonDetailsText.text = "SCORE  " + currentScore + bonusSummary + "\nMISTAKES  " + WrongSorts + "     TIME  " + Mathf.FloorToInt(completedIn) + "s\n" + rewardSummary;
            nextLevelButton.SetActive(currentLevelNumber < levelCatalog.Levels.Length);
            UpdateLevelSelect();
            SetState(SortRunState.Won);
        }

        private static bool Contains(SortShape[] values, SortShape value)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] == value)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Contains(SortColor[] values, SortColor value)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] == value)
                {
                    return true;
                }
            }

            return false;
        }

        private GameObject CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 position,
            Vector2 size,
            Color fill,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = CreateProceduralButton(name, parent, fill, position, size);
            Button button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(onClick);
            SortFlowAudioManager.BindButton(button);
            CreateText("ButtonLabel", buttonObject.transform, label, Vector2.zero, size, 30f, SortPalette.Ink, FontStyles.Bold);
            return buttonObject;
        }

        private void CreateMuteToggleButton()
        {
            GameObject buttonObject = CreateProceduralButton(
                "MuteToggleButton",
                safeAreaRoot,
                SortPalette.Panel,
                Vector2.zero,
                new Vector2(184f, 72f));
            RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = Vector2.one;
            buttonRect.anchorMax = Vector2.one;
            buttonRect.anchoredPosition = new Vector2(-108f, -72f);

            muteToggleButton = buttonObject.GetComponent<Button>();
            SortFlowAudioManager.BindButton(muteToggleButton);
            muteToggleButton.onClick.AddListener(ToggleMute);
            muteToggleText = CreateText(
                "MuteToggleLabel",
                buttonObject.transform,
                "SOUND ON",
                Vector2.zero,
                buttonRect.sizeDelta,
                22f,
                SortPalette.Ink,
                FontStyles.Bold);
            UpdateMuteToggleLabel();
            KeepMuteToggleVisible();
        }

        private void ToggleMute()
        {
            SortFlowAudioManager audioManager = SortFlowAudioManager.EnsureCreated();
            audioManager.ToggleMute();
            UpdateMuteToggleLabel();
        }

        private void UpdateMuteToggleLabel()
        {
            if (muteToggleText != null)
            {
                muteToggleText.text = SortFlowAudioManager.Instance != null &&
                                      SortFlowAudioManager.Instance.IsMuted
                    ? "SOUND OFF"
                    : "SOUND ON";
            }
        }

        private void KeepMuteToggleVisible()
        {
            if (muteToggleButton != null)
            {
                muteToggleButton.transform.SetAsLastSibling();
            }
        }

        private static GameObject CreateProceduralButton(
            string name,
            Transform parent,
            Color fill,
            Vector2 position,
            Vector2 size)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(ProceduralShapeGraphic), typeof(Button));
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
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
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.disabledColor = new Color(0.72f, 0.72f, 0.72f, 1f);
            colors.fadeDuration = 0.1f;
            button.colors = colors;
            return buttonObject;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
            rectTransform.SetParent(parent, false);
            return rectTransform;
        }

        private static Image CreateImage(string name, Transform parent, Color color, bool stretch, bool raycastTarget)
        {
            RectTransform rectTransform = CreateRect(name, parent);
            if (stretch)
            {
                Stretch(rectTransform);
            }

            Image image = rectTransform.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = raycastTarget;
            return image;
        }

        private static Image CreateModalPanel(string name, Transform parent, Vector2 size)
        {
            Image panel = CreateImage(name, parent, SortPalette.Panel, false, false);
            panel.rectTransform.sizeDelta = size;
            Outline outline = panel.gameObject.AddComponent<Outline>();
            outline.effectColor = SortPalette.Ink;
            outline.effectDistance = new Vector2(5f, -5f);
            return panel;
        }

        private static TMP_Text CreateText(
            string name,
            Transform parent,
            string value,
            Vector2 position,
            Vector2 size,
            float fontSize,
            Color color,
            FontStyles style)
        {
            RectTransform rectTransform = CreateRect(name, parent);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = position;
            rectTransform.sizeDelta = size;

            TextMeshProUGUI text = rectTransform.gameObject.AddComponent<TextMeshProUGUI>();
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

        private static void Stretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }

        private static void SetTopInset(RectTransform rectTransform, float inset)
        {
            rectTransform.anchorMin = new Vector2(0.5f, 1f);
            rectTransform.anchorMax = new Vector2(0.5f, 1f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = new Vector2(0f, -inset);
        }
    }
}
