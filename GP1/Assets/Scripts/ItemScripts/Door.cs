using System.Runtime.CompilerServices;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private GameObject door;
    [SerializeField] private KeyCard keycard;

     public float move_speed;
     public bool door_touched;

    [Header("Modify")]
    [SerializeField] private float new_pos;



    //Playing state function
    public void MoveDoorDown()
    {
        if (door_touched == true)
        { 
           Vector3 move_pos = new Vector3(door.transform.position.x, new_pos, door.transform.position.z);

           door.transform.position = Vector3.MoveTowards(door.transform.position, move_pos, move_speed * Time.deltaTime);
        }

    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && keycard.GetComponent<KeyCard>().keycard_acquired == true)
        {
            door_touched = true;
        }
    }

    private void Start()
    {
        door_touched = false;
    }
}