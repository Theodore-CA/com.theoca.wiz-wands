using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    public GameObject player;       // Reference to the player object
    public Transform holdPos;       // Reference to the position where the object will be held
    public Camera cam;              // Reference to the player camera
    public GameObject heldObj;      // The object currently being held
    public Rigidbody heldObjRb;     // The Rigidbody of the held object
    public bool canDrop = true;     // Whether the held object can be dropped
    public int LayerNumber;         // Layer number for the holdLayer
    public float pickUpRange = 5f;  // Maximum range to pick up objects

    /// <summary>
    /// Initialize the LayerNumber to the "holdLayer" layer.
    /// </summary>
    void Start()
    {
        LayerNumber = LayerMask.NameToLayer("holdLayer");
    }

    /// <summary>
    /// Handles picking up and dropping objects based on player input.
    /// Moves the held object to follow the hold position.
    /// </summary>
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            if(heldObj == null)
            {
                RaycastHit hit;
                if(Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, pickUpRange))
                {
                    if(hit.transform.gameObject.tag == "canPickup")
                    {
                        PickUpObject(hit.transform.gameObject);
                    }
                }
            }
            else 
            {
                if(canDrop == true)
                {
                    DropObject();
                }
                
            }
        }
        if(heldObj != null)
        {
            MoveObject();
        }
    }

    /// <summary>
    /// Picks up the specified object if it has a Rigidbody.
    /// </summary>
    /// <param name="pickUpObj">The object to pick up.</param>
    void PickUpObject(GameObject pickUpObj)
    {
        if (pickUpObj.GetComponent<Rigidbody>()) 
        {
            heldObj = pickUpObj;                              //assign heldObj to the object that was hit by the raycast
            heldObjRb = pickUpObj.GetComponent<Rigidbody>();  //assign Rigidbody
            heldObjRb.isKinematic = true;
            heldObj.transform.rotation = holdPos.rotation;
            heldObj.transform.position = holdPos.position;
            heldObjRb.transform.parent = holdPos.transform;   //parent object to holdposition
            heldObj.layer = LayerNumber;                      //change the object layer to the holdLayer

            //make sure object doesnt collide with player
            Physics.IgnoreCollision(heldObj.GetComponent<Collider>(), player.GetComponent<Collider>(), true);
        }
    }

    /// <summary>
    /// Drops the currently held object.
    /// </summary>
    void DropObject()
    {
        //re-enable collision with player
        Physics.IgnoreCollision(heldObj.GetComponent<Collider>(), player.GetComponent<Collider>(), false);
        heldObj.layer = 0; 
        heldObjRb.isKinematic = false;
        heldObj.transform.parent = null; 
        heldObj = null; 
    }

    /// <summary>
    /// Moves the held object to follow the hold position.
    /// </summary>
    void MoveObject()
    {
        //keep object position the same as the holdPosition position
        heldObj.transform.position = holdPos.transform.position;
    }
}
