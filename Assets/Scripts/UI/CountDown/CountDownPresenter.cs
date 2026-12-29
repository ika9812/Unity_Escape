using Cysharp.Threading.Tasks;
using UnityEngine;

public class CountDownPresenter
{
    private CountDownModel Model;

    private CountDownView View;

    public CountDownPresenter(CountDownModel model, CountDownView view)
    {
        Model = model;
        View = view;

        SetEvents();
    }

    private void SetEvents()
    {
        Model.OnCountDownUpdated += View.UpdateCountDownText;
    }

    public void ClearEvents()
    {
        Model.OnCountDownUpdated -= View.UpdateCountDownText;
    }

    public async UniTask StartCountDown()
    {
        await Model.StartCountDown();

        await View.ShowGameStart();

        GamaManager.Instance.ChangeState(GameState.Playing);
    }

}
