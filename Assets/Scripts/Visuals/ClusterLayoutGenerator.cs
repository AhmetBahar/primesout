using System.Collections.Generic;
using UnityEngine;

namespace PrimeOut.Visuals
{
    public static class ClusterLayoutGenerator
    {
        public static List<Vector2> BuildNodeLayout(int count, float radius)
        {
            List<Vector2> positions = new();
            if (count <= 0)
            {
                return positions;
            }

            if (count == 1)
            {
                positions.Add(Vector2.zero);
                return positions;
            }

            if (count == 2)
            {
                positions.Add(new Vector2(-radius * 0.55f, 0f));
                positions.Add(new Vector2(radius * 0.55f, 0f));
                return positions;
            }

            if (count == 3)
            {
                positions.Add(new Vector2(0f, radius * 0.62f));
                positions.Add(new Vector2(-radius * 0.62f, -radius * 0.35f));
                positions.Add(new Vector2(radius * 0.62f, -radius * 0.35f));
                return positions;
            }

            if (count == 4)
            {
                positions.Add(new Vector2(0f, radius * 0.7f));
                positions.Add(new Vector2(-radius * 0.7f, 0f));
                positions.Add(new Vector2(radius * 0.7f, 0f));
                positions.Add(new Vector2(0f, -radius * 0.7f));
                return positions;
            }

            for (int index = 0; index < count; index++)
            {
                float angle = (Mathf.PI * 2f * index) / count;
                positions.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
            }

            return positions;
        }
    }
}
