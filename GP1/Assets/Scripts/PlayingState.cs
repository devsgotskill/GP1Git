using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayingState : State
{
    private PlayerInputActions _inputActions;
    [SerializeField] private Door door;
    [SerializeField] private EndLevelTrigger end_level_trigger;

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
        foreach (var enemy in _enemies)
        {
            enemy.EnableEnemyNavMeshAgent();
        }
    }

    public override void ExitState()
    {
        foreach (var enemy in _enemies)
        {
            enemy.DisableEnemyNavMeshAgent();
        }
    }

    private List<EnemyBase> _enemies = new List<EnemyBase>();

    [SerializeField] private Player _player;

    public void AddEnemy(EnemyBase enemy)
    {
        _enemies.Add(enemy);
    }


    public override void UpdateState()
    {
        base.UpdateState();

        _player.UpdatePlayer();

        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            if (_enemies[i].IsDead())
            {
                GameObject enemyToDestroy = _enemies[i].gameObject;
                _enemies.Remove(_enemies[i]);
                Destroy(enemyToDestroy);
            }
            else
            {
                _enemies[i].UpdateEnemy();
            }
        }

        if (_inputActions.Player.Pause.WasPressedThisFrame())
        {
            Debug.Log("Pausing game");
            GameManager.Instance.SwitchState<PauseState>();
        }
        

        // TODO - refactor
        door.MoveDoorUp();
        end_level_trigger.MoveDoorDown();

        // Player, enemies, etc will be updated through here later on,
        // along with the input necessary to change to other states such
        // as paused, settings, main menu etc.
    }
}
