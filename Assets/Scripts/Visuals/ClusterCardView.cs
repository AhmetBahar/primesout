using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PrimeOut.Visuals
{
    public sealed class ClusterCardView : MonoBehaviour
    {
        private readonly List<Image> _shadows = new();
        private readonly List<Image> _nodes = new();
        private readonly List<Image> _cores = new();
        private readonly List<Image> _highlights = new();
        private readonly List<Image> _glows = new();
        private readonly List<Image> _links = new();

        private RectTransform _root;

        private void Awake()
        {
            _root = transform as RectTransform;
        }

        public void Render(ClusterVisualRecipe recipe)
        {
            if (_root == null)
            {
                _root = transform as RectTransform;
            }

            if (recipe == null)
            {
                SetActiveCount(_shadows, 0);
                SetActiveCount(_nodes, 0);
                SetActiveCount(_cores, 0);
                SetActiveCount(_highlights, 0);
                SetActiveCount(_glows, 0);
                SetActiveCount(_links, 0);
                return;
            }

            List<PrimeVisualDefinition> source = recipe.isPrime
                ? new List<PrimeVisualDefinition> { recipe.primeCore }
                : recipe.factors;

            if (source.Count == 0 || source[0] == null)
            {
                SetActiveCount(_shadows, 0);
                SetActiveCount(_nodes, 0);
                SetActiveCount(_cores, 0);
                SetActiveCount(_highlights, 0);
                SetActiveCount(_glows, 0);
                SetActiveCount(_links, 0);
                return;
            }

            float rootWidth = _root.rect.width > 1f ? _root.rect.width : 220f;
            float rootHeight = _root.rect.height > 1f ? _root.rect.height : 250f;
            float radius = Mathf.Min(rootWidth, rootHeight) * (recipe.isPrime ? 0.08f : 0.22f);
            List<Vector2> positions = ClusterLayoutGenerator.BuildNodeLayout(source.Count, radius);

            SetActiveCount(_shadows, source.Count);
            SetActiveCount(_nodes, source.Count);
            SetActiveCount(_cores, source.Count);
            SetActiveCount(_highlights, source.Count);
            SetActiveCount(_glows, source.Count);
            SetActiveCount(_links, Mathf.Max(0, source.Count - 1));

            for (int index = 0; index < source.Count; index++)
            {
                PrimeVisualDefinition definition = source[index];
                Image shadow = GetOrCreate(_shadows, index, "Shadow");
                Image node = GetOrCreate(_nodes, index, "Node");
                Image core = GetOrCreate(_cores, index, "Core");
                Image highlight = GetOrCreate(_highlights, index, "Highlight");
                Image glow = GetOrCreate(_glows, index, "Glow");

                ConfigureShadow(shadow.rectTransform, positions[index], definition, recipe);
                ConfigureNode(node.rectTransform, positions[index], definition, recipe);
                ConfigureCore(core.rectTransform, positions[index], definition, recipe);
                ConfigureHighlight(highlight.rectTransform, positions[index], definition, recipe);
                ConfigureGlow(glow.rectTransform, positions[index], definition, recipe);

                shadow.color = WithAlpha(recipe.theme.cardShadowColor, 0.9f * recipe.alpha);
                node.color = WithAlpha(Color.Lerp(definition.secondaryColor, definition.primaryColor, 0.72f), recipe.alpha);
                core.color = WithAlpha(Color.Lerp(definition.primaryColor, Color.white, 0.45f), 0.82f * recipe.alpha);
                highlight.color = WithAlpha(recipe.theme.highlightColor, 0.86f * recipe.alpha);
                glow.color = WithAlpha(Color.Lerp(recipe.theme.sparkleColor, definition.primaryColor, 0.25f), definition.glowStrength * recipe.alpha);

                ApplyShape(shadow, definition.shapeFamily);
                ApplyShape(node, definition.shapeFamily);
                ApplyShape(core, definition.shapeFamily);
                ApplyShape(highlight, definition.shapeFamily);
                ApplyShape(glow, PrimeShapeFamily.Soft);
            }

            for (int index = 0; index < source.Count - 1; index++)
            {
                Image link = GetOrCreate(_links, index, "Link");
                ConfigureLink(link.rectTransform, positions[index], positions[index + 1], recipe);
            }
        }

        private void ConfigureShadow(RectTransform rect, Vector2 anchoredPosition, PrimeVisualDefinition definition, ClusterVisualRecipe recipe)
        {
            ConfigureLayer(rect, anchoredPosition + new Vector2(0f, -7f), 56f * definition.baseScale, 56f * definition.baseScale, 0f);
            rect.SetAsFirstSibling();
        }

        private void ConfigureNode(RectTransform rect, Vector2 anchoredPosition, PrimeVisualDefinition definition, ClusterVisualRecipe recipe)
        {
            Vector2 size = GetShapeSize(definition.shapeFamily, 52f * definition.baseScale);
            ConfigureLayer(rect, anchoredPosition, size.x, size.y, GetShapeRotation(definition.shapeFamily));
        }

        private void ConfigureCore(RectTransform rect, Vector2 anchoredPosition, PrimeVisualDefinition definition, ClusterVisualRecipe recipe)
        {
            Vector2 size = GetShapeSize(definition.shapeFamily, 28f * definition.baseScale);
            ConfigureLayer(rect, anchoredPosition + new Vector2(0f, -2f), size.x, size.y, GetShapeRotation(definition.shapeFamily));
        }

        private void ConfigureHighlight(RectTransform rect, Vector2 anchoredPosition, PrimeVisualDefinition definition, ClusterVisualRecipe recipe)
        {
            Vector2 size = GetShapeSize(definition.shapeFamily, 18f * definition.baseScale);
            ConfigureLayer(rect, anchoredPosition + new Vector2(-8f, 10f), size.x, size.y, GetShapeRotation(definition.shapeFamily));
        }

        private void ConfigureGlow(RectTransform rect, Vector2 anchoredPosition, PrimeVisualDefinition definition, ClusterVisualRecipe recipe)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition + new Vector2(0f, 3f);
            rect.sizeDelta = new Vector2(78f, 78f) * definition.baseScale;
            rect.SetAsFirstSibling();
        }

        private void ConfigureLink(RectTransform rect, Vector2 from, Vector2 to, ClusterVisualRecipe recipe)
        {
            Vector2 delta = to - from;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = from + delta * 0.5f;
            rect.sizeDelta = new Vector2(delta.magnitude, 8f);
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            Image image = rect.GetComponent<Image>();
            image.sprite = PrimeShapeSpriteFactory.GetSoftSprite();
            image.color = WithAlpha(recipe.theme.linkColor, 0.82f * recipe.alpha);
            rect.SetAsFirstSibling();
        }

        private void ConfigureLayer(RectTransform rect, Vector2 anchoredPosition, float width, float height, float rotation)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(width, height);
            rect.localRotation = Quaternion.Euler(0f, 0f, rotation);
        }

        private void ApplyShape(Image image, PrimeShapeFamily family)
        {
            image.type = Image.Type.Simple;
            image.sprite = image.name.Contains("Core")
                ? PrimeShapeSpriteFactory.GetCoreSprite(family)
                : PrimeShapeSpriteFactory.GetShapeSprite(family);
            image.preserveAspect = false;
            RectTransform rect = image.rectTransform;

            switch (family)
            {
                case PrimeShapeFamily.Soft:
                    rect.localRotation = Quaternion.identity;
                    break;
                case PrimeShapeFamily.Prism:
                    rect.localRotation = Quaternion.Euler(0f, 0f, 18f);
                    break;
                case PrimeShapeFamily.Star:
                    rect.localRotation = Quaternion.Euler(0f, 0f, 36f);
                    break;
                case PrimeShapeFamily.Ancient:
                    rect.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    break;
            }
        }

        private Vector2 GetShapeSize(PrimeShapeFamily family, float baseSize)
        {
            return family switch
            {
                PrimeShapeFamily.Soft => new Vector2(baseSize, baseSize),
                PrimeShapeFamily.Prism => new Vector2(baseSize * 0.92f, baseSize * 1.08f),
                PrimeShapeFamily.Star => new Vector2(baseSize * 1.06f, baseSize * 1.06f),
                PrimeShapeFamily.Ancient => new Vector2(baseSize * 1.12f, baseSize * 1.12f),
                _ => new Vector2(baseSize, baseSize)
            };
        }

        private float GetShapeRotation(PrimeShapeFamily family)
        {
            return family switch
            {
                PrimeShapeFamily.Soft => 0f,
                PrimeShapeFamily.Prism => 18f,
                PrimeShapeFamily.Star => 30f,
                PrimeShapeFamily.Ancient => 45f,
                _ => 0f
            };
        }

        private Image GetOrCreate(List<Image> pool, int index, string prefix)
        {
            while (pool.Count <= index)
            {
                GameObject go = new($"{prefix}_{pool.Count}", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(transform, false);
                pool.Add(go.GetComponent<Image>());
            }

            pool[index].gameObject.SetActive(true);
            return pool[index];
        }

        private Color WithAlpha(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }

        private void SetActiveCount(List<Image> pool, int activeCount)
        {
            for (int index = 0; index < pool.Count; index++)
            {
                pool[index].gameObject.SetActive(index < activeCount);
            }
        }
    }
}
