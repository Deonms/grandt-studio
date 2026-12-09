using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DestroyBox : MonoBehaviour
{
    public string TargetTag = "BoxDestroy";
    public bool UseTrigger = true;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = UseTrigger;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!UseTrigger) return;
        TryDestroyBox(other.gameObject);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (UseTrigger) return;
        TryDestroyBox(collision.gameObject);
    }
    private void TryDestroyBox(GameObject candidate)
    {
        if (candidate == null) return;
        Transform boxTransform = candidate.transform;
        if (!boxTransform.CompareTag(TargetTag) && boxTransform.parent != null && boxTransform.parent.CompareTag(TargetTag))
        {
            boxTransform = boxTransform.parent;
        }
        if (boxTransform.CompareTag(TargetTag))
        {
            Destroy(boxTransform.gameObject);
        }
    }
}