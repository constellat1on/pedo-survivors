using Unity.Entities;
using UnityEngine;

class EnemyPrefabAuthoring : MonoBehaviour
{
    public GameObject prefab;    
}

class EnemyPrefabAuthoringBaker : Baker<EnemyPrefabAuthoring>
{
    public override void Bake(EnemyPrefabAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.None);
        AddComponent(entity, new EnemyPrefab { prefab = GetEntity(authoring.prefab, TransformUsageFlags.Dynamic)});
    }
}

public struct EnemyPrefab : IComponentData
{
    public Entity prefab;
}
