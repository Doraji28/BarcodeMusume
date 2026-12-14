using UnityEngine;

public class DorajiParts : MonoBehaviour
{
    [Header("호감도 설정")]
    [SerializeField] private float likability = 0f;
    [SerializeField] private float totalLikability  = 100f;
    [SerializeField] private float waterLikability = 20f;
    [SerializeField] private float pattingLikability = 10f;

    [Header("다음 단계 연결")]
    [SerializeField] private MusumeParts musumeOB;
    [SerializeField] private bool completeDoraji = true;

    [Header("바코드 색상 적용")]
    [SerializeField] private SpriteRenderer[] leafTintRenderers;   // 이파리 색으로 칠할 부분
    [SerializeField] private SpriteRenderer[] flowerTintRenderers; // 꽃 → 나중에 머리카락 색이 된다

    private bool complete = false;

    public void ApplyGenes(MusumeGenes genes) // 바코드 유전자 색상 적용
    {
        if (genes == null) return;
        Tint(leafTintRenderers, genes.leafColor);
        Tint(flowerTintRenderers, genes.hairColor);
    }

    private static void Tint(SpriteRenderer[] renderers, Color color)
    {
        if (renderers == null) return;
        foreach (var r in renderers)
        {
            if (r != null) r.color = color;
        }
    }

    private void OnEnable()
    {
        likability = 0f;
        complete = false;
    }

    public void GiveWater()
    {
        AddLikeability(waterLikability);
    }

    public void Patting()
    {
        AddLikeability(pattingLikability);
    }

    public void AddLikeability(float likeAmount)
    {
        if (complete) return;

        likability = Mathf.Clamp(likability + likeAmount, 0f, totalLikability );

        if (likability >= totalLikability )
        {
            complete = true;
            ChangeToMusume();
        }
    }

    private void ChangeToMusume()
    {
        if (musumeOB != null)
        {
            musumeOB.gameObject.SetActive(true);
            if (!musumeOB.HasGenes) musumeOB.GetRandomMusume(); // 바코드 없이 테스트할 때만 랜덤
        }

        if (completeDoraji)
        {
            gameObject.SetActive(false);
        }
    }
}
