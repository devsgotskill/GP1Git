using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

// Script created by: Damian Zuniga
public class ShamblerEnemy : EnemyBase
{
    [SerializeField] private DetectionVolume player_detection_volume;
    [SerializeField] protected DetectionVolume in_range_to_attack_volume;
    [SerializeField] protected EnemyHitBox hit_box;
    [SerializeField] protected float chase_time = 5;
    [SerializeField] protected float attack_time = 0.5f;
    [SerializeField] protected float hurt_time = 0.5f;

    // THIS CODE WILL HAVE TO GET MOVED TO ENTITY BASE, BUT FOR TESTING PURPOSES I AM PLACING IT HERE
    private Animator sprite_animation;
    private AngleSpriteToPlayer angle_to_player;
    [SerializeField] protected float death_anim_time = 1;
    private bool is_dead = false;
    //GRAHHH

    private void Awake()
    {
        hit_box.enabled = false;
        hit_box.GetComponent<EnemyHitBox>().Initialise(attack_damage);

        // ONCE AGAIN, THIS'LL APPLY TO EVERY ENEMY EVENTUALLY, JUST TESTING HERE FOR NOW
        sprite_animation = GetComponentInChildren<Animator>();
        angle_to_player = GetComponent<AngleSpriteToPlayer>();
        // GRAHHHHHHH
    }

    public void IdleBehavior()
    {
        sprite_animation.Play("imp_idle");
        if (player_detection_volume.is_detecting) // switch to chase
        {
            agent_reference.isStopped = false;
            countdown_timer = chase_time;
            Debug.Log("Entering Chase State");
            current_state = enemy_states.chase_state;
        }

        if (in_range_to_attack_volume.is_detecting) // switch to attack
        {
            countdown_timer = attack_time;
            Debug.Log("Entering Attack State");
            //sprite_animation.Play("imp_attack");
            current_state = enemy_states.attack_state;
        }
    }

    public void ChaseBehavior()
    {
        OrientTowardsPlayer();
        sprite_animation.Play("imp_idle");
        agent_reference.destination = player_transform_reference.position;
        agent_reference.speed = movement_speed;

        countdown_timer -= Time.deltaTime;
        if (countdown_timer <= 0) // switch to idle
        {
            agent_reference.isStopped = true;
            player_detection_volume.is_detecting = false;
            countdown_timer = chase_time;
            Debug.Log("Entering Idle State");
            current_state = enemy_states.idle_state;
        }

        if (in_range_to_attack_volume.is_detecting) // switch to attack
        {
            countdown_timer = attack_time;
            Debug.Log("Entering Attack State");
            //sprite_animation.Play("imp_attack");
            current_state = enemy_states.attack_state;
        }
    }

    public void AttackBehavior()
    { // perchance add a way to speed up the enemy while its attacking needs to get added
        sprite_animation.Play("imp_attack");
        agent_reference.destination = in_range_to_attack_volume.point_of_collision;
        countdown_timer -= Time.deltaTime;
        hit_box.enabled = true;

        if (countdown_timer <= 0) // switch to chase
        {
            in_range_to_attack_volume.is_detecting = false;
            hit_box.enabled = false;
            countdown_timer = chase_time;
            Debug.Log("Entering Chase State");
            //sprite_animation.Play("imp_idle");
            current_state = enemy_states.chase_state;
        }
    }

    public void HurtBehavior()
    {
        sprite_animation.Play("imp_hurt");
        agent_reference.isStopped = true;
        countdown_timer -= Time.deltaTime;
        if (countdown_timer <= 0) // switch to chase
        {
            agent_reference.isStopped = false;
            countdown_timer = chase_time;
            Debug.Log("Entering Chase State");
            current_state = enemy_states.chase_state;
        }
    }

    public void DeathBehavior()
    {
        sprite_animation.Play("imp_death");
        countdown_timer -= Time.deltaTime;
        if (countdown_timer <= 0)
        {
            is_dead = true;
        }
    }

    public override void TakeDamage(int damage)
    {
        if (health <= 0)
        {
            agent_reference.isStopped = true;
            countdown_timer = death_anim_time;
            current_state = enemy_states.death_state;
        }

        if (current_state != enemy_states.hurt_state)
        { // ensures that you can't spam fire to kill the enemy while it's already being hurt
            base.TakeDamage(damage);
        }

        if (current_state == enemy_states.chase_state || current_state == enemy_states.idle_state)
        { // sets us into the hurt state (shit like animation or whatever) if it makes sense
            countdown_timer = hurt_time;
            Debug.Log("Entering Hurt State");
            current_state = enemy_states.hurt_state;
        }
    }

    public override bool IsDead()
    {
        return is_dead;
    }

    public override void UpdateEnemy()
    {
        // MORE ANIMATION STUFF TO BE MOVED, GRAHHHH
        sprite_animation.SetFloat("sprite_rotation", angle_to_player.last_index);
        //GRAHHHHH
        // Any animations we call will have the correct index associated with them
        switch (current_state)
        {
            case (enemy_states.idle_state):
                IdleBehavior();
                break;
            case (enemy_states.chase_state):
                ChaseBehavior();
                break;
            case (enemy_states.attack_state):
                AttackBehavior();
                break;
            case (enemy_states.hurt_state):
                HurtBehavior();
                break;
            case (enemy_states.death_state):
                DeathBehavior();
                break;
        }
    }
}
