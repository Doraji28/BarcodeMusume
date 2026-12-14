using UnityEngine;
using UnityEngine.InputSystem;

public class MusumeParts : MonoBehaviour
{
    [Header("캐릭터 파츠부위(바뀔곳)")]
    [SerializeField] private SpriteRenderer hairRenderer; //머리카락
    [SerializeField] private SpriteRenderer leafRenderer; //이파리
    [SerializeField] private SpriteRenderer clothesRenderer; //옷
    [SerializeField] private SpriteRenderer eyesRenderer; //눈
    [Header("캐릭터 베이스(피부색 용도)")]
    [SerializeField] private SpriteRenderer headRenderer; //머리
    [SerializeField] private SpriteRenderer bodyRenderer; //몸통

    [Header("부위별 스프라이트 목록")]
    [SerializeField] private Sprite[] hair; //머리카락
    [SerializeField] private Sprite[] leaf; //이파리
    [SerializeField] private Sprite[] clothes; //옷
    [SerializeField] private Sprite[] eyes; //눈

    [Header("눈 색상 (눈 그림이 어두워서 곱하기 대신 다시 칠하기)")]
    [SerializeField] private bool recolorEyes = true;
    [SerializeField, Range(0f, 1f)] private float eyesDarkest = 0.6f; // 눈에서 가장 어두운 부분의 밝기 (1이면 단색)

    [Header("입력 관련")]
    [SerializeField] private bool isTouchInput = true; // 터치 입력 여부
    [SerializeField] private InputActionReference touchAction; // InputActions > Click > TouchScreen 연결

    public bool HasGenes { get; private set; }      // 외형이 정해졌는지
    public bool IsFromBarcode { get; private set; } // 바코드로 정해진 외형인지 (이때는 터치로 안 바뀜)
    public MusumeGenes Genes { get; private set; }

    private Sprite recoloredEyes; // 다시 칠한 눈 (바뀔 때마다 이전 것은 지운다)

    private void OnEnable()
    {
        if (touchAction == null) return;
        touchAction.action.performed += OnTouchPerformed;
        touchAction.action.Enable();
    }

    private void OnDisable()
    {
        if (touchAction == null) return;
        touchAction.action.performed -= OnTouchPerformed;
        touchAction.action.Disable();
    }

    private void OnTouchPerformed(InputAction.CallbackContext context) // 화면 터치 / 마우스 클릭
    {
        if (!isTouchInput || IsFromBarcode) return; // 바코드 딸래미는 모습이 고정
        Debug.Log($"입력 감지됨({context.control.device.displayName}) -> GetRandomMusume 호출");
        GetRandomMusume(); // 무작위 딸래미 생성
    }

    public void GetRandomMusume() // 무작위 딸래미 생성 (테스트용: 임의의 바코드 번호로 만든다)
    {
        string randomCode = Random.Range(0, 1000000).ToString("D6") + Random.Range(0, 10000000).ToString("D7");
        ApplyGenes(MusumeGenes.FromBarcode(randomCode), false);
        Debug.Log($"랜덤 딸래미 생성: {LookKey(Genes)}");
    }

    public void ApplyGenes(MusumeGenes genes, bool fromBarcode) // 바코드 유전자로 모양 + 색상 적용
    {
        if (genes == null) return;
        Genes = genes;
        HasGenes = true;
        IsFromBarcode = fromBarcode;

        PartsApply(
            MusumeGenes.PickIndex(genes.hairShape, Count(hair)),
            MusumeGenes.PickIndex(genes.leafShape, Count(leaf)),
            MusumeGenes.PickIndex(genes.clothesShape, Count(clothes)),
            MusumeGenes.PickIndex(genes.eyesShape, Count(eyes))
        );

        // 색상: 스프라이트 색에 곱해지므로 원본 파츠가 흰색/회색일수록 정확한 색이 나온다
        ColorApply(hairRenderer, genes.hairColor);
        ColorApply(leafRenderer, genes.leafColor);
        ColorApply(clothesRenderer, genes.clothesColor);
        EyesColorApply(genes.eyesColor);
        ColorApply(headRenderer, genes.skinColor);
        ColorApply(bodyRenderer, genes.skinColor);
    }

    public string LookKey(MusumeGenes genes) // 겉모습 비교용 키 (같으면 같은 모습)
    {
        return genes == null ? "" : genes.LookKey(Count(hair), Count(eyes), Count(clothes), Count(leaf));
    }

    private static int Count(Sprite[] parts) => parts == null ? 0 : parts.Length;

    private void EyesColorApply(Color color) // 눈: 명암은 살리고 지정한 색 밝기로 다시 칠한다
    {
        if (eyesRenderer == null) return;

        SpriteRecolor.Release(recoloredEyes);
        recoloredEyes = null;

        if (recolorEyes && eyesRenderer.sprite != null)
        {
            recoloredEyes = SpriteRecolor.Create(eyesRenderer.sprite, color, eyesDarkest);
            if (recoloredEyes != null)
            {
                eyesRenderer.sprite = recoloredEyes;
                eyesRenderer.color = Color.white; // 이미 칠했으니 곱하지 않는다
                return;
            }
        }
        ColorApply(eyesRenderer, color); // 실패하면 기존 방식(곱하기)
    }

    private void OnDestroy()
    {
        SpriteRecolor.Release(recoloredEyes);
    }

    private static void ColorApply(SpriteRenderer partsRenderer, Color color)
    {
        if (partsRenderer != null) partsRenderer.color = color;
    }

    public void PartsApply(int hairIndex, int leafIndex, int clothesIndex, int eyesIndex) // 부위별 스프라이트 적용
    {
        SpriteApply(hairRenderer, hair, hairIndex);
        SpriteApply(leafRenderer, leaf, leafIndex);
        SpriteApply(clothesRenderer, clothes, clothesIndex);
        SpriteApply(eyesRenderer, eyes, eyesIndex);
    }

    private void SpriteApply(SpriteRenderer partsRenderer, Sprite[] parts, int index) // 스프라이트 적용
    {
        if (partsRenderer == null || parts == null || parts.Length == 0) return;
        int safeIndex = Mathf.Clamp(index, 0, parts.Length - 1);
        partsRenderer.sprite = parts[safeIndex];
    }

    private int GetRandomIndex(Sprite[] parts) // 무작위 인덱스 가져오기
    {
        if (parts == null || parts.Length == 0) return 0;
        return Random.Range(0, parts.Length);
    }
}
