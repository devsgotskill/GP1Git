using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(Vector3.forward, 100 * Time.deltaTime);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Player>().AddHealth();
            Debug.Log("Health pickup added");
            this.gameObject.SetActive(false);
        }
    }
}
