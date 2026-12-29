using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

public class CountDownView : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI CountDownText;


    /// <summary>
    /// U)Iのカウントダウンテキストを更新する
    /// </summary>
    /// <param name="count"></param>
    public void UpdateCountDownText(int count)
    {
        CountDownText.enabled = true;
        CountDownText.text = count.ToString();
    }

    /// <summary>
    /// ゲームスタートを表示し、UIを非表示にする
    /// </summary>
    /// <returns></returns>
    public async UniTask ShowGameStart()
    {
        CountDownText.text = "Game Start!";
        await UniTask.Delay(1000);


        CountDownText.enabled = false;

    }
}
