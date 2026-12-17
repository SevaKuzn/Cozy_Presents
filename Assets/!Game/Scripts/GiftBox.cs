using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GiftBox : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform lid;
    [SerializeField] private Vector3 openRotation;
    [SerializeField] private float openDuration = 0.45f;
    [SerializeField] private AnimationCurve openCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    public Transform itemPlacementPoint;
    [SerializeField] private Vector3 placementOffset = Vector3.zero;
    [SerializeField] private Vector3 placementRotation = Vector3.zero;
    [SerializeField] private GameObject vfxGraphSuccess;
    [SerializeField] private AudioSource succesSound;

    private List<GameObject> _storedItems = new();
    private Quaternion _closedRotation;
    private Quaternion _openRotation;
    private Coroutine _currentAnim;
    private bool _isOpen;
    private bool _isItemInside = false;

    public bool HasContents => _storedItems.Count > 0;

    private void Awake()
    {
        if (lid != null)
        {
            _closedRotation = lid.localRotation;
            _openRotation = Quaternion.Euler(openRotation);
        }
    }

    public bool ShortInteract(PlayerController player)
    {
        if (player.IsHoldingSomething && _isOpen)
        {
            PutItemInside(player);
            player.actionSound.Play();
            return true;
        }

        if (player.IsHoldingSomething && !_isOpen)
        {
            Open();
            player.openCloseSound.Play();
            return true;
        }
        if (_isOpen)
        {
            ToggleClose();
            player.openCloseSound.Play();
        }

        else
        {
            Open();
            player.openCloseSound.Play();
        }
        return true;
    }

    public bool TryPickUp(PlayerController player)
    {
        return player.PickUp(gameObject);
    }

    private void PutItemInside(PlayerController player)
    {
        GameObject item = player.GetHeldItem();
        Transform target = itemPlacementPoint != null ? itemPlacementPoint : transform;
        StartCoroutine(CompleteGift());

        _isItemInside = true;
        _storedItems.Add(item);
        item.transform.SetParent(target, worldPositionStays: false);
        item.transform.localPosition = placementOffset;
        item.transform.localRotation = Quaternion.Euler(placementRotation);

        var col = item.GetComponent<Collider>();
        col.enabled = false;

        player.ClearHands();
    }

    private void Open()
    {
        if (_isOpen || lid == null)
        {
            return;
        }

        _isOpen = true;
        _currentAnim = StartCoroutine(AnimateLid(lid.localRotation, _openRotation));
    }

    private void ToggleClose()
    {
        if (!_isOpen || lid == null)
        {
            return;
        }

        _isOpen = false;
        _currentAnim = StartCoroutine(AnimateLid(lid.localRotation, _closedRotation));
    }

    private IEnumerator AnimateLid(Quaternion from, Quaternion to)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / openDuration;
            float k = openCurve.Evaluate(Mathf.Clamp01(t));
            lid.localRotation = Quaternion.Slerp(from, to, k);
            yield return null;
        }
        lid.localRotation = to;
    }

    private IEnumerator CompleteGift()
    {
        vfxGraphSuccess.SetActive(true);
        succesSound.Play();
        yield return new WaitForSeconds(2f);
        vfxGraphSuccess.SetActive(false);
    }
}