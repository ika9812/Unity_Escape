using TMPro;
using UnityEngine;

/// <summary>
/// ゲームでのステート
/// </summary>
public enum GameState
{
    Intro,
    CountDown,
    Playing,
    End
}



public class GamaManager : MonoBehaviour
{
    public static GamaManager Instance { get; private set; }

    

    public bool IsPlaying;

    public GameState CurrentState { get; private set; }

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
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        //実際はイントロを実行
        ChangeState(GameState.CountDown);

    }

    public void AddScore()
    {
        GameUIManager.Instance.AddScore();
    }

    public bool IsGoalUnLocked()
    {
        return GameUIManager.Instance.IsGoalUnlocked();
    }

    async public void ChangeState(GameState newState)
    {
        if(CurrentState == newState) return;

        CurrentState = newState;

        switch (CurrentState)
        {
            case GameState.Intro:
                break;
            case GameState.CountDown:
                await GameUIManager.Instance.CountDownPresenter.StartCountDown();
                break;
            case GameState.Playing:
                IsPlaying = true;
                break;
            case GameState.End:
                IsPlaying = false;
                break;
        }

    }
}
