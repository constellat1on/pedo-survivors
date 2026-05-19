using Unity.Entities;
using UnityEngine;

public class EnemySpawnerAuthoring : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval;
    public float spawnRadius;
    public float spawnTimer;
    public Unity.Mathematics.Random random = new Unity.Mathematics.Random();
}

class EnemySpawnerAuthoringBaker : Baker<EnemySpawnerAuthoring>
{
    public override void Bake(EnemySpawnerAuthoring authoring)
    {
        authoring.random.InitState(6767);
        AddComponent(GetEntity(TransformUsageFlags.None), new EnemySpawner
        {
            enemyPrefab = GetEntity(authoring.enemyPrefab, TransformUsageFlags.None),
            spawnInterval = authoring.spawnInterval,
            spawnRadius = authoring.spawnRadius,
            spawnTimer = authoring.spawnTimer,
            random = authoring.random
        });
    }
}

public struct EnemySpawner : IComponentData
{
    public Entity enemyPrefab;
    public float spawnInterval;
    public float spawnRadius;
    public float spawnTimer;
    public Unity.Mathematics.Random random;
}
