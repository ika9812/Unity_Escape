using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーマネージャー
/// </summary>
[RequireComponent(typeof(CharacterController)), RequireComponent(typeof(PlayerInput))]
public class Player : MonoBehaviour
{
    public PlayerInputHandle Input { get; private set; }
    public PlayerMoveMent Move { get; private set; }
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerInteract Interact { get; private set; }


    [SerializeField] private PlayerStatus Status;

    CharacterController CharacterController;
    public PlayerInput PlayerInput { get; private set;}

    [Header("検出対象レイヤー"),SerializeField] private LayerMask InteractLayer;

    public Animator Animator{ get; private set; }

    [SerializeField] private Transform _CameraTransform;
    public Transform CameraTransform => _CameraTransform;

    private void Awake()
    {
        //コンポーネントの取得
        CharacterController = GetComponent<CharacterController>();
        PlayerInput = GetComponent<PlayerInput>();
        Animator = GetComponent<Animator>();

        //各クラスの初期化
        Input = new PlayerInputHandle(PlayerInput);
        Move = new PlayerMoveMent(CharacterController,Status);
        StateMachine = new PlayerStateMachine();
        Interact = new PlayerInteract(transform, InteractLayer);
    }

    private void OnEnable()
    {
        //入力を有効化
        Input.EnableInput();
        //インタラクト有効化
        Input.OnInteract += Interact.TryInteract;
    }

    private void OnDisable()
    {
        //入力を無効化
        Input.DisableInput();
        //インタラクト無効化
        Input.OnInteract -= Interact.TryInteract;

    }

    private void Start()
    {
        //ステートの初期化
        StateMachine.ChangeState(new IdleState(this));
    }

    private void Update()
    {
        //if (!GamaManager.Instance.IsPlaying) return;
        //ステートマシンの更新
        StateMachine.Update();
        //重力の処理
        Move.Gravity();
    }


}