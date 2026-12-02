using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

// Script created by: Damian Zuniga
public class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected NavMeshAgent agent_reference;
    [SerializeField] protected Transform player_transform_reference; // Edit this so that it is just something the enemy automatically grabs reference to in the awake function
    [SerializeField] protected float movement_speed;
    [SerializeField] protected int health;
    [SerializeField] protected int attack_damage;
    [SerializeField] private float inflict_fear;
    private Vector3 speed_before_pause;

    protected enum enemy_states
    {
        idle_state = 0,
        chase_state = 1,
        attack_state = 2,
        hurt_state = 3,
        wander_state = 4,
        death_state = 5,
    }

    protected enemy_states current_state = enemy_states.idle_state;
    protected float countdown_timer;

    // Pierre - Code for adding enemies to the GameManager so they can be updated only within the PlayinState

    private void OnEnable()
    {
        Register();
    }
    
    // Pierre - DAMIAN IF U CAN GET THEM OFF THE ROLLER SKATES THAT WOULD BE TIGHT THANKS
    //
    public void EnableEnemyNavMeshAgent()
    {
        agent_reference.isStopped = false;
        agent_reference.velocity = speed_before_pause;
    }

    public void DisableEnemyNavMeshAgent()
    {
        agent_reference.isStopped = true;
        speed_before_pause = agent_reference.velocity;
        agent_reference.velocity = Vector3.zero; // SHOULD BE A HOTFIX FOR THE ROLLERBLADES GRAHHHB - DZ
    }
    //
    // END OF ROLLER SKATING CODE

    private IEnumerator RetryRegistration()
    {
        yield return null;
        if (GameManager.Instance != null)
            GameManager.Instance.AddEnemy(this);
    }

    private void Register()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddEnemy(this);
        }
        else
        {
            StartCoroutine(RetryRegistration());
        }
    }

    // End of self registration code

    public virtual void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("YEOWCH"); // Pierre: test line added just to make sure enemy is hit by raycast from weapon
    }

    public void OrientTowardsPlayer()
    {
        Vector3 look_towards_player = (player_transform_reference.position - transform.position).normalized;
        look_towards_player.y = 0;

        if (look_towards_player.sqrMagnitude > .01f) // hotfix for "the look rotation viewing vector is 0"
        {
            Quaternion rotation = Quaternion.LookRotation(look_towards_player);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 1);
        }
    }

    // Add a detect knockback function that log's the player's position at the time of attack and applies that to the enemy...perchance

    public virtual void UpdateEnemy() { }

    public virtual bool IsDead()
    {
        if (health <= 0)
        {
            return true;
        }
        return false;
    }
}
