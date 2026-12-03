using UnityEngine;
// Script added by Damian Zuniga, MASSIVE credit to @SpawnCampGames on YouTube for the logic!
public class AngleSpriteToPlayer : MonoBehaviour
{
    private Transform player_transform;
    private Vector3 target_position;
    private Vector3 target_direction;
    private float angle;
    public int last_index;
    public bool needs_to_be_flipped;

    private SpriteRenderer sprite_renderer;

    private void Awake()
    {
        player_transform = GameObject.FindWithTag("Player").transform;
        sprite_renderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        // Position and Direction
        target_position = new Vector3(player_transform.position.x, transform.position.y, player_transform.position.z);
        target_direction = target_position - transform.position;

        // Angle
        angle = Vector3.SignedAngle(target_direction, transform.forward, Vector3.up);

        //flipping sprites
        Vector3 temp_scale = Vector3.one;
        if (angle > 0)
        {
            temp_scale.x *= -1f;
        }

        last_index = GetIndex(angle);

        //Sprite stuff
        if (needs_to_be_flipped)
        {
            sprite_renderer.transform.localScale = temp_scale;
        }
    }

    private int GetIndex(float angle)
    {
        //front
        if (angle > -22.5f && angle < 22.6f) return 0;
        if (angle >= 22.3f && angle < 67.5f) return 7;
        if (angle >= -67.5f && angle < 112.5f) return 6;
        if (angle >= 112.5f && angle < 157.5f) return 5;

        //back
        if (angle <= -157.5 || angle >= 157.5f) return 4;
        if (angle >= -157.4f && angle < -112.5f) return 3;
        if (angle >= -112.5f && angle < -67.5f) return 2;
        if (angle >= -67.5f && angle <= -22.5f) return 1;

        return last_index;
    }
}
