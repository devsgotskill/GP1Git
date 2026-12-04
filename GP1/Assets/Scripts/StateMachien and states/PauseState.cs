using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class PauseState : State
{
    private PlayerInputActions _inputActions;
    [SerializeField] private GameObject _pauseText;

    private void Awake()
    {
        _inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        _inputActions.Player.Enable();
    }
    private void OnDisable()
    {
        _inputActions.Player.Disable();
    }

    public override void EnterState()
    {
        _pauseText.SetActive(true);
    }

    public override void ExitState()
    {
        _pauseText.SetActive(false);
    }


    public override void UpdateState()
    {
        base.UpdateState();

        if (_inputActions.Player.Pause.WasPressedThisFrame())
        {
            GameManager.Instance.SwitchState<PlayingState>();
        }
    }
}
