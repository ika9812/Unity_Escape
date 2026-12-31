using System.Collections;
using UnityEngine;

public enum DoorState
{
    Closed,
    Opening,
    Opened,
    Closing
}

public class Door : MonoBehaviour,IInteractable
{
    [Header("回転軸")]
    [SerializeField] private Transform DoorPivot;

    [Header("開閉設定")]
    [SerializeField] private float OpenAngle = 90f;
    [SerializeField] private float Duration = 1f;

    [Header("ロック設定")]
    [SerializeField] private bool IsLocked;

    public DoorState CurrentState { get; private set; }
        = DoorState.Closed;

    private Quaternion ClosedRotation;
    private Quaternion OpenedRotation;

    private void Awake()
    {
        ClosedRotation = DoorPivot.localRotation;

        OpenedRotation = ClosedRotation *
            Quaternion.Euler(0f, OpenAngle, 0f);
    }

    /// <summary>
    /// インタラクト処理
    /// </summary>
    public void Interact()
    {
        if (IsLocked) return;

        switch (CurrentState)
        {
            case DoorState.Closed:
                Open();
                break;

            case DoorState.Opened:
                Close();
                break;
        }
    }

    /// <summary>
    /// ドアを開く
    /// </summary>
    private void Open()
    {
        CurrentState = DoorState.Opening;

        StartCoroutine(RotateDoor(
            OpenedRotation, DoorState.Opened));
    }

    /// <summary>
    /// ドアを閉じる
    /// </summary>
    private void Close()
    {
        CurrentState = DoorState.Closing;

        StartCoroutine(RotateDoor(
            ClosedRotation, DoorState.Closed));
    }

    /// <summary>
    /// ドアの回転処理
    /// </summary>
    private IEnumerator RotateDoor(
        Quaternion targetRotation,
        DoorState nextState)
    {
        Quaternion startRotation = DoorPivot.localRotation;

        float elapsedTime = 0f;

        while (elapsedTime < Duration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / Duration);

            // 開始時と終了時を滑らかにする
            t = Mathf.SmoothStep(0f, 1f, t);

            DoorPivot.localRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t);

            yield return null;
        }

        DoorPivot.localRotation = targetRotation;

        CurrentState = nextState;
    }

    /// <summary>
    /// ロック解除
    /// </summary>
    public void Unlock()
    {
        IsLocked = false;
    }
}