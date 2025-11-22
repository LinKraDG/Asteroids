using UnityEngine;

public class BulletMovement : ForwardContinuousMovement
{
    protected override void OnOffScreen() {
        SpawnPool.Instance.Despawn(transform);
    }
}
