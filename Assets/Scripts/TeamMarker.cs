using UnityEngine;

namespace ArcaneTowers
{
    public static class TeamMarker
    {
        private static Sprite ringSprite;

        public static void Attach(Unit unit)
        {
            if (ringSprite == null)
                ringSprite = CreateRing();

            GameObject marker = new GameObject("TeamMarker");

            marker.transform.SetParent(unit.transform, false);

            marker.transform.localPosition =
                new Vector3(0f, -0.2f, 0f);

            float size = unit.Data.bodyRadius * 3f;

            marker.transform.localScale =
                new Vector3(size, size * 0.45f, 1f);

            var renderer = marker.AddComponent<SpriteRenderer>();

            renderer.sprite = ringSprite;

            renderer.color = unit.Team == Team.Player
                ? new Color(0.15f, 0.55f, 1f, 0.9f)
                : new Color(1f, 0.2f, 0.2f, 0.9f);

            renderer.sortingOrder = -2000;

            unit.Health.Died += _ =>
            {
                marker.SetActive(false);
            };
        }

        private static Sprite CreateRing()
        {
            int size = 64;

            Texture2D texture =
                new Texture2D(size, size, TextureFormat.RGBA32, false);

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2(31.5f, 31.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance =
                        Vector2.Distance(new Vector2(x, y), center);

                    Color color = Color.clear;

                    if (distance <= 30f && distance >= 26f)
                    {
                        color = Color.white;
                    }
                    else if (distance < 26f)
                    {
                        color = new Color(1f, 1f, 1f, 0.12f);
                    }

                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();

            return Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                64f
            );
        }
    }
}