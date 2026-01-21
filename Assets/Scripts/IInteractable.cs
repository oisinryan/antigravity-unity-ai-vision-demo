using UnityEngine;

/// <summary>
/// Interface for objects that can be interacted with by the AI character
/// </summary>
public interface IInteractable
{
    /// <summary>
    /// Called when the character interacts with this object
    /// </summary>
    /// <param name="interactor">The GameObject that is interacting (the character)</param>
    void OnInteract(GameObject interactor);
}
