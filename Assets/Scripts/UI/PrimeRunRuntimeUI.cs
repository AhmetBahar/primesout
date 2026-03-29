using System;
using System.Collections.Generic;
using PrimeOut.Core;
using PrimeOut.Visuals;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PrimeOut.UI
{
    public sealed class PrimeRunRuntimeUI : MonoBehaviour
    {
        [SerializeField] private PrimeRunState runState;
        [SerializeField] private bool hideDebugUi = true;

        private readonly List<Button> _targetButtons = new();
        private readonly List<Button> _inventoryButtons = new();
        private readonly Color _backgroundColor = new(0.89f, 0.82f, 0.71f, 1f);
        private readonly Color _backgroundAccent = new(0.82f, 0.73f, 0.61f, 0.65f);
        private readonly Color _panelColor = new(0.96f, 0.91f, 0.82f, 0.98f);
        private readonly Color _panelOutline = new(0.57f, 0.43f, 0.28f, 0.72f);
        private readonly Color _compositeCardColor = new(0.74f, 0.54f, 0.4f, 1f);
        private readonly Color _primeCardColor = new(0.92f, 0.45f, 0.37f, 1f);
        private readonly Color _selectedCompositeCardColor = new(0.85f, 0.63f, 0.46f, 1f);
        private readonly Color _selectedPrimeCardColor = new(0.99f, 0.59f, 0.49f, 1f);
        private readonly Color _inventoryColor = new(0.53f, 0.71f, 0.58f, 1f);
        private readonly Color _inventoryDisabledColor = new(0.61f, 0.58f, 0.51f, 0.85f);
        private readonly Color _restartColor = new(0.66f, 0.5f, 0.38f, 1f);
        private readonly Color _vaultIdleColor = new(0.78f, 0.68f, 0.52f, 0.94f);
        private readonly Color _vaultActiveColor = new(0.95f, 0.52f, 0.41f, 1f);
        private const int VisibleCarouselSlots = 5;

        private Canvas _canvas;
        private RectTransform _targetListRoot;
        private RectTransform _carouselViewport;
        private RectTransform _inventoryRoot;
        private RectTransform _vaultZone;
        private Text _timeLabel;
        private Text _scoreLabel;
        private Text _hintLabel;
        private Text _vaultLabel;
        private Button _restartButton;
        private Font _font;
        private int _selectedTargetIndex = -1;
        private ThemeVisualDefinition _themeDefinition;

        private void Awake()
        {
            if (runState == null)
            {
                runState = GetComponent<PrimeRunState>();
            }

            if (hideDebugUi)
            {
                PrimeRunImmediateDebugUI debugUi = GetComponent<PrimeRunImmediateDebugUI>();
                if (debugUi != null)
                {
                    debugUi.enabled = false;
                }
            }

            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _themeDefinition = new ThemeVisualDefinition();
            EnsureEventSystem();
            BuildUi();
        }

        private void OnEnable()
        {
            if (runState != null)
            {
                runState.StateChanged += Refresh;
            }
        }

        private void Start()
        {
            Refresh();
        }

        private void OnDisable()
        {
            if (runState != null)
            {
                runState.StateChanged -= Refresh;
            }
        }

        private void Refresh()
        {
            if (runState == null || _canvas == null)
            {
                return;
            }

            if (_selectedTargetIndex >= runState.Targets.Count)
            {
                _selectedTargetIndex = -1;
            }

            _timeLabel.text = $"TIME  {runState.TimeRemaining:0.0}";
            _scoreLabel.text = $"SCORE  {runState.Score}";
            _hintLabel.text = GetHintText();
            _vaultLabel.text = CanBankSelectedPrime() ? "TAP PRIME\nTO COLLECT" : "PRIME VAULT";

            RebuildTargets();
            RebuildInventory();

            _restartButton.GetComponent<Image>().color = _restartColor;
            _vaultZone.GetComponent<Image>().color = CanBankSelectedPrime() ? _vaultActiveColor : _vaultIdleColor;
        }

        private string GetHintText()
        {
            if (runState.IsGameOver)
            {
                return "Run over. Restart and refill the candy belt.";
            }

            if (!HasValidSelection())
            {
                return $"Tap a card in the carousel to focus it. Active loadout: {runState.ActiveLoadoutSize}";
            }

            PrimeTarget target = runState.Targets[_selectedTargetIndex];
            if (target.IsPrime)
            {
                return "Prime ready. Tap once to collect. Duplicates score and vanish.";
            }

            return "Focused card ready. Use one candy prime below to divide it.";
        }

        private void RebuildTargets()
        {
            EnsureButtonCount(_targetButtons, VisibleCarouselSlots, _targetListRoot, new Vector2(230f, 320f));

            int visibleCount = Mathf.Min(VisibleCarouselSlots, runState.Targets.Count);
            int startIndex = GetVisibleWindowStart(visibleCount);

            for (int index = 0; index < _targetButtons.Count; index++)
            {
                bool isVisible = index < visibleCount;
                _targetButtons[index].gameObject.SetActive(isVisible);
                if (!isVisible)
                {
                    continue;
                }

                int targetIndex = startIndex + index;
                PrimeTarget target = runState.Targets[targetIndex];
                bool isSelected = targetIndex == _selectedTargetIndex;
                Button button = _targetButtons[index];
                Image cardImage = button.GetComponent<Image>();
                Text label = button.GetComponentInChildren<Text>();
                ClusterCardView clusterView = button.GetComponentInChildren<ClusterCardView>(true);

                label.text = target.IsPrime ? $"{target.CurrentValue}\nPRIME" : target.CurrentValue.ToString();
                label.fontSize = target.IsPrime ? 46 : 58;
                label.fontStyle = isSelected ? FontStyle.Bold : FontStyle.Normal;
                float primeAlpha = target.IsPrime
                    ? target.GetPrimeVisibility(runState.PrimeLifetime, runState.PrimeFadeStartNormalized)
                    : 1f;
                label.color = new Color(0.18f, 0.12f, 0.08f, primeAlpha);

                Color cardColor = target.IsPrime
                    ? (isSelected ? _selectedPrimeCardColor : _primeCardColor)
                    : (isSelected ? _selectedCompositeCardColor : _compositeCardColor);
                cardColor.a *= primeAlpha;
                cardImage.color = cardColor;
                button.transform.localScale = isSelected ? new Vector3(1.05f, 1.05f, 1f) : new Vector3(0.92f, 0.92f, 1f);

                if (clusterView != null)
                {
                    clusterView.Render(BuildRecipe(target));
                }

                PrimeCardDragHandle dragHandle = button.GetComponent<PrimeCardDragHandle>();
                if (dragHandle == null)
                {
                    dragHandle = button.gameObject.AddComponent<PrimeCardDragHandle>();
                }

                int capturedIndex = targetIndex;
                dragHandle.Configure(() => HandleTargetPressed(capturedIndex));
            }

            LayoutTargetsManually();
        }

        private void RebuildInventory()
        {
            EnsureButtonCount(_inventoryButtons, runState.Inventory.Count, _inventoryRoot, new Vector2(116f, 116f));

            bool canUsePrime = CanDivideSelectedTarget();

            for (int index = 0; index < _inventoryButtons.Count; index++)
            {
                bool isVisible = index < runState.Inventory.Count;
                _inventoryButtons[index].gameObject.SetActive(isVisible);
                if (!isVisible)
                {
                    continue;
                }

                int prime = runState.Inventory[index];
                Button button = _inventoryButtons[index];
                Text label = button.GetComponentInChildren<Text>();
                label.text = prime.ToString();
                label.fontSize = 42;
                label.color = canUsePrime ? new Color(0.14f, 0.13f, 0.1f, 1f) : new Color(0.14f, 0.13f, 0.1f, 0.45f);

                button.GetComponent<Image>().color = canUsePrime ? _inventoryColor : _inventoryDisabledColor;
                button.interactable = canUsePrime;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    if (!CanDivideSelectedTarget())
                    {
                        return;
                    }

                    int targetIndexBeforeDivide = _selectedTargetIndex;
                    if (runState.TryDivideTarget(_selectedTargetIndex, prime))
                    {
                        _selectedTargetIndex = runState.ClampTargetIndex(targetIndexBeforeDivide);
                        Refresh();
                    }
                });
            }
        }

        private void BuildUi()
        {
            GameObject canvasObject = new("PrimeOutCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);

            _canvas = canvasObject.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 1f;

            Image background = CreatePanel(canvasObject.transform, "Background", _backgroundColor);
            Stretch(background.rectTransform, 0f);
            AddTextureStripes(background.rectTransform);

            RectTransform safeRoot = CreateRect("SafeRoot", canvasObject.transform);
            Stretch(safeRoot, 28f);

            RectTransform header = CreatePanel(safeRoot, "Header", _panelColor).rectTransform;
            Anchor(header, new Vector2(0f, 0.87f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero);
            AddOutline(header.gameObject, _panelOutline, new Vector2(3f, -3f));
            AddVerticalLayout(header, 16, 18, 18, 18, TextAnchor.MiddleCenter);

            _timeLabel = CreateText(header, "TIME 60.0", 44, FontStyle.Bold);
            _scoreLabel = CreateText(header, "SCORE 0", 28, FontStyle.Bold);
            _hintLabel = CreateText(header, "Tap a card", 24, FontStyle.Normal);

            RectTransform playArea = CreateRect("PlayArea", safeRoot);
            Anchor(playArea, new Vector2(0f, 0.18f), new Vector2(1f, 0.84f), new Vector2(0.5f, 0.5f), Vector2.zero);

            RectTransform vaultPanel = CreatePanel(playArea, "VaultPanel", _vaultIdleColor).rectTransform;
            Anchor(vaultPanel, new Vector2(0f, 0.12f), new Vector2(0.2f, 0.88f), new Vector2(0f, 0.5f), Vector2.zero);
            AddOutline(vaultPanel.gameObject, _panelOutline, new Vector2(3f, -3f));
            AddShadow(vaultPanel.gameObject, new Color(0f, 0f, 0f, 0.12f), new Vector2(0f, -10f));
            _vaultZone = vaultPanel;
            _vaultLabel = CreateText(vaultPanel, "PRIME VAULT", 30, FontStyle.Bold);
            Stretch(_vaultLabel.rectTransform, 22f);

            RectTransform carouselPanel = CreatePanel(playArea, "CarouselPanel", _panelColor).rectTransform;
            Anchor(carouselPanel, new Vector2(0.23f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), Vector2.zero);
            AddOutline(carouselPanel.gameObject, _panelOutline, new Vector2(3f, -3f));
            AddShadow(carouselPanel.gameObject, new Color(0f, 0f, 0f, 0.12f), new Vector2(0f, -10f));

            RectTransform carouselLabelRoot = CreateRect("CarouselLabelRoot", carouselPanel);
            Anchor(carouselLabelRoot, new Vector2(0f, 0.88f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero);
            Text carouselLabel = CreateText(carouselLabelRoot, "CANDY BELT", 28, FontStyle.Bold);
            Stretch(carouselLabel.rectTransform, 8f);

            RectTransform viewport = CreateRect("Viewport", carouselPanel);
            Anchor(viewport, new Vector2(0f, 0f), new Vector2(1f, 0.86f), new Vector2(0.5f, 0f), Vector2.zero);
            viewport.offsetMin = new Vector2(16f, 16f);
            viewport.offsetMax = new Vector2(-16f, -8f);
            _carouselViewport = viewport;

            Image viewportFrame = viewport.gameObject.AddComponent<Image>();
            viewportFrame.color = new Color(0.91f, 0.84f, 0.74f, 0.75f);
            AddOutline(viewport.gameObject, new Color(0.62f, 0.5f, 0.35f, 0.45f), new Vector2(2f, -2f));

            RectTransform slotsRoot = CreateRect("SlotsRoot", viewport);
            Stretch(slotsRoot, 0f);
            _targetListRoot = slotsRoot;

            RectTransform actionPanel = CreatePanel(safeRoot, "ActionPanel", _panelColor).rectTransform;
            Anchor(actionPanel, new Vector2(0f, 0.095f), new Vector2(1f, 0.165f), new Vector2(0.5f, 0.5f), Vector2.zero);
            AddOutline(actionPanel.gameObject, _panelOutline, new Vector2(3f, -3f));

            HorizontalLayoutGroup actionLayout = actionPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            actionLayout.spacing = 18f;
            actionLayout.padding = new RectOffset(18, 18, 14, 14);
            actionLayout.childControlHeight = true;
            actionLayout.childControlWidth = true;
            actionLayout.childForceExpandHeight = true;
            actionLayout.childForceExpandWidth = true;

            Text actionHint = CreateText(actionPanel, "Tap composite cards to focus. Tap prime cards again to collect.", 22, FontStyle.Normal);
            actionHint.alignment = TextAnchor.MiddleLeft;
            LayoutElement hintLayout = actionHint.gameObject.AddComponent<LayoutElement>();
            hintLayout.flexibleWidth = 1f;

            _restartButton = CreateButton(actionPanel, "Restart", new Vector2(220f, 0f), _restartColor);
            _restartButton.onClick.AddListener(() =>
            {
                _selectedTargetIndex = -1;
                runState.ResetRun();
            });

            RectTransform inventoryPanel = CreatePanel(safeRoot, "InventoryPanel", _panelColor).rectTransform;
            Anchor(inventoryPanel, new Vector2(0f, 0f), new Vector2(1f, 0.08f), new Vector2(0.5f, 0f), Vector2.zero);
            AddOutline(inventoryPanel.gameObject, _panelOutline, new Vector2(2f, -2f));

            RectTransform inventoryLabelRoot = CreateRect("InventoryLabelRoot", inventoryPanel);
            Anchor(inventoryLabelRoot, new Vector2(0f, 0.72f), new Vector2(0.24f, 1f), new Vector2(0f, 1f), Vector2.zero);
            Text inventoryLabel = CreateText(inventoryLabelRoot, "ACTIVE PRIMES", 20, FontStyle.Bold);
            Stretch(inventoryLabel.rectTransform, 8f);

            HorizontalLayoutGroup inventoryLayout = inventoryPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            inventoryLayout.spacing = 16f;
            inventoryLayout.padding = new RectOffset(210, 18, 16, 16);
            inventoryLayout.childControlHeight = true;
            inventoryLayout.childControlWidth = false;
            inventoryLayout.childForceExpandHeight = true;
            inventoryLayout.childForceExpandWidth = false;
            inventoryLayout.childAlignment = TextAnchor.MiddleCenter;

            _inventoryRoot = inventoryPanel;
        }

        private void EnsureButtonCount(List<Button> buttons, int desiredCount, RectTransform parent, Vector2 size)
        {
            while (buttons.Count < desiredCount)
            {
                buttons.Add(CreateButton(parent, "Button", size, _compositeCardColor));
            }
        }

        private void SelectTarget(int index)
        {
            _selectedTargetIndex = _selectedTargetIndex == index ? -1 : index;
            Refresh();
            FocusSelection(index);
        }

        private void HandleTargetPressed(int index)
        {
            if (IsPrimeAt(index))
            {
                _selectedTargetIndex = index;
                TryBankPrimeFromUi(index);
                return;
            }

            SelectTarget(index);
        }

        private void FocusSelection(int index)
        {
            LayoutTargetsManually();
        }

        private void TryBankPrimeFromUi(int index)
        {
            if (!IsPrimeAt(index))
            {
                return;
            }

            PrimeRunState.PrimeCollectResult result = runState.TryBankPrime(index);
            if (result != PrimeRunState.PrimeCollectResult.Failed)
            {
                _selectedTargetIndex = -1;
                Refresh();
            }
        }

        private bool CanBankSelectedPrime()
        {
            return HasValidSelection() && IsPrimeAt(_selectedTargetIndex);
        }

        private bool CanDivideSelectedTarget()
        {
            return HasValidSelection() && !runState.Targets[_selectedTargetIndex].IsPrime;
        }

        private bool IsPrimeAt(int index)
        {
            return runState != null && index >= 0 && index < runState.Targets.Count && runState.Targets[index].IsPrime;
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private Button CreateButton(Transform parent, string label, Vector2 size, Color color)
        {
            Image panel = CreatePanel(parent, label, color);
            RectTransform rect = panel.rectTransform;
            LayoutElement layout = panel.gameObject.AddComponent<LayoutElement>();
            if (size.x > 0f)
            {
                layout.preferredWidth = size.x;
            }

            if (size.y > 0f)
            {
                layout.preferredHeight = size.y;
            }

            AddOutline(panel.gameObject, new Color(1f, 1f, 1f, 0.18f), new Vector2(2f, -2f));
            AddShadow(panel.gameObject, new Color(0f, 0f, 0f, 0.15f), new Vector2(0f, -10f));

            Button button = panel.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = color * 1.04f;
            colors.pressedColor = color * 0.9f;
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.55f, 0.51f, 0.46f, 0.8f);
            button.colors = colors;

            Text text = CreateText(rect, label, 30, FontStyle.Bold);
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.rectTransform.anchorMin = new Vector2(0f, 0.72f);
            text.rectTransform.anchorMax = new Vector2(1f, 1f);
            text.rectTransform.offsetMin = new Vector2(18f, 0f);
            text.rectTransform.offsetMax = new Vector2(-18f, -14f);

            RectTransform clusterRoot = CreateRect("ClusterRoot", rect);
            clusterRoot.anchorMin = new Vector2(0f, 0f);
            clusterRoot.anchorMax = new Vector2(1f, 0.78f);
            clusterRoot.offsetMin = new Vector2(14f, 14f);
            clusterRoot.offsetMax = new Vector2(-14f, -6f);
            clusterRoot.gameObject.AddComponent<ClusterCardView>();
            return button;
        }

        private Image CreatePanel(Transform parent, string name, Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private Text CreateText(Transform parent, string value, int fontSize, FontStyle style)
        {
            RectTransform rect = CreateRect("Text", parent);
            Text text = rect.gameObject.AddComponent<Text>();
            text.font = _font;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = new Color(0.18f, 0.12f, 0.08f, 1f);
            text.alignment = TextAnchor.MiddleCenter;
            text.supportRichText = false;
            return text;
        }

        private void AddTextureStripes(RectTransform parent)
        {
            for (int index = 0; index < 7; index++)
            {
                Image stripe = CreatePanel(parent, $"Stripe{index}", _backgroundAccent);
                RectTransform rect = stripe.rectTransform;
                rect.anchorMin = new Vector2(0f, index / 7f);
                rect.anchorMax = new Vector2(1f, index / 7f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(0f, 34f);
                rect.anchoredPosition = new Vector2(0f, 90f);
            }
        }

        private void AddOutline(GameObject target, Color color, Vector2 distance)
        {
            Outline outline = target.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
        }

        private void AddShadow(GameObject target, Color color, Vector2 distance)
        {
            Shadow shadow = target.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = distance;
        }

        private RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private bool HasValidSelection()
        {
            return runState != null && _selectedTargetIndex >= 0 && _selectedTargetIndex < runState.Targets.Count;
        }

        private void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        private void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 pivot, Vector2 sizeDelta)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = sizeDelta;
        }

        private void AddVerticalLayout(RectTransform rect, int spacing, int left, int right, int topBottom, TextAnchor alignment)
        {
            VerticalLayoutGroup layout = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(left, right, topBottom, topBottom);
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.childAlignment = alignment;
        }

        private void LayoutTargetsManually()
        {
            if (_targetListRoot == null || _carouselViewport == null)
            {
                return;
            }

            float viewportWidth = _carouselViewport.rect.width;
            float viewportHeight = _carouselViewport.rect.height;
            if (viewportWidth <= 0f || viewportHeight <= 0f)
            {
                return;
            }

            float cardWidth = Mathf.Min(230f, viewportWidth * 0.34f);
            float cardHeight = Mathf.Min(320f, viewportHeight * 0.72f);
            float spacing = 18f;
            float centerX = viewportWidth * 0.5f;
            float centerY = viewportHeight * 0.5f;
            float focusOffset = cardWidth + spacing;
            int visibleCount = Mathf.Min(VisibleCarouselSlots, runState != null ? runState.Targets.Count : 0);

            for (int index = 0; index < _targetButtons.Count; index++)
            {
                if (!_targetButtons[index].gameObject.activeSelf)
                {
                    continue;
                }

                RectTransform rect = _targetButtons[index].transform as RectTransform;
                LayoutElement layout = _targetButtons[index].GetComponent<LayoutElement>();
                if (layout != null)
                {
                    layout.ignoreLayout = true;
                    layout.preferredWidth = cardWidth;
                    layout.preferredHeight = cardHeight;
                }

                rect.anchorMin = new Vector2(0f, 0f);
                rect.anchorMax = new Vector2(0f, 0f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(cardWidth, cardHeight);

                float x;
                float totalWidth = Mathf.Max(0f, (visibleCount - 1) * focusOffset);
                x = centerX - totalWidth * 0.5f + index * focusOffset;

                rect.anchoredPosition = new Vector2(x, centerY);
            }
        }

        private int GetVisibleWindowStart(int visibleCount)
        {
            if (runState == null || runState.Targets.Count <= visibleCount)
            {
                return 0;
            }

            if (_selectedTargetIndex < 0)
            {
                return 0;
            }

            int halfWindow = visibleCount / 2;
            int start = _selectedTargetIndex - halfWindow;
            return Mathf.Clamp(start, 0, runState.Targets.Count - visibleCount);
        }

        private sealed class PrimeCardDragHandle : MonoBehaviour, IPointerClickHandler
        {
            private Action _onPressed;

            public void Configure(Action onPressed)
            {
                _onPressed = onPressed;
            }

            public void OnPointerClick(PointerEventData eventData)
            {
                _onPressed?.Invoke();
            }
        }

        private ClusterVisualRecipe BuildRecipe(PrimeTarget target)
        {
            ClusterVisualRecipe recipe = new()
            {
                currentValue = target.CurrentValue,
                isPrime = target.IsPrime,
                alpha = target.IsPrime
                    ? target.GetPrimeVisibility(runState.PrimeLifetime, runState.PrimeFadeStartNormalized)
                    : 1f,
                theme = _themeDefinition
            };

            List<int> factors = PrimeFactorizer.Factorize(target.CurrentValue);
            if (target.IsPrime)
            {
                recipe.primeCore = BuildPrimeDefinition(target.CurrentValue);
            }
            else
            {
                foreach (int factor in factors)
                {
                    recipe.factors.Add(BuildPrimeDefinition(factor));
                }
            }

            return recipe;
        }

        private PrimeVisualDefinition BuildPrimeDefinition(int primeValue)
        {
            return new PrimeVisualDefinition
            {
                primeValue = primeValue,
                shapeFamily = ResolveShapeFamily(primeValue),
                rarityTier = ResolveRarity(primeValue),
                primaryColor = ResolvePrimaryColor(primeValue),
                secondaryColor = ResolveSecondaryColor(primeValue),
                baseScale = ResolveScale(primeValue),
                glowStrength = ResolveGlow(primeValue)
            };
        }

        private PrimeShapeFamily ResolveShapeFamily(int primeValue)
        {
            if (primeValue <= 5)
            {
                return PrimeShapeFamily.Soft;
            }

            if (primeValue <= 13)
            {
                return PrimeShapeFamily.Prism;
            }

            if (primeValue <= 23)
            {
                return PrimeShapeFamily.Star;
            }

            return PrimeShapeFamily.Ancient;
        }

        private PrimeRarityTier ResolveRarity(int primeValue)
        {
            if (primeValue <= 7)
            {
                return PrimeRarityTier.Common;
            }

            if (primeValue <= 19)
            {
                return PrimeRarityTier.Uncommon;
            }

            if (primeValue <= 43)
            {
                return PrimeRarityTier.Rare;
            }

            return PrimeRarityTier.Epic;
        }

        private Color ResolvePrimaryColor(int primeValue)
        {
            return primeValue switch
            {
                2 => new Color(0.95f, 0.45f, 0.43f, 1f),
                3 => new Color(0.96f, 0.66f, 0.36f, 1f),
                5 => new Color(0.98f, 0.84f, 0.45f, 1f),
                7 => new Color(0.54f, 0.81f, 0.67f, 1f),
                11 => new Color(0.42f, 0.72f, 0.74f, 1f),
                13 => new Color(0.57f, 0.61f, 0.88f, 1f),
                17 => new Color(0.78f, 0.56f, 0.89f, 1f),
                19 => new Color(0.87f, 0.49f, 0.76f, 1f),
                _ => new Color(0.82f, 0.77f, 0.94f, 1f)
            };
        }

        private Color ResolveSecondaryColor(int primeValue)
        {
            Color primary = ResolvePrimaryColor(primeValue);
            return Color.Lerp(primary, new Color(0.99f, 0.95f, 0.88f, 1f), 0.38f);
        }

        private float ResolveScale(int primeValue)
        {
            if (primeValue <= 7)
            {
                return 0.92f;
            }

            if (primeValue <= 19)
            {
                return 1f;
            }

            if (primeValue <= 43)
            {
                return 1.08f;
            }

            return 1.16f;
        }

        private float ResolveGlow(int primeValue)
        {
            if (primeValue <= 7)
            {
                return 0.28f;
            }

            if (primeValue <= 19)
            {
                return 0.38f;
            }

            if (primeValue <= 43)
            {
                return 0.48f;
            }

            return 0.62f;
        }
    }
}
