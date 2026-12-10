using UnityEngine;

public class KeyCard : MonoBehaviour
{
    public bool keycard_acquired;

    [SerializeField] private GameObject keycard_object;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            keycard_acquired = true;
            gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        keycard_acquired = false;
    }
    private void Update()
    {
        transform.Rotate(Vector3.forward, 100 * Time.deltaTime);
    }
}
