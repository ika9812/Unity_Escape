using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class CountDownModel 
{
    public event Action<int> OnCountDownUpdated;
    public event Action OnCountDownFinished;

    private readonly int StartCount;

    public CountDownModel(int startcount = 3)
    {
        StartCount = startcount;
    }

    /// <summary>
    /// カウントダウン処理
    /// </summary>
    /// <returns></returns>
    public async UniTask StartCountDown()
    {
        for (int i = StartCount; i > 0; i--)
        {
            OnCountDownUpdated?.Invoke(i); // カウントダウン更新時にイベントを発行
            await UniTask.Delay(1000); // 1秒待機
        }

        OnCountDownFinished?.Invoke(); // カウントダウン終了時にイベントを発行
    }
}
