using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using ZXing;
using ZXing.Common;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

/// <summary>
/// 스마트폰 뒷면 카메라로 바코드를 찍어서 번호를 읽는다.
/// StartScan() → 인식되면 OnScanned(바코드 번호) 이벤트 → 카메라 자동 종료.
/// </summary>
public class Barcode : Singleton<Barcode>
{
    [Header("카메라 미리보기 (Canvas 안의 RawImage)")]
    [SerializeField] private RawImage previewImage;
    [SerializeField] private AspectRatioFitter previewFitter; // 있으면 화면 비율을 카메라에 맞춘다

    [Header("스캔 설정")]
    [SerializeField] private int requestWidth = 1280;
    [SerializeField] private int requestHeight = 720;
    [SerializeField] private float scanInterval = 0.5f; // 몇 초마다 인식을 시도할지

    [Header("에디터 테스트용")]
    [SerializeField] private string testBarcode = "8801234567890";

    public event Action<string> OnScanned; // 인식된 바코드 번호
    public bool IsScanning => cancelToken != null;

    private CancellationTokenSource cancelToken;
    private WebCamTexture camTexture;
    private BarcodeReader reader;

    protected override void Awake()
    {
        base.Awake();
        reader = new BarcodeReader
        {
            AutoRotate = true,
            Options = new DecodingOptions
            {
                TryHarder = true,
                PossibleFormats = new List<BarcodeFormat>
                {
                    BarcodeFormat.EAN_13, BarcodeFormat.EAN_8,
                    BarcodeFormat.UPC_A, BarcodeFormat.UPC_E,
                    BarcodeFormat.CODE_128, BarcodeFormat.CODE_39,
                    BarcodeFormat.QR_CODE,
                },
            },
        };
        if (previewImage != null) previewImage.enabled = false;
    }

    /// <summary>스캔 시작 (버튼에 연결해도 된다)</summary>
    public void StartScan()
    {
        TokenClear();
        cancelToken = new CancellationTokenSource();
        ScanStart(cancelToken.Token).Forget();
    }

    /// <summary>스캔 중지</summary>
    public void StopScan()
    {
        TokenClear();
        OffCamera();
    }

    private async UniTaskVoid ScanStart(CancellationToken token)
    {
        try
        {
            if (!await RequestCameraPermission(token))
            {
                Debug.LogWarning("카메라 권한이 없어서 스캔할 수 없습니다.");
                StopScan();
                return;
            }

            if (!OnCamera())
            {
#if UNITY_EDITOR
                // PC에 카메라가 없으면 Test Barcode 번호로 바로 스캔한 것처럼 처리
                if (!string.IsNullOrWhiteSpace(testBarcode))
                {
                    TestScan();
                    return;
                }
#endif
                StopScan();
                return;
            }

            // 카메라가 실제 크기를 알려줄 때까지 대기 (처음 몇 프레임은 16x16)
            await UniTask.WaitUntil(() => camTexture != null && camTexture.width > 16, cancellationToken: token);

            Color32[] pixels = null;
            while (!token.IsCancellationRequested)
            {
                UpdatePreview();

                int width = camTexture.width;
                int height = camTexture.height;
                if (pixels == null || pixels.Length != width * height) pixels = new Color32[width * height];
                camTexture.GetPixels32(pixels);

                // 인식은 무거우니 다른 스레드에서. 끝나면 메인 스레드로 돌아온다.
                Result result = await UniTask.RunOnThreadPool(() => reader.Decode(pixels, width, height), cancellationToken: token);

                if (result != null && !string.IsNullOrWhiteSpace(result.Text))
                {
                    Debug.Log($"바코드 인식: {result.Text} ({result.BarcodeFormat})");
                    Complete(result.Text);
                    return;
                }

                await UniTask.Delay(TimeSpan.FromSeconds(scanInterval), cancellationToken: token);
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log("스캔이 취소되었습니다.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"바코드 스캔 오류: {ex.Message}");
            StopScan();
        }
    }

    private void Complete(string text)
    {
        StopScan();
        OnScanned?.Invoke(MusumeGenes.Normalize(text));
    }

    private async UniTask<bool> RequestCameraPermission(CancellationToken token)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (Permission.HasUserAuthorizedPermission(Permission.Camera)) return true;

        var answer = new UniTaskCompletionSource<bool>();
        var callbacks = new PermissionCallbacks();
        callbacks.PermissionGranted += _ => answer.TrySetResult(true);
        callbacks.PermissionDenied += _ => answer.TrySetResult(false);
        Permission.RequestUserPermission(Permission.Camera, callbacks);
        return await answer.Task.AttachExternalCancellation(token);
#else
        await UniTask.Yield(token);
        return true;
#endif
    }

    private bool OnCamera()
    {
        WebCamDevice[] devices = WebCamTexture.devices;
        if (devices.Length == 0)
        {
            Debug.LogWarning("카메라를 찾을 수 없습니다.");
            return false;
        }

        // 뒷면 카메라 우선
        string deviceName = devices[0].name;
        foreach (var device in devices)
        {
            if (!device.isFrontFacing)
            {
                deviceName = device.name;
                break;
            }
        }

        camTexture = new WebCamTexture(deviceName, requestWidth, requestHeight, 30);
        camTexture.Play();

        if (previewImage != null)
        {
            previewImage.texture = camTexture;
            previewImage.enabled = true;
        }
        return true;
    }

    // 폰을 세로로 들면 카메라 영상이 돌아가 있어서 회전/뒤집기를 맞춰준다.
    private void UpdatePreview()
    {
        if (previewImage == null || camTexture == null) return;

        previewImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, -camTexture.videoRotationAngle);
        previewImage.uvRect = camTexture.videoVerticallyMirrored ? new Rect(0f, 1f, 1f, -1f) : new Rect(0f, 0f, 1f, 1f);

        if (previewFitter != null && camTexture.height > 0)
        {
            // 원본 영상 비율 그대로 두고 RawImage를 회전시키면 찌그러지지 않는다
            previewFitter.aspectRatio = (float)camTexture.width / camTexture.height;
        }
    }

    private void TokenClear()
    {
        if (cancelToken != null)
        {
            cancelToken.Cancel();
            cancelToken.Dispose();
            cancelToken = null;
        }
    }

    private void OffCamera()
    {
        if (camTexture != null)
        {
            if (camTexture.isPlaying) camTexture.Stop();
            Destroy(camTexture);
            camTexture = null;
        }
        if (previewImage != null)
        {
            previewImage.texture = null;
            previewImage.enabled = false;
        }
    }

    [ContextMenu("테스트 바코드로 스캔")]
    private void TestScan()
    {
        Debug.Log($"테스트 바코드 사용: {testBarcode}");
        Complete(testBarcode);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        TokenClear();
        OffCamera();
    }
}
