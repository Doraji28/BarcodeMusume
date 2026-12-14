using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using ETouch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class PlantsParts : MonoBehaviour
{
    [Header("성장 목표 설정")]
    [SerializeField] private int totalTouch = 100;
    [SerializeField] private int nowTouch = 0;

    [Header("다음 단계 연결")]
    [SerializeField] private DorajiParts dorajiOB;
    [SerializeField] private bool completePlants = true;

    [Header("바코드 색상 적용 (이파리 색으로 칠할 부분)")]
    [SerializeField] private SpriteRenderer[] leafTintRenderers;

    private bool complete = false;

    public void ApplyGenes(MusumeGenes genes) // 바코드 유전자 색상 적용
    {
        if (genes == null || leafTintRenderers == null) return;
        foreach (var r in leafTintRenderers)
        {
            if (r != null) r.color = genes.leafColor;
        }
    }

    private void OnEnable()
    {
        nowTouch = 0;
        complete = false;

        // 터치는 이벤트로 받는다: 아무리 빨리 눌러도 손가락이 닿은 횟수만큼 빠짐없이 호출된다.
        // (primaryTouch.press.wasPressedThisFrame은 빠른 연타에서 눌린 상태로 굳어 인식이 멈출 수 있음)
        EnhancedTouchSupport.Enable();
        ETouch.onFingerDown += OnFingerDown;
    }

    private void OnDisable()
    {
        ETouch.onFingerDown -= OnFingerDown;
        EnhancedTouchSupport.Disable();
    }

    private void OnFingerDown(Finger finger) // 화면 터치 (폰, Device Simulator)
    {
        PlantsTouch();
    }

    private void Update()
    {
        // 터치스크린이 없는 PC(일반 Game 창)에서만 마우스 클릭을 센다. (터치와 이중으로 세지 않게)
        if (Touchscreen.current != null) return;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlantsTouch();
        }
    }

    public void PlantsTouch()
    {
        if (complete) return;

        nowTouch++;

        if (nowTouch >= totalTouch)
        {
            complete = true;
            ChangeToDoraji();
        }
    }

    private void ChangeToDoraji()
    {
        if (dorajiOB != null)
        {
            dorajiOB.gameObject.SetActive(true);
        }

        if (completePlants)
        {
            gameObject.SetActive(false);
        }
    }
}
