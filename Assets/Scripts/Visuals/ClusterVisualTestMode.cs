using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PrimeOut.Visuals
{
    public sealed class ClusterVisualTestMode : MonoBehaviour
    {
        [SerializeField] private int[] sampleValues = { 2, 7, 13, 29, 97, 30, 49, 91, 210 };

        private readonly List<ClusterCardView> _cards = new();
        private readonly ThemeVisualDefinition _theme = new();
        private Canvas _canvas;
        private Font _font;

        private void Awake()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildUi();
        }

        private void Start()
        {
            Canvas.ForceUpdateCanvases();
            RenderSamples();
        }

        private void BuildUi()
        {
            GameObject canvasObject = new("ClusterVisualTestCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);

            _canvas = canvasObject.GetComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1440f, 2560f);
            scaler.matchWidthOrHeight = 1f;

            Image background = CreateImage(canvasObject.transform, "Background", new Color(0.9f, 0.84f, 0.76f, 1f));
            Stretch(background.rectTransform, 0f);

            RectTransform root = CreateRect("Root", canvasObject.transform);
            Stretch(root, 32f);

            Text title = CreateText(root, "PrimeOut Visual Grammar Test", 40, FontStyle.Bold);
            title.rectTransform.anchorMin = new Vector2(0f, 0.92f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(0f, 0f);
            title.rectTransform.offsetMax = new Vector2(0f, 0f);

            RectTransform gridRoot = CreateRect("GridRoot", root);
            gridRoot.anchorMin = new Vector2(0f, 0f);
            gridRoot.anchorMax = new Vector2(1f, 0.9f);
            gridRoot.offsetMin = Vector2.zero;
            gridRoot.offsetMax = Vector2.zero;

            GridLayoutGroup grid = gridRoot.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(260f, 340f);
            grid.spacing = new Vector2(22f, 22f);
            grid.padding = new RectOffset(24, 24, 180, 24);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperCenter;

            for (int index = 0; index < sampleValues.Length; index++)
            {
                RectTransform cardRoot = CreateRect($"Sample_{sampleValues[index]}", gridRoot);
                LayoutElement layout = cardRoot.gameObject.AddComponent<LayoutElement>();
                layout.preferredWidth = 260f;
                layout.preferredHeight = 340f;

                Image panel = cardRoot.gameObject.AddComponent<Image>();
                panel.color = new Color(0.95f, 0.9f, 0.82f, 1f);

                Outline outline = cardRoot.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.55f, 0.42f, 0.29f, 0.75f);
                outline.effectDistance = new Vector2(2f, -2f);

                Text label = CreateText(cardRoot, sampleValues[index].ToString(), 34, FontStyle.Bold);
                label.rectTransform.anchorMin = new Vector2(0f, 0.78f);
                label.rectTransform.anchorMax = new Vector2(1f, 1f);
                label.rectTransform.offsetMin = new Vector2(16f, 0f);
                label.rectTransform.offsetMax = new Vector2(-16f, -10f);

                RectTransform clusterRoot = CreateRect("ClusterRoot", cardRoot);
                clusterRoot.anchorMin = new Vector2(0f, 0f);
                clusterRoot.anchorMax = new Vector2(1f, 0.8f);
                clusterRoot.offsetMin = new Vector2(12f, 12f);
                clusterRoot.offsetMax = new Vector2(-12f, -8f);
                ClusterCardView view = clusterRoot.gameObject.AddComponent<ClusterCardView>();
                _cards.Add(view);
            }
        }

        private void RenderSamples()
        {
            for (int index = 0; index < sampleValues.Length && index < _cards.Count; index++)
            {
                int value = sampleValues[index];
                List<int> factors = PrimeFactorizer.Factorize(value);
                ClusterVisualRecipe recipe = new()
                {
                    currentValue = value,
                    isPrime = factors.Count == 1 && factors[0] == value,
                    alpha = 1f,
                    theme = _theme
                };

                if (recipe.isPrime)
                {
                    recipe.primeCore = PrimeVisualResolver.BuildPrimeDefinition(value);
                }
                else
                {
                    foreach (int factor in factors)
                    {
                        recipe.factors.Add(PrimeVisualResolver.BuildPrimeDefinition(factor));
                    }
                }

                _cards[index].Render(recipe);
            }
        }

        private RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private Image CreateImage(Transform parent, string name, Color color)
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
            return text;
        }

        private void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }
    }
}
