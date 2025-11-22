using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class AsteroidController : MonoBehaviour, IDamageable {

    private int health = 1;

    private SphereCollider sphereCollider;

    int asteroidLayer = 0;
    private void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
        sphereCollider.isTrigger = true;

        asteroidLayer = LayerMask.NameToLayer("Player");
    }

    public void MakeDamage(int damage) {
        health -= damage;
        if(health <= 0) 
        {
            SpawnPool.Instance.Despawn(transform);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            damageable.MakeDamage(1);
        }
    }
}
