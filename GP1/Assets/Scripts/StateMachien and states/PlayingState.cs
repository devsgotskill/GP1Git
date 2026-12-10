using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayingState : State
{
    private PlayerInputActions _inputActions;
    [SerializeField] private Door door;
    [SerializeField] private EndLevelTrigger end_level_trigger;
    private List<EnemyBase> _enemies = new List<EnemyBase>();
    private List<ProjectileScript> _projectiles = new List<ProjectileScript>();
    private List<SlidingAutoDoor> _autoDoors = new List<SlidingAutoDoor>();
    [SerializeField] private Player _player;
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private Look _look;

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

    public void AddProjectile(ProjectileScript projectile)
    {
        _projectiles.Add(projectile);
    }

    public void AddEnemy(EnemyBase enemy)
    {
        _enemies.Add(enemy);
    }

    public void AddAutoDoor(SlidingAutoDoor autoDoor)
    {
        _autoDoors.Add(autoDoor);
    }


    public override void UpdateState()
    {
        base.UpdateState();

        _player.UpdatePlayer();
        _playerMovement.UpdatePlayerMovement();

        foreach (var autoDoor  in _autoDoors)
            autoDoor.UpdateAutoDoor();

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

        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            if (_projectiles[i].IsDead())
            {
                GameObject projectileToDestroy = _projectiles[i].gameObject;
                _projectiles.Remove(_projectiles[i]);
                Destroy(projectileToDestroy);
            }
            else
            {
                _projectiles[i].UpdateProjectile();
            }
        }

        if (_inputActions.Player.Pause.WasPressedThisFrame())
        {
            Debug.Log("Pausing game");
            GameManager.Instance.SwitchState<PauseState>();
        }

        door.MoveDoorDown();
        end_level_trigger.MoveDoorUP();

        _look.UpdateLook();

        // Player, enemies, etc will be updated through here later on,
        // along with the input necessary to change to other states such
        // as paused, settings, main menu etc.
    }
}
