using UnityEngine;
using UnityEngine.InputSystem;

public class PlantsParts : MonoBehaviour
{
    [Header("성장 목표 설정")]
    [SerializeField] private int totalTouch = 100;
    [SerializeField] private int nowTouch = 0;

    [Header("다음 단계 연결")]
    [SerializeField] private DorajiParts dorajiOB;
    [SerializeField] private bool completePlants = true;

    private bool complete = false;

    private void OnEnable()
    {
        nowTouch = 0;
        complete = false;
    }

    private void Update()
    {
        if (complete) return;

        if (ScreenTouch())
        {
            PlantsTouch();
        }
    }

    private bool ScreenTouch()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return true;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        return false;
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
