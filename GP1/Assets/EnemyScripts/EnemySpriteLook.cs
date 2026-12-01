using UnityEngine;
// Script added by Damian Zuniga, MASSIVE credit to @SpawnCampGames on YouTube for the logic!
public class EnemySpriteLook : MonoBehaviour
{
    private Transform target_to_look_at;

    private void Awake()
    {
        target_to_look_at = GameObject.FindWithTag("Player").transform;
    }

    private void Update()
    {
        Vector3 target_with_locked_y = target_to_look_at.position;
        target_with_locked_y.y = transform.position.y;
        transform.LookAt(target_with_locked_y);
    }
}
