using UnityEngine;

public class ScorpionUnlockTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.UnlockScorpion();
            Destroy(gameObject);
        }
    }
}