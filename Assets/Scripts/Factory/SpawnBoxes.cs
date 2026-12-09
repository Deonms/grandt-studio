using UnityEngine;

public class SpawnBoxes: MonoBehaviour
{
    public GameObject PrefabToSpawn;
    public Transform SpawnPoint;
    public float SpawnInterval = 2f;
    public bool SpawnOnStart = true;
    private float _timer;

    private void Start()
    {
        if (SpawnOnStart)
        {
            SpawnPrefab();
        }
    }
    private void Update()
    {
        if (SpawnInterval <= 0f) return;

        _timer += Time.deltaTime;
        if (_timer >= SpawnInterval)
        {
            _timer = 0f;
            SpawnPrefab();
        }
    }
    public void SpawnPrefab()
    {
        if (PrefabToSpawn == null) return;

        Transform targetPoint = SpawnPoint != null ? SpawnPoint : transform;
        Instantiate(PrefabToSpawn, targetPoint.position, targetPoint.rotation);
    }
}