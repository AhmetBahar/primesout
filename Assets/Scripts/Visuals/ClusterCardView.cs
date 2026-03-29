using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PrimeOut.Visuals
{
    public sealed class ClusterCardView : MonoBehaviour
    {
        private readonly List<Image> _nodes = new();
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
                SetActiveCount(_nodes, 0);
                SetActiveCount(_glows, 0);
                SetActiveCount(_links, 0);
                return;
            }

            List<PrimeVisualDefinition> source = recipe.isPrime
                ? new List<PrimeVisualDefinition> { recipe.primeCore }
                : recipe.factors;

            float radius = Mathf.Min(_root.rect.width, _root.rect.height) * (recipe.isPrime ? 0.08f : 0.18f);
            List<Vector2> positions = ClusterLayoutGenerator.BuildNodeLayout(source.Count, radius);

            SetActiveCount(_nodes, source.Count);
            SetActiveCount(_glows, source.Count);
            SetActiveCount(_links, Mathf.Max(0, source.Count - 1));

            for (int index = 0; index < source.Count; index++)
            {
                PrimeVisualDefinition definition = source[index];
                Image node = GetOrCreate(_nodes, index, "Node");
                Image glow = GetOrCreate(_glows, index, "Glow");

                ConfigureNode(node.rectTransform, positions[index], definition.baseScale, recipe.alpha);
                ConfigureGlow(glow.rectTransform, positions[index], definition, recipe);

                node.color = Color.Lerp(definition.secondaryColor, definition.primaryColor, 0.72f) * new Color(1f, 1f, 1f, recipe.alpha);
                glow.color = recipe.theme.highlightColor * new Color(1f, 1f, 1f, definition.glowStrength * recipe.alpha);
            }

            for (int index = 0; index < source.Count - 1; index++)
            {
                Image link = GetOrCreate(_links, index, "Link");
                ConfigureLink(link.rectTransform, positions[index], positions[index + 1], recipe);
            }
        }

        private void ConfigureNode(RectTransform rect, Vector2 anchoredPosition, float scale, float alpha)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(48f, 48f) * scale;
            rect.SetAsLastSibling();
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
            rect.GetComponent<Image>().color = recipe.theme.linkColor * new Color(1f, 1f, 1f, 0.8f * recipe.alpha);
            rect.SetAsFirstSibling();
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

        private void SetActiveCount(List<Image> pool, int activeCount)
        {
            for (int index = 0; index < pool.Count; index++)
            {
                pool[index].gameObject.SetActive(index < activeCount);
            }
        }
    }
}
