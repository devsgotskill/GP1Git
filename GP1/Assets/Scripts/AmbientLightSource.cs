using UnityEngine;

public class AmbientLightSource : MonoBehaviour
{
    [SerializeField] private SphereCollider _lightSourceBounds;
    [SerializeField] private float _fearReductionOverTime = 50.0f;

    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            FearManager.Instance.DecreaseFearOverTime(_fearReductionOverTime);
        }
    }
}
