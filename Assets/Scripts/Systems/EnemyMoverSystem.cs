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
            float3 moveDirection = math.normalize((float3)Player.instance.getPosition() - localTransform.ValueRW.Position);

            localTransform.ValueRW.Position += math.normalize(moveDirection) * enemyMoveSpeed.ValueRO.value * SystemAPI.Time.DeltaTime;
        }
    }
}
