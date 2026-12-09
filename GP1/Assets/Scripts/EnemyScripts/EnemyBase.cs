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
        cooldown_state = 6,
    }

    protected enemy_states current_state = enemy_states.wander_state;
    protected enemy_states previous_state;
    [SerializeField ]protected Animator sprite_animation;
    protected AngleSpriteToPlayer angle_to_player;
    protected float countdown_timer;
    [SerializeField] protected float chase_time;
    [SerializeField] protected float attack_cooldown_time;
    [SerializeField] protected float attack_time = 0.5f;
    [SerializeField] protected float hurt_time = 0.5f;
    [SerializeField] protected float death_anim_time = 1;
    protected bool is_dead = false;

    // Wander Stuff
    [SerializeField] private float wander_time;
    [SerializeField] private float wander_radius;
    [SerializeField] protected DetectionVolume player_detection_volume;
    [SerializeField] protected DetectionVolume in_range_to_attack_volume;

    // Sound Stuff
    [SerializeField] protected AudioSource soundbox;
    [SerializeField] protected AudioClip[] monster_sounds;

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

    public virtual void UpdateEnemy() {}

    protected void SpriteUpdate()
    {
        sprite_animation.SetFloat("sprite_rotation", angle_to_player.last_index);
    }

    public virtual bool IsDead()
    {
        return is_dead;
    }

    protected void WanderBehavior()
    {
        agent_reference.speed = movement_speed;
        countdown_timer -= Time.deltaTime;

        if (countdown_timer <= 0)
        {
            Vector3 next_position = SetWanderDestination(transform.position, wander_radius, -1);
            agent_reference.SetDestination(next_position);
            transform.LookAt(next_position); // WEIRD ONE IN A MINION ERROR HAPPENS HERE, TRY AND REPRODUCE LATER
            countdown_timer = wander_time;
        }

        if (player_detection_volume.is_detecting)
        {
            TransitionState(enemy_states.chase_state, chase_time);
        }

        if (in_range_to_attack_volume.is_detecting)
        {
            TransitionState(enemy_states.attack_state, attack_time);
        }
    }

    private static Vector3 SetWanderDestination(Vector3 origin, float distance, int layermask) // Needs a fuckton of refinement, but a good start for now!
    {
        Vector3 random_direction = UnityEngine.Random.insideUnitSphere * distance;
        random_direction += origin;
        NavMeshHit nav_hit;

        NavMesh.SamplePosition(random_direction, out nav_hit, distance, layermask);

        return nav_hit.position;
    }

    protected void CoolDownBehavior()
    {
        countdown_timer -= Time.deltaTime;
        agent_reference.velocity = Vector3.zero;
        if (countdown_timer <= 0)
        {
            in_range_to_attack_volume.is_detecting = false;
            TransitionState(enemy_states.chase_state, chase_time);
        }
    }

    protected void TransitionState(enemy_states new_state, float set_time)
    {
        previous_state = current_state;
        countdown_timer = set_time;
        current_state = new_state;
        Debug.Log(current_state.ToString());
    }
}
