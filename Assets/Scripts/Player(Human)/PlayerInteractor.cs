using System.Collections;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform holdPoint;      // child of the camera
    [SerializeField] private FirstPersonController controller;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private float aimRadius = 0.15f;
    [SerializeField] private float throwForce = 6f;
    [SerializeField] private float holdRadius = 0.25f;   // roughly half the box's size
    [SerializeField] private float wallPadding = 0.05f;
    public Package Held { get; private set; }
    public string CurrentPrompt { get; private set; }
    private CharacterController playerCollider;

    private void Awake() => playerCollider = GetComponent<CharacterController>();

    private void Update()
    {
        CurrentPrompt = "";

        if (Held == null)
        {
            FindTarget();
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.G)) Drop(false);
            else if (Input.GetMouseButtonDown(0)) Drop(true);
        }
    }

    private void LateUpdate()
    {
        if (Held == null) return;

        Vector3 start = cameraTransform.position;
        Vector3 toHold = holdPoint.position - start;
        float dist = toHold.magnitude;
        Vector3 pos = holdPoint.position;

        // If a wall is between the camera and the hold point, pull the box back toward you
        if (dist > 0.01f)
        {
            Vector3 dir = toHold / dist;
            if (Physics.SphereCast(start, holdRadius, dir, out RaycastHit hit, dist,
                    ~0, QueryTriggerInteraction.Ignore))
            {
                pos = start + dir * Mathf.Max(hit.distance - wallPadding, 0.1f);
            }
        }

        Held.transform.SetPositionAndRotation(pos, holdPoint.rotation);
    }

    private void FindTarget()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (Physics.SphereCast(ray, aimRadius, out RaycastHit hit, interactRange,
                ~0, QueryTriggerInteraction.Ignore))
        {
            IInteractable target = hit.collider.GetComponentInParent<IInteractable>();
            if (target != null)
            {
                CurrentPrompt = target.Prompt;
                if (Input.GetKeyDown(KeyCode.E)) target.Interact(this);
            }
        }
    }

    public void PickUp(Package p)
    {
        if (p == null) return;

        Held = p;

        Rigidbody rb = p.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            rb.isKinematic = true;
        }

        MovingBeltScript[] belts = FindObjectsByType<MovingBeltScript>(FindObjectsSortMode.None);
        foreach (MovingBeltScript belt in belts)
        {
            belt.NotifyPickedUp(p.gameObject);
        }

        foreach (Collider c in p.GetComponentsInChildren<Collider>()) c.enabled = false;
        controller.SpeedMultiplier = Mathf.Clamp(1f - p.weight * 0.03f, 0.4f, 1f);
    }

    public void Drop(bool throwIt)
    {
        if (Held == null) return;
        Package p = Held;
        Held = null;
        controller.SpeedMultiplier = 1f;

        Collider[] cols = p.GetComponentsInChildren<Collider>();
        foreach (Collider c in cols)
        {
            c.enabled = true;
            Physics.IgnoreCollision(c, playerCollider, true);
        }

        Rigidbody rb = p.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            if (throwIt) rb.AddForce(cameraTransform.forward * throwForce, ForceMode.VelocityChange);
        }
        StartCoroutine(RestoreCollision(cols));
    }
    private IEnumerator RestoreCollision(Collider[] cols)
    {
        yield return new WaitForSeconds(0.5f);
        foreach (Collider c in cols)
            if (c != null) Physics.IgnoreCollision(c, playerCollider, false);
    }
}