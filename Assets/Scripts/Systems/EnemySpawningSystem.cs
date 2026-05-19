using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct EnemySpawningSystem : ISystem
{

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach (RefRW<EnemySpawner> spawner in SystemAPI.Query<RefRW<EnemySpawner>>())
        {
            // Check if it's time to spawn
            spawner.ValueRW.spawnTimer += SystemAPI.Time.DeltaTime;
            if (spawner.ValueRO.spawnTimer >= spawner.ValueRO.spawnInterval)
            {
                // Reset timer
                spawner.ValueRW.spawnTimer = 0f;

                // Instantiate enemy
                Entity enemy = state.EntityManager.Instantiate(spawner.ValueRO.enemyPrefab);

                // Get random position relative to player position
                Random random = spawner.ValueRO.random;
                float2 direction = random.NextFloat2Direction();
                float3 position = (float3)Player.instance.getPosition() + new float3(direction * spawner.ValueRO.spawnRadius, 0f);
                spawner.ValueRW.random = random;

                // Set enemy position
                LocalTransform localTransform = SystemAPI.GetComponent<LocalTransform>(enemy);
                localTransform.Position = position;
                SystemAPI.SetComponent<LocalTransform>(enemy, localTransform);
            }
        }
    }
}
