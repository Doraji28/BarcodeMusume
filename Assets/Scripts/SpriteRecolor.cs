using UnityEngine;

/// <summary>
/// 어둡게 그려진 스프라이트를 원하는 색으로 "다시 칠한" 새 스프라이트를 만든다.
/// 일반 색 입히기(곱하기)는 그림보다 밝아질 수 없어서, 거의 검게 그린 눈은 색이 안 보인다.
/// 여기서는 그림의 명암(밝은 곳/어두운 곳)만 가져오고 밝기는 지정한 색 기준으로 새로 정한다.
/// ※ 원본 이미지의 Import 설정에서 Read/Write가 켜져 있어야 한다.
/// </summary>
public static class SpriteRecolor
{
    /// <summary>
    /// darkest: 그림에서 가장 어두운 픽셀이 될 밝기 (색 × darkest). 1이면 명암 없이 단색.
    /// keepWhiteAbove: 이 밝기 이상인 픽셀(눈 하이라이트 등)은 원래 색 그대로 둔다.
    /// 실패하면 null을 돌려준다 (그때는 기존 색 곱하기 방식을 쓰면 된다).
    /// </summary>
    public static Sprite Create(Sprite source, Color color, float darkest = 0.6f, float keepWhiteAbove = 0.9f, float keepDarkBelow = 0.3f)
    {
        if (source == null) return null;

        Texture2D texture = source.texture;
        if (!texture.isReadable)
        {
            Debug.LogWarning($"'{texture.name}' 이미지의 Read/Write가 꺼져 있어서 다시 칠할 수 없습니다. (Import 설정에서 켜주세요)");
            return null;
        }

        Rect rect = source.textureRect;
        int x = Mathf.RoundToInt(rect.x);
        int y = Mathf.RoundToInt(rect.y);
        int width = Mathf.RoundToInt(rect.width);
        int height = Mathf.RoundToInt(rect.height);

        Color[] pixels;
        try
        {
            pixels = texture.GetPixels(x, y, width, height);
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"'{texture.name}' 픽셀을 읽을 수 없습니다: {ex.Message}");
            return null;
        }

        // 1. 다시 칠할 부분(눈동자)에서 가장 어두운/밝은 밝기 찾기
        //    하이라이트(아주 밝은 곳)와 테두리·속눈썹(아주 어두운 곳)은 빼고 원래 그대로 둔다
        float min = 1f, max = 0f;
        foreach (Color p in pixels)
        {
            if (!ShouldRecolor(p, keepWhiteAbove, keepDarkBelow)) continue;
            float lum = Luminance(p);
            if (lum < min) min = lum;
            if (lum > max) max = lum;
        }
        float range = max - min;

        // 2. 원래 명암 비율대로 새 색을 칠하기
        for (int i = 0; i < pixels.Length; i++)
        {
            Color p = pixels[i];
            if (!ShouldRecolor(p, keepWhiteAbove, keepDarkBelow)) continue;

            float lum = Luminance(p);

            float t = range > 0.02f ? (lum - min) / range : 1f; // 단색 그림이면 전부 가장 밝게
            float shade = Mathf.Lerp(darkest, 1f, t);
            pixels[i] = new Color(color.r * shade, color.g * shade, color.b * shade, p.a);
        }

        var result = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            name = source.name + "_recolor",
            filterMode = texture.filterMode, // 도트 그림이면 Point 유지
            wrapMode = TextureWrapMode.Clamp,
        };
        result.SetPixels(pixels);
        result.Apply(false, true); // 다 칠했으면 CPU 메모리에서는 버린다

        Vector2 pivot = new Vector2(source.pivot.x / source.rect.width, source.pivot.y / source.rect.height);
        Sprite sprite = Sprite.Create(result, new Rect(0, 0, width, height), pivot, source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        sprite.name = result.name;
        return sprite;
    }

    /// <summary>Create로 만든 스프라이트와 텍스처를 메모리에서 지운다.</summary>
    public static void Release(Sprite sprite)
    {
        if (sprite == null) return;
        Texture2D texture = sprite.texture;
        Object.Destroy(sprite);
        if (texture != null) Object.Destroy(texture);
    }

    private static float Luminance(Color c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;

    // 투명한 곳, 하이라이트, 테두리(명도가 낮은 곳)는 다시 칠하지 않는다
    private static bool ShouldRecolor(Color p, float keepWhiteAbove, float keepDarkBelow)
    {
        if (p.a <= 0.01f) return false;
        if (Luminance(p) >= keepWhiteAbove) return false;
        Color.RGBToHSV(p, out _, out _, out float value);
        return value >= keepDarkBelow;
    }
}
