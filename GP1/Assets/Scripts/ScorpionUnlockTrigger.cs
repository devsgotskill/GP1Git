using UnityEngine;

public class ScorpionUnlockTrigger : MonoBehaviour
{
    [SerializeField] private GameObject _scorpionAcquiredText;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            _scorpionAcquiredText.gameObject.SetActive(true);
            player.UnlockScorpion();
            Destroy(gameObject);
        }
    }
}