using UnityEngine;

/// <summary>
/// 바코드 스캔 → 식물(Plants) → 도라지(Doraji) → 딸래미(Musume) 흐름을 관리한다.
/// 바코드로 만든 유전자(MusumeGenes)를 세 단계에 모두 넘겨서
/// 같은 바코드면 식물부터 딸래미까지 항상 같은 모습이 되게 한다.
/// </summary>
public class GrowthManager : MonoBehaviour
{
    [Header("성장 단계 (씬에 있는 오브젝트 연결)")]
    [SerializeField] private PlantsParts plants;
    [SerializeField] private DorajiParts doraji;
    [SerializeField] private MusumeParts musume;

    [Header("시작 설정")]
    [SerializeField] private bool scanOnStart = true; // 게임 시작하자마자 카메라를 켤지

    public MusumeGenes CurrentGenes { get; private set; }

    private Barcode scanner;

    private void Start()
    {
        scanner = Barcode.Instance;
        HideAll();

        if (scanner == null)
        {
            Debug.LogError("Barcode를 찾을 수 없어서 스캔을 시작할 수 없습니다.");
            return;
        }
        scanner.OnScanned += OnBarcodeScanned;

        if (scanOnStart) scanner.StartScan();
    }

    private void OnDestroy()
    {
        if (scanner != null) scanner.OnScanned -= OnBarcodeScanned;
    }

    /// <summary>다시 스캔 (버튼에 연결해도 된다)</summary>
    public void Rescan()
    {
        HideAll();
        if (scanner != null) scanner.StartScan();
    }

    private void OnBarcodeScanned(string code)
    {
        CurrentGenes = MusumeGenes.FromBarcode(code);

        if (plants != null) plants.ApplyGenes(CurrentGenes);
        if (doraji != null) doraji.ApplyGenes(CurrentGenes);
        if (musume != null)
        {
            musume.ApplyGenes(CurrentGenes, true);
            Debug.Log($"바코드 {CurrentGenes.barcode} → 딸래미 외형 {musume.LookKey(CurrentGenes)}");
        }

        // 식물 단계부터 시작
        HideAll();
        if (plants != null) plants.gameObject.SetActive(true);
    }

    private void HideAll()
    {
        Hide(plants);
        Hide(doraji);
        Hide(musume);
    }

    private void Hide(Component stage)
    {
        if (stage == null) return;
        if (stage.gameObject == gameObject)
        {
            // 매니저 자신을 끄면 스캔까지 멈추고 정작 그림은 안 숨겨진다
            Debug.LogError($"{stage.GetType().Name}가 매니저 오브젝트에 붙어 있습니다. 메뉴 'BarcodeMusume > 바코드 씬 세팅'을 실행해서 캐릭터 쪽으로 옮기세요.");
            return;
        }
        stage.gameObject.SetActive(false);
    }
}
