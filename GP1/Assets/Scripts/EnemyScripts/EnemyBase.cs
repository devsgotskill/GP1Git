using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

// Script created by: Damian Zuniga
public class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected float movement_speed;
    [SerializeField] protected int health;
    [SerializeField] protected int attack_damage;
    [SerializeField] private float inflict_fear;
    private Vector3 speed_before_pause;
    [SerializeField] protected NavMeshAgent agent_reference;
    protected Transform player_transform_reference;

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
    [SerializeField ]protected Animator sprite_animation;
    protected AngleSpriteToPlayer angle_to_player;
    protected float countdown_timer;
    protected bool is_dead = false;

    private void Start()
    {
        player_transform_reference = GameObject.FindWithTag("Player").transform;
        angle_to_player = GetComponent<AngleSpriteToPlayer>();
    }

    // Pierre - Code for adding enemies to the GameManager so they can be updated only within the PlayingState
    private void OnEnable()
    {
        Register();
    }

    public void EnableEnemyNavMeshAgent()
    {
        agent_reference.isStopped = false;
        sprite_animation.speed = 1;
        agent_reference.velocity = speed_before_pause;
    }

    public async Task DisableEnemyNavMeshAgent()
    {
        agent_reference.isStopped = true;
        sprite_animation.speed = 0;
        speed_before_pause = agent_reference.velocity;
        agent_reference.velocity = Vector3.zero;
    }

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
    // End of Registration Code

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

    public virtual void UpdateEnemy() {}

    protected void SpriteUpdate()
    {
        sprite_animation.SetFloat("sprite_rotation", angle_to_player.last_index);
    }

    public virtual bool IsDead()
    {
        return is_dead;
    }
}
