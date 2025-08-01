using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapScript : MonoBehaviour
{
    public GameObject player;
    public bool isGrounded = false;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isGrounded)
        {
            Debug.Log("Player is touching the ground or object.");
            // You can perform additional logic here if needed
        }
    }

    // This method is called when the player touches a GameObject
    void OnCollisionEnter2D(Collision2D collision)
    {

        Debug.Log(collision);
        if (collision.gameObject == player)
        {
            isGrounded = true;  // Player is touching the object
            Debug.Log("Player has touched the object!");
        }
    }

    // This method is called when the player leaves the contact with GameObject
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject == player)
        {
            isGrounded = false;  // Player is no longer touching the object
            Debug.Log("Player has stopped touching the object.");
        }
    }
}
