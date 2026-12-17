using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class Bag : MonoBehaviour, IInteractable
{
    public GameObject[] contents;
    public bool spawnNearBag = true;
    public Vector3 spawnOffset = new Vector3(0f, 0.5f, 0f);
    private readonly List<GameObject> _returnedItems = new();

    public bool ShortInteract(PlayerController player)
    {
        if (player.IsHoldingSomething)
        {
            return TryReturnItem(player);
        }
        return TryTakeItem(player);
    }

    public bool TryPickUp(PlayerController player)
    {
        return false;
    }

    private bool TryTakeItem(PlayerController player)
    {
        if (contents == null || contents.Length == 0)
        {
            return true;
        }

        GameObject itemPrefab = GetNextItem();
        if (itemPrefab == null) return true;

        GameObject item;
        if (spawnNearBag)
        {
            Vector3 spawnPos = transform.position + spawnOffset;
            item = Instantiate(itemPrefab, spawnPos, Quaternion.identity);
            return player.PickUp(item);
        }
        else
        {
            item = Instantiate(itemPrefab, player.transform.position, Quaternion.identity);
            item.SetActive(false);
            return player.PickUp(item);
        }
    }

    private bool TryReturnItem(PlayerController player)
    {
        GameObject heldItem = player.GetHeldItem();
        if (heldItem == null) return true;
        _returnedItems.Insert(0, heldItem);
        player.ClearHands();
        Destroy(heldItem);
        return true;
    }

    private GameObject GetNextItem()
    {
        if (_returnedItems.Count > 0)
        {
            var item = _returnedItems[0];
            _returnedItems.RemoveAt(0);
            return item;
        }
        int randomIndex = Random.Range(0, contents.Length);
        return contents[randomIndex];
    }
}