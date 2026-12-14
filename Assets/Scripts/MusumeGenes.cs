using System;
using System.Text;
using UnityEngine;

/// <summary>
/// 바코드 번호 하나로 정해지는 딸래미의 "유전자".
/// 같은 바코드는 언제 어느 기기에서 찍어도 항상 같은 모습이 나온다.
/// (System.Random은 런타임마다 결과가 다를 수 있어서 직접 만든 해시/난수를 쓴다)
/// </summary>
[Serializable]
public class MusumeGenes
{
    public const int HueSteps = 24;     // 머리/눈/옷 색상 단계 수 (색이 확실히 구분되도록 나눔)
    public const int LeafHueSteps = 8;  // 이파리 색상 단계 수 (연두~청록 범위)

    // 피부색 후보 (기획에서 정한 18가지만 사용. 순서를 바꾸면 기존 바코드의 피부색이 바뀐다)
    private static readonly Color32[] SkinTones =
    {
        new Color32(0xFD, 0xDE, 0xCE, 255), // 1.  #FDDECE
        new Color32(0xFB, 0xCE, 0xBA, 255), // 2.  #FBCEBA
        new Color32(0xE6, 0xC5, 0xB5, 255), // 3.  #E6C5B5
        new Color32(0xD8, 0xBA, 0xB7, 255), // 4.  #D8BAB7
        new Color32(0xEA, 0xC1, 0xA1, 255), // 5.  #EAC1A1
        new Color32(0xF9, 0xC5, 0xB2, 255), // 6.  #F9C5B2
        new Color32(0xE4, 0xB3, 0x99, 255), // 7.  #E4B399
        new Color32(0xDE, 0xA4, 0x81, 255), // 8.  #DEA481
        new Color32(0xC1, 0x94, 0x7C, 255), // 9.  #C1947C
        new Color32(0xC1, 0x87, 0x69, 255), // 10. #C18769
        new Color32(0x99, 0x7B, 0x70, 255), // 11. #997B70
        new Color32(0x97, 0x74, 0x5F, 255), // 12. #97745F
        new Color32(0x8A, 0x66, 0x56, 255), // 13. #8A6656
        new Color32(0xB3, 0x73, 0x5A, 255), // 14. #B3735A
        new Color32(0x99, 0x5F, 0x4E, 255), // 15. #995F4E
        new Color32(0x85, 0x55, 0x4B, 255), // 16. #85554B
        new Color32(0x68, 0x4F, 0x45, 255), // 17. #684F45
        new Color32(0x58, 0x40, 0x38, 255), // 18. #584038
    };

    [Header("원본")]
    public string barcode;  // 정리된 바코드 번호
    public ulong seed;      // 바코드에서 만든 고유 시드

    [Header("모양 (스프라이트 개수로 나눈 나머지를 쓴다)")]
    public uint hairShape;
    public uint eyesShape;
    public uint clothesShape;
    public uint leafShape;

    [Header("색상 단계")]
    public int hairHue;
    public int eyesHue;
    public int clothesHue;
    public int leafHue;
    public int skinTone;

    [Header("실제 색상")]
    public Color hairColor;
    public Color eyesColor;
    public Color clothesColor;
    public Color leafColor;
    public Color skinColor;

    /// <summary>바코드 번호로 유전자를 만든다. 같은 번호 → 같은 결과.</summary>
    public static MusumeGenes FromBarcode(string rawBarcode)
    {
        var genes = new MusumeGenes();
        genes.barcode = Normalize(rawBarcode);
        genes.seed = Fnv1a64(genes.barcode);

        var rng = new SplitMix64(genes.seed);

        // 모양
        genes.hairShape = rng.NextUInt();
        genes.eyesShape = rng.NextUInt();
        genes.clothesShape = rng.NextUInt();
        genes.leafShape = rng.NextUInt();

        // 색상 단계
        genes.hairHue = rng.NextInt(HueSteps);
        genes.eyesHue = rng.NextInt(HueSteps);
        genes.clothesHue = rng.NextInt(HueSteps);
        genes.leafHue = rng.NextInt(LeafHueSteps);
        genes.skinTone = rng.NextInt(SkinTones.Length);

        // 색은 그림 위에 "곱해지기" 때문에 어두운 색을 넣으면 그림이 검게 묻힌다.
        // 그래서 명도는 높은 범위에서만 고르고, 파랑/보라처럼 원래 어둡게 보이는 색은 밝기를 끌어올린다.
        genes.hairColor = Brighten(Color.HSVToRGB((float)genes.hairHue / HueSteps, rng.NextFloat(0.3f, 0.7f), rng.NextFloat(0.85f, 1f)), MinHairLuminance);
        genes.eyesColor = Brighten(Color.HSVToRGB((float)genes.eyesHue / HueSteps, rng.NextFloat(0.4f, 0.75f), rng.NextFloat(0.9f, 1f)), MinEyesLuminance);
        genes.clothesColor = Brighten(Color.HSVToRGB((float)genes.clothesHue / HueSteps, rng.NextFloat(0.25f, 0.65f), rng.NextFloat(0.85f, 1f)), MinClothesLuminance);
        genes.leafColor = Brighten(Color.HSVToRGB(0.17f + genes.leafHue * (0.33f / LeafHueSteps), rng.NextFloat(0.4f, 0.75f), rng.NextFloat(0.8f, 1f)), MinLeafLuminance);
        genes.skinColor = SkinTones[genes.skinTone]; // 피부색은 정해진 18가지 그대로

        return genes;
    }

