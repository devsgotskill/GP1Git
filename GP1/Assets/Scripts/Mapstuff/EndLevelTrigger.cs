using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndLevelTrigger : MonoBehaviour
{
    [SerializeField] private Door door;
    [SerializeField] private GameObject triggerbox;
    [SerializeField] private float timer;
    [SerializeField] private float orginal_door_pos;
    [SerializeField] private Player player;

    public void MoveDoorUP()
    {
        if (door.door_touched == false)
        {
            Vector3 move_pos_down = new Vector3(door.transform.position.x, orginal_door_pos, door.transform.position.z);

            door.transform.position = Vector3.MoveTowards(door.transform.position, move_pos_down, door.move_speed * Time.deltaTime);  
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") )
        {
            door.door_touched = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        timer -= Time.deltaTime;

        if (timer <= 0 && other.CompareTag("Player")) { 
            player.SavePlayerData();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); 
        }
    }
}