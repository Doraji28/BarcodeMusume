using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 메뉴 "BarcodeMusume > 바코드 씬 세팅" 한 번으로
/// 하이어라키에 바코드 스캔에 필요한 오브젝트를 만들고 서로 연결해 준다.
/// 여러 번 눌러도 이미 있는 건 다시 만들지 않는다.
/// </summary>
public static class BarcodeMusumeSetup
{
    private const string ManagerName = "GetMusumeManager";
    private const string CanvasName = "ScanCanvas";
    private const string PreviewName = "CameraPreview";
    private const string InputActionsPath = "Assets/Scripts/InputActions.inputactions";

    [MenuItem("BarcodeMusume/바코드 씬 세팅")]
    public static void Setup()
    {
        Undo.SetCurrentGroupName("바코드 씬 세팅");
        int undoGroup = Undo.GetCurrentGroup();

        // 1. 매니저 오브젝트 + Barcode / GrowthManager 컴포넌트
        GameObject manager = GameObject.Find(ManagerName);
        if (manager == null)
        {
            manager = new GameObject(ManagerName);
            Undo.RegisterCreatedObjectUndo(manager, "Create " + ManagerName);
        }
        Barcode barcode = GetOrAdd<Barcode>(manager);
        GrowthManager growth = GetOrAdd<GrowthManager>(manager);

        // 2. 카메라 미리보기용 Canvas + RawImage
        RawImage preview = CreatePreview(out AspectRatioFitter fitter);

        var barcodeSO = new SerializedObject(barcode);
        barcodeSO.FindProperty("previewImage").objectReferenceValue = preview;
        barcodeSO.FindProperty("previewFitter").objectReferenceValue = fitter;
        barcodeSO.ApplyModifiedProperties();

        // 3. 성장 단계 연결 (꺼져 있는 오브젝트도 찾는다)
        PlantsParts plants = FindInScene<PlantsParts>();
        DorajiParts doraji = FindInScene<DorajiParts>();
        MusumeParts musume = MoveMusumeToCharacter(FindInScene<MusumeParts>(), doraji);

        var growthSO = new SerializedObject(growth);
        growthSO.FindProperty("plants").objectReferenceValue = plants;
        growthSO.FindProperty("doraji").objectReferenceValue = doraji;
        growthSO.FindProperty("musume").objectReferenceValue = musume;
        growthSO.ApplyModifiedProperties();

        // 4. 식물 색: 식물 그림 전체를 이파리 색으로 칠한다 (비어 있을 때만)
        if (plants != null)
        {
            var plantsSO = new SerializedObject(plants);
            var tint = plantsSO.FindProperty("leafTintRenderers");
            if (tint.arraySize == 0)
            {
                var renderers = plants.GetComponentsInChildren<SpriteRenderer>(true);
                tint.arraySize = renderers.Length;
                for (int i = 0; i < renderers.Length; i++)
                    tint.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
            }
            plantsSO.ApplyModifiedProperties();
        }

        // 5. 딸래미 터치 입력: InputActions > Click > TouchScreen
        if (musume != null)
        {
            var touch = AssetDatabase.LoadAllAssetsAtPath(InputActionsPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && r.action.name == "TouchScreen");
            var musumeSO = new SerializedObject(musume);
            var touchProp = musumeSO.FindProperty("touchAction");
            if (touch != null && touchProp.objectReferenceValue == null)
                touchProp.objectReferenceValue = touch;
            musumeSO.ApplyModifiedProperties();
        }

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(manager.scene);
        Selection.activeGameObject = manager;

        string missing = string.Join(", ", new[]
        {
            plants == null ? "PlantsParts" : null,
            doraji == null ? "DorajiParts" : null,
            musume == null ? "MusumeParts" : null,
        }.Where(s => s != null));

        if (missing.Length > 0)
            Debug.LogWarning($"[바코드 씬 세팅] 씬에서 못 찾은 것: {missing}. 직접 GrowthManager에 연결하세요.");
        Debug.Log("[바코드 씬 세팅] 완료! 씬을 저장(Ctrl+S)하세요.");
    }

    private static RawImage CreatePreview(out AspectRatioFitter fitter)
    {
        GameObject canvasGO = GameObject.Find(CanvasName);
        if (canvasGO == null)
        {
            canvasGO = new GameObject(CanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGO, "Create " + CanvasName);

            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100; // 게임 화면 위에 카메라 영상이 보이게

            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
        }

        Transform previewT = canvasGO.transform.Find(PreviewName);
        GameObject previewGO;
        if (previewT == null)
        {
            previewGO = new GameObject(PreviewName, typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
            Undo.RegisterCreatedObjectUndo(previewGO, "Create " + PreviewName);
            previewGO.transform.SetParent(canvasGO.transform, false);

            var rt = previewGO.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            previewGO.GetComponent<RawImage>().raycastTarget = false;

            var f = previewGO.GetComponent<AspectRatioFitter>();
            f.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; // 화면을 꽉 채운다
            f.aspectRatio = 16f / 9f;
        }
        else
        {
            previewGO = previewT.gameObject;
        }

        fitter = previewGO.GetComponent<AspectRatioFitter>();
        return previewGO.GetComponent<RawImage>();
    }

    /// <summary>
    /// MusumeParts는 딸래미 그림의 루트(MusumeCharacter)에 붙어 있어야
    /// 켜고 끌 때 그림이 같이 사라진다. 다른 곳(예: GetMusumeManager)에 있으면 옮긴다.
    /// </summary>
    private static MusumeParts MoveMusumeToCharacter(MusumeParts musume, DorajiParts doraji)
    {
        if (musume == null) return null;

        var hair = new SerializedObject(musume).FindProperty("hairRenderer").objectReferenceValue as SpriteRenderer;
        if (hair == null)
        {
            Debug.LogWarning("[바코드 씬 세팅] MusumeParts의 Hair Renderer가 비어 있어서 딸래미 위치를 알 수 없습니다.");
            return musume;
        }

        GameObject characterRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(hair.gameObject);
        if (characterRoot == null) characterRoot = hair.transform.root.gameObject;
        if (musume.gameObject == characterRoot) return musume; // 이미 제자리

        var moved = characterRoot.GetComponent<MusumeParts>();
        if (moved == null) moved = Undo.AddComponent<MusumeParts>(characterRoot);
        EditorUtility.CopySerialized(musume, moved); // 스프라이트 목록, 렌더러 연결 등 그대로 복사

        // 도라지 → 딸래미 연결도 새 위치로
        if (doraji != null)
        {
            var dorajiSO = new SerializedObject(doraji);
            var musumeProp = dorajiSO.FindProperty("musumeOB");
            if (musumeProp.objectReferenceValue == null || musumeProp.objectReferenceValue == musume)
            {
                musumeProp.objectReferenceValue = moved;
                dorajiSO.ApplyModifiedProperties();
            }
        }

        Debug.Log($"[바코드 씬 세팅] MusumeParts를 '{musume.gameObject.name}' → '{characterRoot.name}'(으)로 옮겼습니다.");
        Undo.DestroyObjectImmediate(musume);
        return moved;
    }

    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : Undo.AddComponent<T>(go);
    }

    private static T FindInScene<T>() where T : Object
    {
        return Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
    }
}
