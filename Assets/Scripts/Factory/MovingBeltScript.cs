using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MovingBeltScript : MonoBehaviour
{
    public Vector3 beltVelocity = new Vector3(0f, 0f, 2f);
    public bool useLocalDirection = true;
    private readonly HashSet<Rigidbody> _rigidbodiesOnBelt = new HashSet<Rigidbody>();
    private readonly HashSet<Transform> _nonRbTransforms = new HashSet<Transform>();
    public void NotifyPickedUp(GameObject obj)
    {
        if (obj == null) return;
        Rigidbody rb = obj.GetComponentInParent<Rigidbody>();
        if (rb != null)
        {
            _rigidbodiesOnBelt.Remove(rb);
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        _nonRbTransforms.Remove(obj.transform);
    }
    private void FixedUpdate()
    {
        Vector3 worldVelocity = useLocalDirection
            ? transform.TransformDirection(beltVelocity)
            : beltVelocity;
        List<Rigidbody> toRemoveRb = null;
        foreach (Rigidbody rb in _rigidbodiesOnBelt)
        {
            if (rb == null)
            {
                toRemoveRb ??= new List<Rigidbody>();
                toRemoveRb.Add(rb);
                continue;
            }
            if (rb.isKinematic)
            {
                toRemoveRb ??= new List<Rigidbody>();
                toRemoveRb.Add(rb);
                continue;
            }
            Vector3 currentVel = rb.linearVelocity;
            Vector3 targetVel = new Vector3(worldVelocity.x, currentVel.y, worldVelocity.z);
            rb.linearVelocity = Vector3.Lerp(currentVel, targetVel, 15f * Time.fixedDeltaTime);
        }
        if (toRemoveRb != null)
        {
            foreach (Rigidbody rb in toRemoveRb) _rigidbodiesOnBelt.Remove(rb);
        }
        List<Transform> toRemoveTr = null;
        foreach (Transform tr in _nonRbTransforms)
        {
            if (tr == null)
            {
                toRemoveTr ??= new List<Transform>();
                toRemoveTr.Add(tr);
                continue;
            }

            tr.position += worldVelocity * Time.fixedDeltaTime;
        }
        if (toRemoveTr != null)
        {
            foreach (Transform tr in toRemoveTr) _nonRbTransforms.Remove(tr);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        RegisterObject(collision.collider);
    }
    private void OnCollisionStay(Collision collision)
    {
        RegisterObject(collision.collider);
    }
    private void OnCollisionExit(Collision collision)
    {
        UnregisterObject(collision.collider);
    }
    private void RegisterObject(Collider other)
    {
        if (other == null) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb != null && !rb.isKinematic)
        {
            _rigidbodiesOnBelt.Add(rb);
        }
        else if (rb == null)
        {
            _nonRbTransforms.Add(other.transform);
        }
    }
    private void UnregisterObject(Collider other)
    {
        if (other == null) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            _rigidbodiesOnBelt.Remove(rb);
        }
        else
        {
            _nonRbTransforms.Remove(other.transform);
        }
    }
}