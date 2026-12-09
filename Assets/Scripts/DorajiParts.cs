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

    private bool complete = false;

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
            musumeOB.GetRandomMusume();
        }

        if (completeDoraji)
        {
            gameObject.SetActive(false);
        }
    }
}