    // 부위별 최소 밝기 (0 = 검정, 1 = 흰색). 올릴수록 색이 밝고 연해진다.
    private const float MinHairLuminance = 0.6f;
    private const float MinEyesLuminance = 0.6f;
    private const float MinClothesLuminance = 0.65f;
    private const float MinLeafLuminance = 0.55f;

    /// <summary>눈에 보이는 밝기가 minLuminance보다 낮으면 흰색 쪽으로 섞어서 밝힌다. (색 계열은 유지)</summary>
    private static Color Brighten(Color color, float minLuminance)
    {
        float lum = Luminance(color);
        if (lum >= minLuminance) return color;
        float t = (minLuminance - lum) / (1f - lum);
        return Color.Lerp(color, Color.white, t);
    }

    // 사람 눈이 느끼는 밝기 (초록은 밝게, 파랑은 어둡게 느낀다)
    private static float Luminance(Color c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;

    /// <summary>스프라이트 개수에 맞춰 모양 번호를 고른다.</summary>
    public static int PickIndex(uint shape, int count)
    {
        if (count <= 0) return 0;
        return (int)(shape % (uint)count);
    }

    /// <summary>
    /// 겉모습 비교용 키. 키가 같으면 화면에서 같은 딸래미로 보인다.
    /// (채도/명도 차이는 빼고, 구분이 확실한 요소만 넣었다)
    /// </summary>
    public string LookKey(int hairCount, int eyesCount, int clothesCount, int leafCount)
    {
        return $"H{PickIndex(hairShape, hairCount)}c{hairHue}-E{PickIndex(eyesShape, eyesCount)}c{eyesHue}" +
               $"-C{PickIndex(clothesShape, clothesCount)}c{clothesHue}-L{PickIndex(leafShape, leafCount)}c{leafHue}-S{skinTone}";
    }

    /// <summary>
    /// 같은 상품인데 형식만 다른 경우를 하나로 맞춘다.
    /// 예) UPC-A 12자리 "012345678905" == EAN-13 "0012345678905"
    /// </summary>
    public static string Normalize(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return string.Empty;

        var sb = new StringBuilder(raw.Length);
        foreach (char c in raw)
        {
            if (!char.IsWhiteSpace(c)) sb.Append(c);
        }
        string code = sb.ToString();

        if (code.Length == 12 && IsAllDigits(code)) code = "0" + code;
        return code;
    }

    private static bool IsAllDigits(string s)
    {
        foreach (char c in s)
        {
            if (c < '0' || c > '9') return false;
        }
        return true;
    }

    // FNV-1a 64비트 해시: 어느 플랫폼에서든 결과가 같다.
    private static ulong Fnv1a64(string text)
    {
        const ulong offset = 14695981039346656037UL;
        const ulong prime = 1099511628211UL;
        ulong hash = offset;
        foreach (byte b in Encoding.UTF8.GetBytes(text))
        {
            hash ^= b;
            hash *= prime;
        }
        return hash;
    }

    // SplitMix64 난수: 시드가 같으면 항상 같은 순서로 숫자가 나온다.
    private struct SplitMix64
    {
        private ulong state;

        public SplitMix64(ulong seed) { state = seed; }

        public ulong Next()
        {
            state += 0x9E3779B97F4A7C15UL;
            ulong z = state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }

        public uint NextUInt() => (uint)(Next() >> 32);

        public int NextInt(int max) => max <= 0 ? 0 : (int)(Next() % (ulong)max);

        public float NextFloat(float min, float max)
        {
            float t = (Next() >> 40) / (float)(1UL << 24); // 0 이상 1 미만
            return min + (max - min) * t;
        }
    }
}
