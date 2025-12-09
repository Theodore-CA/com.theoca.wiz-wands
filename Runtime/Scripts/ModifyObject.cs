using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MaterialSlot
{
    public string role;         // Role name for this material slot
    public GameObject target;   // Target GameObject whose renderer color will be changed
}

public class ModifyObject : MonoBehaviour
{
    public GameObject previewObject;    // Reference to the preview object

    public List<MaterialSlot> slots = new List<MaterialSlot>();     // List of material slots for different roles

    // Mapping from role names to selected option indices. Used for caching selections.
    private Dictionary<string, int> roleToIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Apply the selected option index for the given role and update the color.
    /// </summary>
    /// <param name="role">The role name to apply the color option for</param>
    /// <param name="optionIndex">The selected option index</param>
    public void ApplyRoleColorOption(string role, int optionIndex)
    {
        roleToIndex[role] = optionIndex;
        Color color = OptionToColor(optionIndex);
        SetRoleColor(role, color);
    }

    /// <summary>
    /// Get the currently selected option index for the given role.
    /// </summary>
    /// <param name="role">The role name to get the selected option index for</param>
    /// <returns>The selected option index, or 0 if none is selected</returns>
    public int GetRoleOptionIndex(string role)
    {
        if (roleToIndex.TryGetValue(role, out int index)) return index;
        return 0;
    }

    /// <summary>
    /// Convert a dropdown option index to a corresponding color.
    /// </summary>
    /// <param name="optionIndex">The dropdown option index</param>
    /// <returns>The corresponding color</returns>
    Color OptionToColor(int optionIndex)
    {
        switch (optionIndex)
        {
            case 0: return Color.red;
            case 1: return Color.yellow;
            case 2: return Color.blue;
            default:
                Debug.LogWarning("Unhandled dropdown option: " + optionIndex);
                return Color.white;
        }
    }

    /// <summary>
    /// Set the color for all material slots matching the given role.
    /// </summary>
    /// <param name="role">The role name to set the color for</param>
    /// <param name="color">The color to apply</param>
    void SetRoleColor(string role, Color color)
    {
        foreach (var slot in slots)
        {
            if (!string.Equals(slot.role, role, StringComparison.OrdinalIgnoreCase)) // Skip slots that don't match the role
                continue;

            if (slot.target != null)
                SetRendererColor(slot.target, color);
        }

        // Also update preview object so changes are displayed in the menu
        if (previewObject != null)
        {
            var previewMod = previewObject.GetComponent<ModifyObject>();
            if (previewMod != null && previewMod != this)
            {
                previewMod.SetRoleColor(role, color);
            }
        }
    }

    /// <summary>
    /// Set the color of the renderer's material on the target GameObject.
    /// </summary>
    /// <param name="target">The target GameObject</param>
    /// <param name="color">The color to apply</param>
    void SetRendererColor(GameObject target, Color color)
    {
        var renderer = target.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }
    }

    /// <summary>
    /// Get the color for the given role, or return a fallback color if not found.
    /// Used in ShootParticle.cs to get the colours for spell effects.
    /// </summary>
    /// <param name="role">The role name to get the color for</param>
    /// <param name="fallback">The fallback color to return if the role color is not found</param>
    /// <returns>The color for the role, or the fallback color if not found</returns>
    public Color GetRoleColorOrDefault(string role, Color fallback)
    {
        if (TryGetRoleColor(role, out Color c))
            return c;

        return fallback;
    }

    /// <summary>
    /// Try to get the color for the given role.
    /// </summary>
    /// <param name="role">The role name to get the color for</param>
    /// <param name="color">The output color if found</param>
    /// <returns>True if the color was found, false otherwise</returns>
    public bool TryGetRoleColor(string role, out Color color)
    {
        color = Color.white;

        if (!roleToIndex.TryGetValue(role, out int index))
            return false;

        color = OptionToColor(index);
        return true;
    }
}