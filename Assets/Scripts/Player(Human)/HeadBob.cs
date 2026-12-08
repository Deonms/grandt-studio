using UnityEngine;

public class HeadBob : MonoBehaviour
{
    [SerializeField] private float amount = 0.04f;
    [SerializeField] private float frequency = 1.6f;
    [SerializeField] private float smoothing = 10f;

    private CharacterController cc;
    private float timer;

    private void Awake() => cc = GetComponentInParent<CharacterController>();

    private void Update()
    {
        Vector3 flat = cc.velocity; flat.y = 0f;
        float speed = flat.magnitude;
        Vector3 target = Vector3.zero;

        if (cc.isGrounded && speed > 0.1f)
        {
            timer += Time.deltaTime * speed * frequency;
            target = new Vector3(Mathf.Cos(timer * 0.5f) * amount * 0.5f, Mathf.Sin(timer) * amount, 0f);
        }
        else timer = 0f;

        transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * smoothing);
    }
}