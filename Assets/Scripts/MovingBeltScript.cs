using UnityEngine;

public class MovingBeltScript : MonoBehaviour
{
 [Header("Prefab & Waypoints")]
    public GameObject prefabToSpawn;
    public Transform[] waypoints;

    [Header("Movement")]
    public float speed = 10f;
    public float turnSpeed = 6f;
    public float reachDistance = 0.5f;

    private GameObject currentInstance;
    private int currentIndex = 0;

    void Start()
    {
        SpawnAtFirstWaypoint();
    }

    void Update()
    {
        if (currentInstance == null || waypoints == null || waypoints.Length < 2)
            return;

        Transform target = waypoints[currentIndex];
        if (target == null)
            return;

        Vector3 toTarget = target.position - currentInstance.transform.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(toTarget.normalized);
            currentInstance.transform.rotation = Quaternion.Slerp(
                currentInstance.transform.rotation,
                targetRot,
                turnSpeed * Time.deltaTime
            );
        }

        Vector3 flatTargetPos = new Vector3(target.position.x, target.position.y, target.position.z);
        currentInstance.transform.position = Vector3.MoveTowards(
            currentInstance.transform.position,
            flatTargetPos,
            speed * Time.deltaTime
        );

        float flatDistance = Vector2.Distance(
            new Vector2(currentInstance.transform.position.x, currentInstance.transform.position.z),
            new Vector2(target.position.x, target.position.z)
        );

        if (flatDistance <= reachDistance)
        {
            currentIndex++;

            if (currentIndex >= waypoints.Length)
            {
                Destroy(currentInstance);
                SpawnAtFirstWaypoint();
            }
        }
    }

    private void SpawnAtFirstWaypoint()
    {
        if (prefabToSpawn == null || waypoints == null || waypoints.Length == 0 || waypoints[0] == null)
            return;

        currentIndex = waypoints.Length > 1 ? 1 : 0;
        currentInstance = Instantiate(prefabToSpawn, waypoints[0].position, waypoints[0].rotation);
    }
}