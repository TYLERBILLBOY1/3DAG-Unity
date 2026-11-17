using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider))]
public class SlotZoneChecker : MonoBehaviour
{
    [Header("Detected Slots")]
    public List<BlockSlot> slotsInZone = new List<BlockSlot>();

    [Header("Status")]
    public bool allSlotsCorrect = false;
    private bool wasAllCorrect = false;

    [Header("Events")]
    public UnityEvent onAllSlotsSolved;
    public UnityEvent onPuzzleUnsolved;

    private BoxCollider zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<BoxCollider>();
        zoneCollider.isTrigger = true;
    }

    private void Start()
    {
        CollectSlotsInZone();
    }

    public void CollectSlotsInZone()
    {
        slotsInZone.Clear();

        Vector3 worldCenter = transform.TransformPoint(zoneCollider.center);
        Vector3 worldHalfExtents = Vector3.Scale(zoneCollider.size * 0.5f, transform.lossyScale);

        Collider[] hitColliders = Physics.OverlapBox(
            worldCenter,
            worldHalfExtents,
            transform.rotation,
            ~0,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider col in hitColliders)
        {
            BlockSlot slot = col.GetComponentInParent<BlockSlot>();

            if (slot != null && !slotsInZone.Contains(slot))
            {
                slotsInZone.Add(slot);
            }
        }
    }

    private void Update()
    {
        allSlotsCorrect = CheckAllSlots();

        if (allSlotsCorrect && !wasAllCorrect)
        {
            Debug.Log("All slots in " + gameObject.name + " are correct!");
            onAllSlotsSolved?.Invoke();
        }
        else if (!allSlotsCorrect && wasAllCorrect)
        {
            onPuzzleUnsolved?.Invoke();
        }

        wasAllCorrect = allSlotsCorrect;
    }

    public bool CheckAllSlots()
    {
        if (slotsInZone.Count == 0)
            return false;

        foreach (BlockSlot slot in slotsInZone)
        {
            if (!slot.isCorrect)
            {
                return false;
            }
        }

        return true;
    }
}
