using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CarDestruction : MonoBehaviour
{
    [Header("References")]
    public CarLogic CarLogic;
    public Collider CarCollider;

    [Header("Smoke")]
    public Transform smokeSpawnPoint;
    public Color SmokeColor = new Color(0.25f, 0.25f, 0.25f, 0.85f);
    public float SmokeLifetime = 1.5f;
    public float ParticleSize = 0.9f;
    public float SpawnRate = 25f;

    [Header("Audio Settings")]
    public AudioClip hitSound;
    public float minImpactSpeed = 2f;
    public float maxImpactSpeed = 18f;
    public float minHitVolume = 0.01f;
    public float maxHitVolume = 0.25f;

    [Header("Reset After Hit")]
    public float ResetDelay = 5f;

    private Rigidbody _rb;
    private AudioSource _audioSource;
    private bool _hasBeenHit = false;
    private bool _isTouchingPlayer = false;
    private bool _originalIsKinematic = true;
    private GameObject _activeSmokeObj;
    private Material _smokeMaterial;
    private Coroutine _resetCoroutine;

    void Awake()
    {
        if (CarLogic == null)
        {
            CarLogic = GetComponent<CarLogic>();
        }

        _rb = GetComponent<Rigidbody>();
        if (_rb != null)
        {
            _originalIsKinematic = _rb.isKinematic;
        }
        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
        if (hitSound != null)
        {
            _audioSource.clip = hitSound;
        }

        _smokeMaterial = new Material(Shader.Find("Sprites/Default"));
        _smokeMaterial.mainTexture = CreateCircleTexture();
    }
    private bool HitExpectedCollider(Collision collision)
    {
        if (CarCollider == null)
            return true;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).thisCollider == CarCollider)
                return true;
        }

        return false;
    }
    private float CalculateHitVolume(Collision collision)
    {
        float impactSpeed = collision.relativeVelocity.magnitude;
        float speedRange = Mathf.Max(0.01f, maxImpactSpeed - minImpactSpeed);
        float speedRatio = Mathf.Clamp01((impactSpeed - minImpactSpeed) / speedRange);
        return Mathf.Lerp(minHitVolume, maxHitVolume, speedRatio);
    }
    private void PlayHitSound(Collision collision)
    {
        if (_audioSource == null) return;

        if (hitSound != null)
        {
            _audioSource.clip = hitSound;
        }
        if (_audioSource.clip != null)
        {
            _audioSource.volume = CalculateHitVolume(collision);
            _audioSource.Play();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player") || !HitExpectedCollider(collision))
            return;

        if (!_isTouchingPlayer)
        {
            _isTouchingPlayer = true;
            PlayHitSound(collision);
        }

        if (_hasBeenHit) return;

        _hasBeenHit = true;

        if (CarLogic != null)
        {
            CarLogic.IsDestroyed = true;
        }
        if (_rb != null)
        {
            _rb.isKinematic = false;
        }

        SpawnSmoke();

        if (_resetCoroutine != null)
        {
            StopCoroutine(_resetCoroutine);
        }
        _resetCoroutine = StartCoroutine(ResetCarAfterDelay());
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && HitExpectedCollider(collision))
        {
            _isTouchingPlayer = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _isTouchingPlayer = false;
        }
    }
    private IEnumerator ResetCarAfterDelay()
    {
        yield return new WaitForSeconds(ResetDelay);

        if (_activeSmokeObj != null)
        {
            Destroy(_activeSmokeObj);
            _activeSmokeObj = null;
        }

        if (_rb != null && !_rb.isKinematic)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        Transform[] waypoints = CarLogic != null ? CarLogic.waypoints : null;
        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            transform.position = waypoints[0].position;
            int nextWaypoint = waypoints.Length > 1 ? 1 : 0;

            if (CarLogic != null)
            {
                CarLogic.SetWaypointIndex(nextWaypoint);
            }
            if (nextWaypoint < waypoints.Length && waypoints[nextWaypoint] != null)
            {
                Vector3 lookDir = waypoints[nextWaypoint].position - transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.LookRotation(lookDir.normalized);
                }
            }
        }
        else if (CarLogic != null)
        {
            CarLogic.SetWaypointIndex(0);
        }

        if (_rb != null)
        {
            _rb.isKinematic = _originalIsKinematic;
        }
        if (CarLogic != null)
        {
            CarLogic.IsDestroyed = false;
        }
        _hasBeenHit = false;
        _isTouchingPlayer = false;
        _resetCoroutine = null;
    }

    private void SpawnSmoke()
    {
        if (_activeSmokeObj != null)
        {
            Destroy(_activeSmokeObj);
        }
        Transform parent = smokeSpawnPoint != null ? smokeSpawnPoint : transform;
        GameObject obj = new GameObject("Smoke");
        obj.transform.SetParent(parent);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        _activeSmokeObj = obj;
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = SmokeLifetime;
        main.startSpeed = 0.8f;
        main.startSize = ParticleSize;
        main.startColor = SmokeColor;
        main.gravityModifier = -0.05f;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = SpawnRate;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.15f;
        obj.GetComponent<ParticleSystemRenderer>().material = _smokeMaterial;
        ps.Play();
    }
    private Texture2D CreateCircleTexture()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01(1f - (dist / radius));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return tex;
    }
}