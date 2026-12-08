using UnityEngine;

public class PushRigidbodies : MonoBehaviour
{
    [SerializeField] private float pushPower = 0.5f;   // raise for a stronger shove
    [SerializeField] private float maxMass = 20f;      // heavier things won't move

    // Unity calls this on any script on the Player when the CharacterController touches something
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic || rb.mass > maxMass) return;

        // Ignore things we're standing on
        if (hit.moveDirection.y < -0.3f) return;

        Vector3 dir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z).normalized;
        float speed = hit.controller.velocity.magnitude;

        rb.AddForceAtPosition(dir * speed * pushPower, hit.point, ForceMode.Impulse);
    }
}