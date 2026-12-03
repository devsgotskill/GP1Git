using Unity.VisualScripting;
using UnityEngine;

// Script created by: Damian Zuniga
public class ProjectileScript : MonoBehaviour
{
    [SerializeField] public float lifespan = 10;
    [SerializeField] public float travel_speed = 10;
    [SerializeField] public float fear_damage = 0.5f;
    public Vector3 destination_coords;
    private Vector3 movement_vector;

    private bool _toRemove;

    private void Start()
    {

        GameManager.Instance.AddProjectile(this);

        _toRemove = false;

        movement_vector = (destination_coords - transform.position).normalized * travel_speed;
    }

    public void UpdateProjectile()
    {
        lifespan -= Time.deltaTime;
        transform.position += movement_vector * Time.deltaTime;
        if (lifespan <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Added by the unimpeachable, god lord of programming, Pierre FREDERICK Martin
            FearManager.Instance.IncreaseFearByAmount(fear_damage);
        }

        _toRemove = true;
    }

    public bool IsDead()
    {
        return _toRemove;
    }
}
