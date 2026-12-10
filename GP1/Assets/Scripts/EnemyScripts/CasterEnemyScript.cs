using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

// Script created by: Damian Zuniga
public class CasterEnemy : ShamblerEnemy
{
    [SerializeField] private GameObject cast_projectile_prefab;
    [SerializeField] private Transform position_to_spawn_projectile;

    private void Awake()
    {
        hit_box = null;
    }
    public override void UpdateEnemy()
    {
        SpriteUpdate();
        switch (current_state)
        {
            case (enemy_states.wander_state):
                if (agent_reference.velocity == Vector3.zero)
                {
                    sprite_animation.Play("caster_idle");
                }
                else
                {
                    sprite_animation.Play("caster_walk");
                }
                WanderBehavior();
                break;
            case (enemy_states.chase_state):
                sprite_animation.Play("caster_walk");
                ChaseBehavior();
                break;
            case (enemy_states.attack_state):
                sprite_animation.Play("caster_attack");
                AttackBehavior();
                break;
            case (enemy_states.hurt_state):
                sprite_animation.Play("caster_hurt");
                HurtBehavior();
                break;
            case (enemy_states.death_state):
                sprite_animation.Play("caster_death");
                DeathBehavior();
                break;
            case (enemy_states.cooldown_state):
                sprite_animation.Play("caster_cooldown");
                CoolDownBehavior();
                break;
        }
    }

    public new void AttackBehavior()
    {
        agent_reference.velocity = Vector3.zero;
        OrientTowardsPlayer();
        countdown_timer -= Time.deltaTime;
        if (countdown_timer <= 0)
        {
            // play attack sfx here
            GameObject new_projectile = Instantiate(cast_projectile_prefab, position_to_spawn_projectile.position, Quaternion.identity);
            new_projectile.GetComponent<ProjectileScript>().destination_coords = player_transform_reference.position;
            in_range_to_attack_volume.is_detecting = false;
            TransitionState(enemy_states.cooldown_state, attack_cooldown_time);
        }
    }
}
