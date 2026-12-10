using UnityEngine;

// Script created by: Damian Zuniga
// devs here, had to rework this one a teeeny tiny bit! Sorry!
public class EnemyHitBox : MonoBehaviour
{
    [SerializeField] private int damage_amount;
    public void Initialise(int the_damage_amount)
    {
        damage_amount = the_damage_amount;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();

            if (player != null)
            {
                player.TakeDamage(damage_amount, transform.position);
            }
        }
    }
}
