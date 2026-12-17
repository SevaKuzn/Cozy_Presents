using UnityEngine;

public class Pickup : MonoBehaviour, IInteractable
{
    public bool ShortInteract(PlayerController player)
    {
        if (player.IsHoldingSomething)
        {
            return false;
        }
        return player.PickUp(gameObject);
    }

    public bool TryPickUp(PlayerController player)
    {
        return player.PickUp(gameObject);
    }
}