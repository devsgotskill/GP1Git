using UnityEngine;
using UnityEngine.UIElements;

public class SupplyPickup : MonoBehaviour
{

    private void Update()
    {
        transform.Rotate(Vector3.forward, 100 * Time.deltaTime);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Player>().AddBattery();
            other.gameObject.GetComponent<Player>().AddAmmo();
            this.gameObject.SetActive(false);
        }
    }
}
