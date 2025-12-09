using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootParticle : MonoBehaviour
{
    [Header("References")]
    public ParticleSystem particleSpawner;   // Particle system to shoot from
    public ModifyObject modifyObject;        // ModifyObject script on this object
    public Pickup pickupScript;              // Pickup script on this object

    [Header("Part Colour Mixing")]
    public string roleA = "wood";            // First role to sample color from
    public string roleB = "gem";             // Second role to sample color from
    public bool averageColors = true;

    /// <summary>
    /// Get references if not set
    /// </summary>
    void Awake()
    {
        if (particleSpawner == null) particleSpawner = GetComponent<ParticleSystem>();
        if (modifyObject == null) modifyObject = GetComponent<ModifyObject>();
        if (pickupScript == null) pickupScript = GetComponent<Pickup>();
    }

    /// <summary>
    /// Check for input each frame
    /// </summary>
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && IsThisHeld())
        {
            ShootSpell();
        }
    }

    /// <summary>
    /// Check if this object is currently held by the player
    /// </summary>
    /// <returns>True if held, false otherwise</returns>
    bool IsThisHeld()
    {
        if (pickupScript == null) return false;
        return pickupScript.heldObj == gameObject;
    }

    /// <summary>
    /// Shoot the spell with combined colors
    /// </summary>
    void ShootSpell()
    {
        if (particleSpawner == null || modifyObject == null) return;

        // Get colours for both roles using roleToIndex dict in ModifyObject
        Color colorA = modifyObject.GetRoleColorOrDefault(roleA, Color.red);
        Color colorB = modifyObject.GetRoleColorOrDefault(roleB, Color.red);

        Color spellColor = CombineColors(colorA, colorB);

        var main = particleSpawner.main;
        main.startColor = spellColor;
        particleSpawner.Play();
    }

    Color CombineColors(Color a, Color b)
    {
        return (a + b) * 0.5f;
    }
}
