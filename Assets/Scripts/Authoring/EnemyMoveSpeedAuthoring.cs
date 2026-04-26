using Unity.Entities;
using UnityEngine;

class EnemyMoveSpeedAuthoring : MonoBehaviour
{
    public float value;
}

class EnemyMoveSpeedAuthoringBaker : Baker<EnemyMoveSpeedAuthoring>
{
    public override void Bake(EnemyMoveSpeedAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new EnemyMoveSpeed { value =  authoring.value });
    }
}
public struct EnemyMoveSpeed : IComponentData
{
    public float value;
}
