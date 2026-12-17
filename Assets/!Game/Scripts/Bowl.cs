using UnityEngine;
using System.Collections;

public class Bowl : MonoBehaviour, IInteractable
{
    [SerializeField] private float disappearDelay = 3f;
    [SerializeField] private Renderer highlightRenderer;
    [SerializeField] private GameObject disappearEffect;
    [SerializeField] private AudioSource disappearSound;

    private GameObject _placedGift;
    private Coroutine _disappearCoroutine;
    private Material _highlightMat;

    public bool ShortInteract(PlayerController player)
    {
        if (player.IsHoldingSomething)
        {
            GameObject heldItem = player.GetHeldItem();
            GiftBox gift = heldItem.GetComponent<GiftBox>();

            if (gift != null && gift.HasContents)
            {
                PlaceGiftOnBowl(player, gift);
                return true;
            }
        }

        return false;
    }

    public bool TryPickUp(PlayerController player)
    {
        return false;
    }

    private void PlaceGiftOnBowl(PlayerController player, GiftBox gift)
    {
        _placedGift = player.GetHeldItem();
        player.ClearHands();
        _placedGift.transform.position = transform.position + Vector3.up * 0.3f;
        _placedGift.transform.rotation = Quaternion.identity;
        var col = _placedGift.GetComponent<Collider>();
        col.enabled = true;
        player.actionSound.Play();
        if (_disappearCoroutine != null)
            StopCoroutine(_disappearCoroutine);
        _disappearCoroutine = StartCoroutine(DisappearAfterDelay());
    }

    private IEnumerator DisappearAfterDelay()
    {
        yield return new WaitForSeconds(disappearDelay);
        Destroy(_placedGift);
        disappearEffect.SetActive(true);
        disappearSound.Play();
        yield return new WaitForSeconds(disappearDelay);
        disappearEffect.SetActive(false);
        _placedGift = null;
    }
}