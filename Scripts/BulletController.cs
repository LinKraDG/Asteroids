using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class BulletController : MonoBehaviour, IDamageable
{
    private int health = 1;
    private SphereCollider sphereCollider;

    int asteroidLayer = 0;
    private void Start() {
        sphereCollider = GetComponent<SphereCollider>();
        sphereCollider.isTrigger = true;

        asteroidLayer = LayerMask.NameToLayer("Asteroids");
    }

    public void MakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            SpawnPool.Instance.Despawn(transform);
        }
    }

    private void OnTriggerEnter(Collider other) {

        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable != null) {
            damageable.MakeDamage(100);
        }
    }
}
