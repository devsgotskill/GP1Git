using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

// Script created by: Damian Zuniga with a little help from devs :D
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

    [SerializeField] protected Animator sprite_animation;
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

    // Audio Stuff
    [Header("Random Wandering Sounds")]
    [SerializeField] private AudioSource[] randomSounds;
    [SerializeField] private float minRandomSoundDelay = 4f;
    [SerializeField] private float maxRandomSoundDelay = 30f;

    [Header("Chase Sounds")]
    [SerializeField] private AudioSource[] chaseSounds;

    [Header("State Sounds")]
    [SerializeField] private AudioSource attackSound;
    [SerializeField] private AudioSource hurtSound;
    [SerializeField] private AudioSource deathSound;
    [SerializeField] private bool hasPlayedChaseSound = false;

    private AudioSource lastRandomSound;
    private AudioSource lastChaseSound;

    private AudioSource activeRandomSound;
    private AudioSource activeChaseSound;

    private Coroutine randomSoundCoroutine;
    private Coroutine chaseSoundCoroutine;

    private bool IsChaseSoundPlaying()
    {
        return activeChaseSound != null && activeChaseSound.isPlaying;
    }

    private void Start()
    {
        player_transform_reference = GameObject.FindWithTag("Player").transform;
        angle_to_player = GetComponent<AngleSpriteToPlayer>();

        randomSoundCoroutine = StartCoroutine(RandomSoundLoop());
    }

    // Audio System
    private IEnumerator RandomSoundLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minRandomSoundDelay, maxRandomSoundDelay));

            if (current_state != enemy_states.wander_state)
                continue;

            if (IsChaseSoundPlaying())
                continue;

            if (activeRandomSound != null && activeRandomSound.isPlaying)
                continue;

            AudioSource selectedSound = GetRandomSound(randomSounds, lastRandomSound);

            if (selectedSound == null)
                continue;

            lastRandomSound = selectedSound;
            activeRandomSound = selectedSound;

            selectedSound.Play();

            yield return new WaitWhile(() => selectedSound != null && selectedSound.isPlaying);

            if (activeRandomSound == selectedSound)
                activeRandomSound = null;
        }
    }

    private void PlayChaseSound()
    {
        if (hasPlayedChaseSound)
            return;

        AudioSource selectedSound = GetRandomSound(chaseSounds, lastChaseSound);

        if (selectedSound == null)
            return;

        hasPlayedChaseSound = true;

        lastChaseSound = selectedSound;
        activeChaseSound = selectedSound;

        if (activeRandomSound != null)
        {
            activeRandomSound.Stop();
            activeRandomSound = null;
        }

        StopStateSounds();

        selectedSound.Play();

        chaseSoundCoroutine = StartCoroutine(WaitForChaseSound());
    }

    private IEnumerator WaitForChaseSound()
    {
        yield return new WaitWhile(() => activeChaseSound != null && activeChaseSound.isPlaying);

        activeChaseSound = null;
        chaseSoundCoroutine = null;
    }

    private AudioSource GetRandomSound(AudioSource[] sounds, AudioSource lastSound)
    {
        if (sounds == null || sounds.Length == 0)
            return null;

        List<AudioSource> availableSounds = new List<AudioSource>();

        foreach (AudioSource source in sounds)
        {
            if (source != null && source.clip != null)
                availableSounds.Add(source);
        }

        if (availableSounds.Count == 0)
            return null;

        if (availableSounds.Count > 1)
            availableSounds.Remove(lastSound);

        return availableSounds[Random.Range(0, availableSounds.Count)];
    }

    private void StopStateSounds()
    {
        if (attackSound != null)
            attackSound.Stop();

        if (hurtSound != null)
            hurtSound.Stop();

        if (deathSound != null)
            deathSound.Stop();
    }

    private void StopLoopSounds()
    {
        if (activeRandomSound != null)
        {
            activeRandomSound.Stop();
            activeRandomSound = null;
        }

        if (activeChaseSound != null)
        {
            activeChaseSound.Stop();
            activeChaseSound = null;
        }

        if (chaseSoundCoroutine != null)
        {
            StopCoroutine(chaseSoundCoroutine);
            chaseSoundCoroutine = null;
        }
    }

    private void PlayStateSound(AudioSource source)
    {
        if (IsChaseSoundPlaying())
            return;

        if (source != null && source.clip != null)
            source.Play();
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

    public virtual void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("YEOWCH");
    }

    public void OrientTowardsPlayer()
    {
        Vector3 look_towards_player = (player_transform_reference.position - transform.position).normalized;
        look_towards_player.y = 0;

        if (look_towards_player.sqrMagnitude > .01f)
        {
            Quaternion rotation = Quaternion.LookRotation(look_towards_player);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 1);
        }
    }

    public virtual void UpdateEnemy() { }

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
            if (next_position.z != 0)
            {
                agent_reference.SetDestination(next_position);
                transform.LookAt(next_position); // WEIRD FUCKASS BEHAVIOR
                countdown_timer = wander_time;
            }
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

    private static Vector3 SetWanderDestination(Vector3 origin, float distance, int layermask)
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
            if (in_range_to_attack_volume.is_detecting)
            {
                TransitionState(enemy_states.attack_state, attack_time);
            }
            else
            {
                in_range_to_attack_volume.is_detecting = false;
                TransitionState(enemy_states.chase_state, chase_time);
            }
        }
    }

    protected void TransitionState(enemy_states new_state, float set_time)
    {
        if (current_state == new_state)
            return;

        StopLoopSounds();

        previous_state = current_state;
        countdown_timer = set_time;
        current_state = new_state;

        switch (new_state)
        {
            case enemy_states.chase_state:
                PlayChaseSound();
                break;

            case enemy_states.attack_state:
                PlayStateSound(attackSound);
                break;

            case enemy_states.hurt_state:
                PlayStateSound(hurtSound);
                break;

            case enemy_states.death_state:
                PlayStateSound(deathSound);
                break;
        }

        Debug.Log(current_state.ToString());
    }
}
