using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public EnemyData  data;
    public Transform  spawnPoint;
}

public class EnemyZone : MonoBehaviour
{
    [Header("Zone Colliders")]
    [SerializeField] private Collider patrolZone;
    [SerializeField] private Collider chaseZone;

    [Header("Enemies")]
    [SerializeField] private EnemySpawnEntry[] enemies;

    private void Start()
    {
        foreach (EnemySpawnEntry entry in enemies)
            SpawnEnemy(entry);
    }

    public GameObject SpawnEnemy(EnemySpawnEntry entry)
    {
        if (entry.data == null || entry.data.modelPrefab == null || entry.spawnPoint == null)
            return null;

        GameObject go = Instantiate(
            entry.data.modelPrefab,
            entry.spawnPoint.position,
            entry.spawnPoint.rotation
        );

        EnemyAI ai = go.GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.SetPatrolZone(patrolZone);
            ai.SetChaseZone(chaseZone);
        }

        EnemyHealth health = go.GetComponent<EnemyHealth>();
        if (health != null)
            health.Init(entry.data);

        return go;
    }
}
