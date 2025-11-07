using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour {

    public float speed = 10.0f;
    private float translation;
    private float straffe;

    private Animator anim; // Declare a variable for the Animator component

    // Use this for initialization
    void Start () {
        // Get the Animator component from the character model.
        // If the Animator is on a child object, use GetComponentInChildren<Animator>().
        anim = GetComponent<Animator>(); 
        // turn off the cursor
        Cursor.lockState = CursorLockMode.Locked;        
    }
    
    // Update is called once per frame
    void Update () {
        // Get the user's input
        translation = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        straffe = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        
        Vector3 movement = new Vector3(straffe, 0, translation);
        transform.Translate(movement);

        // Check if the character is moving
        bool isMoving = (translation != 0 || straffe != 0);

        // Update the "IsWalking" parameter in the Animator
        anim.SetBool("IsWalking", isMoving);

        if (Input.GetKeyDown("escape")) {
            // turn on the cursor
            Cursor.lockState = CursorLockMode.None;
        }
    }
}