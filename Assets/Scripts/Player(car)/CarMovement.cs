using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CarMovement : MonoBehaviour
{
    public float Acceleration = 25f;
    public float MaxSpeed = 18f;
    public float ReverseSpeed = 8f;
    public float Deceleration = 20f;
    public float TurnSpeed = 140f;
    [Header("Drift Settings")]
    public float DriftTurnMultiplier = 1.5f;
    public float DriftGrip = 0.95f;
    [Header("Engine Audio Settings")]
    public AudioClip engineClip;
    public float MinPitch = 0.5f;
    public float MaxPitch = 1.30f;
    public float MinVolume = 0.01f;
    public float MaxVolume = 0.05f;
    public float AudioSmoothSpeed = 8f;
    [Header("Reverse Audio Settings")]
    public AudioClip reverseClip;
    [Range(0f, 1f)]
    public float ReverseVolume = 1f;
    public float ReverseFadeSpeed = 10f;
    public bool RequireReverseMovement = true;

    private Rigidbody rb;
    private AudioSource _engineAudio;
    private AudioSource _reverseAudio;
    private float _currentSpeed = 0f;
    private float _turnInput = 0f;
    private bool _isDrifting = false;
    private float _moveInput = 0f;

    public bool IsAtMaxSpeed(float tolerance = 0.2f)
    {
        if (_currentSpeed >= MaxSpeed - tolerance)
            return true;

        if (_currentSpeed <= -ReverseSpeed + tolerance)
            return true;

        return false;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.freezeRotation = true;
            rb.useGravity = true;
        }
        _engineAudio = GetComponent<AudioSource>();
        if (engineClip != null)
        {
            _engineAudio.clip = engineClip;
        }
        _engineAudio.loop = true;
        if (_engineAudio.clip != null && !_engineAudio.isPlaying)
        {
            _engineAudio.Play();
        }
        _reverseAudio = gameObject.AddComponent<AudioSource>();
        _reverseAudio.clip = reverseClip;
        _reverseAudio.loop = true;
        _reverseAudio.playOnAwake = false;
        _reverseAudio.volume = 0f;
    }
    void Update()
    {
        _moveInput = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) _moveInput = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) _moveInput = -1f;

        _turnInput = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) _turnInput = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) _turnInput = 1f;
        _isDrifting = Input.GetKey(KeyCode.LeftShift);
        if (_moveInput > 0f)
        {
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, MaxSpeed, Acceleration * Time.deltaTime);
        }
        else if (_moveInput < 0f)
        {
            if (_currentSpeed > 0f)
            {
                // Eerst afremmen tot stilstand bij overschakelen van vooruit naar achteruit
                _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0f, Deceleration * Time.deltaTime);
            }
            else
            {
                _currentSpeed = Mathf.MoveTowards(_currentSpeed, -ReverseSpeed, Acceleration * Time.deltaTime);
            }
        }
        else
        {
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0f, Deceleration * Time.deltaTime);
        }

        UpdateEngineAudio();
        UpdateReverseAudio();
    }
    void UpdateEngineAudio()
    {
        if (_engineAudio == null || _engineAudio.clip == null) return;

        float speedRatio = Mathf.Clamp01(Mathf.Abs(_currentSpeed) / MaxSpeed);
        float targetPitch = Mathf.Lerp(MinPitch, MaxPitch, speedRatio);
        float targetVolume = Mathf.Lerp(MinVolume, MaxVolume, speedRatio);
        bool shouldPlayReverse = RequireReverseMovement
            ? _currentSpeed < -0.05f
            : _moveInput < 0f;
        if (shouldPlayReverse && _reverseAudio != null && _reverseAudio.clip != null)
        {
            targetVolume = 0f;
        }

        _engineAudio.pitch = Mathf.Lerp(_engineAudio.pitch, targetPitch, AudioSmoothSpeed * Time.deltaTime);
        _engineAudio.volume = Mathf.Lerp(_engineAudio.volume, targetVolume, AudioSmoothSpeed * Time.deltaTime);
    }
    void UpdateReverseAudio()
    {
        if (_reverseAudio == null || _reverseAudio.clip == null) return;

        bool shouldPlayReverse = RequireReverseMovement
            ? _currentSpeed < -0.05f
            : _moveInput < 0f;
        if (shouldPlayReverse && !_reverseAudio.isPlaying)
        {
            _reverseAudio.Play();
        }

        float targetVolume = shouldPlayReverse ? Mathf.Clamp01(ReverseVolume) : 0f;
        _reverseAudio.volume = Mathf.MoveTowards(_reverseAudio.volume, targetVolume, ReverseFadeSpeed * Time.deltaTime);

        if (!shouldPlayReverse && _reverseAudio.volume <= 0.001f && _reverseAudio.isPlaying)
        {
            _reverseAudio.Stop();
        }
    }
    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 forwardVelocity = transform.forward * _currentSpeed;
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (_isDrifting)
        {
            horizontalVelocity = Vector3.Lerp(horizontalVelocity, forwardVelocity, DriftGrip * Time.fixedDeltaTime);
        }
        else
        {
            horizontalVelocity = forwardVelocity;
        }
        horizontalVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = horizontalVelocity;

        if (Mathf.Abs(_currentSpeed) > 0.1f)
        {
            float directionFactor = Mathf.Sign(_currentSpeed);
            float currentTurnSpeed = TurnSpeed;

            if (_isDrifting)
            {
                currentTurnSpeed *= DriftTurnMultiplier;
            }
            float turnAmount = _turnInput * currentTurnSpeed * directionFactor * Time.fixedDeltaTime;
            Quaternion rot = rb.rotation * Quaternion.Euler(0f, turnAmount, 0f);
            rb.MoveRotation(rot);
        }
    }
}