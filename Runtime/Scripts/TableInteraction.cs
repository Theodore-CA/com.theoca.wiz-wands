using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TableInteraction : MonoBehaviour
{
    public Pickup pickupScript;             // Pickup script on eligible objects
    public Camera cam;                      // Player camera for raycasting
    public float interactRange = 2f;        // Max distance to interact
    RaycastHit hit;                         // Raycast hit info
    public GameObject StaffWindowPrefab;    // Prefab for staff interaction menu
    public GameObject WandWindowPrefab;     // Prefab for wand interaction menu
    private GameObject currentMenuInstance; // Currently open menu instance

    [Header("Scripts to disable during interaction")]
    public PlayerCam playerCam;
    public PlayerMovement playerMovement;
    public ShootParticle shootParticleStaff;
    public ShootParticle shootParticleWand;

    
    /// <summary>
    /// Check for input while looking at table
    /// </summary>
    void Update()
    {
        if (pickupScript.heldObj != null)
        {
            if(Input.GetKeyDown(KeyCode.F))
            {
                if(Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, interactRange))
                {
                    if(hit.transform.gameObject.tag == "table")
                    {
                        Debug.Log("Interacted with table while holding: " + pickupScript.heldObj.name);
                        OpenMenu(pickupScript.heldObj);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Opens the interaction menu for the held object's respective prefab, and disables player controls.
    /// Then, sets up the dropdowns to send info about applied "roles" to the ModifyObject script.
    /// Creates exit button that calls OnExitClicked.
    /// </summary>
    /// <param name="heldObject">The currently held object.</param>
    void OpenMenu(GameObject heldObject)
    {   
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (currentMenuInstance != null) return;

        // Disable player controls
        if (playerCam != null) playerCam.enabled = false;
        if (playerMovement != null) playerMovement.enabled = false;
        if (pickupScript != null) pickupScript.enabled = false;
        if (shootParticleStaff != null) shootParticleStaff.enabled = false;
        if (shootParticleWand != null) shootParticleWand.enabled = false;

        // Instantiate the Canvas prefab in the scene
        if (heldObject.name.Contains("Staff"))
        {
            currentMenuInstance = Instantiate(StaffWindowPrefab);
        }  
        else if (heldObject.name.Contains("Wand"))
        {
            currentMenuInstance = Instantiate(WandWindowPrefab);
        }

        // Ensure the canvas has the correct camera assigned
        Canvas canvas = currentMenuInstance.GetComponent<Canvas>();
        if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null)
        {
            canvas.worldCamera = cam;
        }

        // Get the ModifyObject script on the held object
        ModifyObject modifier = heldObject.GetComponent<ModifyObject>();

        // Dropdowns
        TMP_Dropdown[] dropdowns = currentMenuInstance.GetComponentsInChildren<TMP_Dropdown>(true);

        // Set up listeners for each dropdown that send role and index to ModifyObject
        foreach (var dd in dropdowns)
        {
            if (dd.gameObject.name == "WoodDrop")
            {
                dd.onValueChanged.RemoveAllListeners();
                if (modifier != null)
                {
                    dd.value = modifier.GetRoleOptionIndex("wood");
                    dd.RefreshShownValue();

                    dd.onValueChanged.AddListener(index => modifier.ApplyRoleColorOption("wood", index));
                }
            }
            else if (dd.gameObject.name == "GemDrop")
            {
                dd.onValueChanged.RemoveAllListeners();
                if (modifier != null)
                {
                    dd.value = modifier.GetRoleOptionIndex("gem");
                    dd.RefreshShownValue();

                    dd.onValueChanged.AddListener(index => modifier.ApplyRoleColorOption("gem", index));
                }
            }
        }

        // Add listener to exit button
        Button button = currentMenuInstance.GetComponentInChildren<Button>(true);
        if (button != null)
        {
            button.onClick.AddListener(() => OnExitClicked());
        }
    }

    /// <summary>
    /// Closes the interaction menu and re-enables player controls.
    /// </summary>
    void OnExitClicked()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerCam != null) playerCam.enabled = true;
        if (playerMovement != null) playerMovement.enabled = true;
        if (pickupScript != null) pickupScript.enabled = true;
        if (shootParticleStaff != null) shootParticleStaff.enabled = true;
        if (shootParticleWand != null) shootParticleWand.enabled = true;
        Destroy(currentMenuInstance);
        currentMenuInstance = null;
    }
}
