using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct EnemyMoverSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach ((RefRW<LocalTransform> localTransform, RefRO<EnemyMoveSpeed> enemyMoveSpeed) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<EnemyMoveSpeed>>())
        {
        }
    }
}

partial struct EnemyMoverJob : IJobEntity
{
    public float deltaTime;

    [BurstCompile]
    public void Execute(ref LocalTransform localTransform, in EnemyMoveSpeed enemyMoveSpeed)
    {
        float3 moveDirection = math.normalize((float3)Player.instance.getPosition() - localTransform.Position);
        localTransform.Position += math.normalize(moveDirection) * enemyMoveSpeed.value * deltaTime;
    }
}
