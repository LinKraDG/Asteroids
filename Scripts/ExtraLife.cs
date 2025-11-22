using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ExtraLife : MonoBehaviour
{
    private BoxCollider boxCollider;

    int extraLifeLayer = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
        boxCollider.isTrigger = true;

        extraLifeLayer = LayerMask.NameToLayer("Player");
    }

    private void OnTriggerEnter(Collider other)
    {
        IHealeable healeable = other.GetComponentInParent<IHealeable>();
        if (healeable != null)
        {
            Debug.Log("Curado");
            healeable.Heal(1);
        }
        SpawnPool.Instance.Despawn(transform);
    }
}
