using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

// Script created by: Damian Zuniga
public class ShamblerEnemy : EnemyBase
{
    [SerializeField] protected EnemyHitBox hit_box;

    private void Awake()
    {
        hit_box.enabled = false;
    }

    public void ChaseBehavior()
    {
        if (previous_state == enemy_states.idle_state)
        {
            soundbox.PlayOneShot(monster_sounds[0]);
        }
        OrientTowardsPlayer();
        agent_reference.destination = player_transform_reference.position;
        agent_reference.speed = movement_speed;

        countdown_timer -= Time.deltaTime;
        if (countdown_timer <= 0) // switch to idle
        {
            player_detection_volume.is_detecting = false;
            TransitionState(enemy_states.wander_state, chase_time);
        }

        if (in_range_to_attack_volume.is_detecting) // switch to attack
        {
            TransitionState(enemy_states.attack_state, attack_time);
        }
    }

    public void AttackBehavior()
    {
        // Play oneshot attack sound here
        agent_reference.destination = in_range_to_attack_volume.point_of_collision;
        agent_reference.speed = movement_speed * 2;
        countdown_timer -= Time.deltaTime;
        hit_box.enabled = true;

        if (countdown_timer <= 0) // new funky bullshit added below
        {
            hit_box.enabled = false;
            TransitionState(enemy_states.cooldown_state, attack_cooldown_time);
        }
    }

    public void HurtBehavior()
    {
        // play oneshot hurt sfx
        agent_reference.isStopped = true;
        countdown_timer -= Time.deltaTime;
        if (countdown_timer <= 0) // switch to chase
        {
            agent_reference.isStopped = false;
            TransitionState(enemy_states.chase_state, chase_time);
        }
    }

    public void DeathBehavior()
    {
        // play oneshot death sfx
        agent_reference.velocity = Vector3.zero;
        agent_reference.isStopped = true;
        countdown_timer -= Time.deltaTime;
        if (countdown_timer <= 0)
        {
            is_dead = true;
        }
    }

    public override void TakeDamage(int damage)
    {
        if (health <= 0) // bleh
        {
            agent_reference.isStopped = true;
            TransitionState(enemy_states.death_state, death_anim_time);
        }

        if (current_state != enemy_states.hurt_state)
        { // ensures that you can't spam fire to kill the enemy while it's already being hurt
            base.TakeDamage(damage);
        }

        if (current_state == enemy_states.chase_state || current_state == enemy_states.wander_state)
        { // sets us into the hurt state (shit like animation or whatever) if it makes sense
            TransitionState(enemy_states.hurt_state, hurt_time);
        }
    }

    public override void UpdateEnemy()
    {
        SpriteUpdate();
        switch (current_state)
        {
            case (enemy_states.wander_state):
                if (agent_reference.velocity == Vector3.zero)
                {
                    sprite_animation.Play("imp_idle");
                }
                else
                {
                    sprite_animation.Play("imp_walk");
                }
                WanderBehavior();
                break;
            case (enemy_states.chase_state):
                sprite_animation.Play("imp_walk");
                ChaseBehavior();
                break;
            case (enemy_states.attack_state):
                sprite_animation.Play("imp_attack");
                AttackBehavior();
                break;
            case (enemy_states.hurt_state):
                sprite_animation.Play("imp_hurt");
                HurtBehavior();
                break;
            case (enemy_states.death_state):
                sprite_animation.Play("imp_death");
                DeathBehavior();
                break;
            case (enemy_states.cooldown_state):
                sprite_animation.Play("imp_idle");
                CoolDownBehavior();
                break;
        }
    }
}
