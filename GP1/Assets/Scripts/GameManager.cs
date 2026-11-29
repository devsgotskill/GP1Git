using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;


public class GameManager : StateMachine
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void AddEnemy(EnemyBase enemy)
    {
        PlayingState playingState = (PlayingState)GetState<PlayingState>();
        playingState.AddEnemy(enemy);
    }

    void Start()
    {
        SwitchState<PlayingState>();
    }

    void Update()
    {
        UpdateStateMachine();
    }
}
