using UnityEngine;
using UnityEngine.UI;

namespace SortFlowKit
{
    public enum GraphicShape
    {
        Circle,
        Square,
        Triangle,
        Rectangle
    }

    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ProceduralShapeGraphic : MaskableGraphic
    {
        [SerializeField] private GraphicShape shape = GraphicShape.Circle;
        [SerializeField] private Color fillColor = Color.white;
        [SerializeField] private Color outlineColor = Color.black;
        [SerializeField, Range(0.55f, 0.95f)] private float innerScale = 0.82f;

        public GraphicShape Shape
        {
            get => shape;
            set
            {
                shape = value;
                SetVerticesDirty();
            }
        }

        public Color FillColor
        {
            get => fillColor;
            set
            {
                fillColor = value;
                SetVerticesDirty();
            }
        }

        public Color OutlineColor
        {
            get => outlineColor;
            set
            {
                outlineColor = value;
                SetVerticesDirty();
            }
        }

        public float InnerScale
        {
            get => innerScale;
            set
            {
                innerScale = Mathf.Clamp(value, 0.55f, 0.95f);
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();

            Rect rect = GetPixelAdjustedRect();
            Vector2 center = rect.center;
            Vector2[] outer = CreateVertices(rect, center, 1f);
            Vector2[] inner = CreateVertices(rect, center, innerScale);
            Color tint = color;

            AddFilledPolygon(vertexHelper, center, outer, outlineColor * tint);
            AddFilledPolygon(vertexHelper, center, inner, fillColor * tint);
        }

        private Vector2[] CreateVertices(Rect rect, Vector2 center, float scale)
        {
            float halfWidth = rect.width * 0.46f * scale;
            float halfHeight = rect.height * 0.46f * scale;

            switch (shape)
            {
                case GraphicShape.Circle:
                {
                    const int segments = 36;
                    Vector2[] points = new Vector2[segments];
                    float radius = Mathf.Min(halfWidth, halfHeight);
                    for (int i = 0; i < segments; i++)
                    {
                        float angle = 2f * Mathf.PI * i / segments;
                        points[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    }

                    return points;
                }
                case GraphicShape.Square:
                    return new[]
                    {
                        center + new Vector2(-halfWidth, -halfHeight),
                        center + new Vector2(halfWidth, -halfHeight),
                        center + new Vector2(halfWidth, halfHeight),
                        center + new Vector2(-halfWidth, halfHeight)
                    };
                case GraphicShape.Triangle:
                    return new[]
                    {
                        center + new Vector2(0f, halfHeight),
                        center + new Vector2(-halfWidth, -halfHeight),
                        center + new Vector2(halfWidth, -halfHeight)
                    };
                case GraphicShape.Rectangle:
                {
                    float insetX = rect.width * (0.04f + (1f - scale) * 0.45f);
                    float insetY = rect.height * (0.04f + (1f - scale) * 0.45f);
                    return new[]
                    {
                        new Vector2(rect.xMin + insetX, rect.yMin + insetY),
                        new Vector2(rect.xMax - insetX, rect.yMin + insetY),
                        new Vector2(rect.xMax - insetX, rect.yMax - insetY),
                        new Vector2(rect.xMin + insetX, rect.yMax - insetY)
                    };
                }
                default:
                    return new Vector2[0];
            }
        }

        private static void AddFilledPolygon(VertexHelper vertexHelper, Vector2 center, Vector2[] points, Color fill)
        {
            if (points.Length < 3)
            {
                return;
            }

            int centerIndex = vertexHelper.currentVertCount;
            vertexHelper.AddVert(center, fill, Vector2.zero);
            for (int i = 0; i < points.Length; i++)
            {
                vertexHelper.AddVert(points[i], fill, Vector2.zero);
            }

            for (int i = 0; i < points.Length; i++)
            {
                int current = centerIndex + 1 + i;
                int next = centerIndex + 1 + ((i + 1) % points.Length);
                vertexHelper.AddTriangle(centerIndex, current, next);
            }
        }
    }
}
