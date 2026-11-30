using System.Runtime.CompilerServices;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private GameObject door;
    [SerializeField] private KeyCard keycard;

    [HideInInspector] public float move_speed = 1;
    [HideInInspector] public bool door_touched = false;

    [Header("Modify")]
    [SerializeField] private float new_pos;

    //Playing state function
    public void MoveDoorUp()
    {
        if (door_touched == true)
        { 
           Vector3 move_pos = new Vector3(door.transform.position.x, new_pos, door.transform.position.z);

           door.transform.position = Vector3.MoveTowards(door.transform.position, move_pos, move_speed * Time.deltaTime);
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == 6 && keycard.GetComponent<KeyCard>().keycard_acquired == true)
        {
            door_touched = true;
        }
    }
}
