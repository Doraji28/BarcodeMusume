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

    [Header("입력 관련")]
    [SerializeField] private bool isTouchInput = true; // 터치 입력 여부
    private void Start()
    {
        GetRandomMusume(); // 무작위 딸래미 생성
    }
    public void Update()
    {
        if (!isTouchInput) return;
        if(TouchScreen())
        {
            GetRandomMusume(); // 무작위 딸래미 생성
        }
    }
    
    private bool TouchScreen() //임시 코드
    {
        // 모바일 화면 터치 (이번 프레임에 새로 눌림)
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Debug.Log("입력 감지됨 -> GetRandomMusume 호출");
            return true;
        }

        // 에디터/PC 마우스 좌클릭 테스트 (이번 프레임에 새로 눌림)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("입력 감지됨 -> GetRandomMusume 호출");
            return true;
        }
        return false;
    }

    public void GetRandomMusume() // 무작위 딸래미 생성. (이미지 붙이기)
    {
        PartsApply(
            GetRandomIndex(hair),
            GetRandomIndex(leaf),
            GetRandomIndex(clothes),
            GetRandomIndex(eyes)
        );
        Debug.Log($"랜덤 딸래미 생성: 머리:{GetRandomIndex(hair)}, 이파리:{GetRandomIndex(leaf)}, 옷:{GetRandomIndex(clothes)}, 눈:{GetRandomIndex(eyes)}");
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
