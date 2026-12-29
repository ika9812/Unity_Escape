using TMPro;
using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [SerializeField] CountDownView CountDownView;
    [SerializeField] OrbCountView OrbCountView;

    private OrbCountModel OrbCountModel;
    OrbCountPresenter OrbCountPresenter;

    public CountDownPresenter CountDownPresenter { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        CountDownModel model = new CountDownModel();

        CountDownPresenter = new CountDownPresenter(model, CountDownView);

        OrbCountModel = new OrbCountModel(15);

        OrbCountPresenter = new OrbCountPresenter(OrbCountModel, OrbCountView);
    }

    private void OnDestroy()
    {
        CountDownPresenter?.ClearEvents();
        OrbCountPresenter?.ClearEvents();
    }

    /// <summary>
    /// スコアの追加処理
    /// </summary>
    public void AddScore()
    {
        OrbCountModel.AddScore();
    }

    /// <summary>
    /// ゴールの解放フラグ
    /// </summary>
    /// <returns>必要オーブ以上ならTrue</returns>
    public bool IsGoalUnlocked()
    {
        return OrbCountModel.IsGoalUnlicked;
    }

}
