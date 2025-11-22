using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour, IDamageable, IHealeable
{
    private int health = 3;
    private int maxEnergy = 100;
    private float energyAmount = 100f;
    private float timeLastSprint = 1f;
    private bool invincible=false;
    private bool damaged=false;

    const float MultSpeedFactor = 100f;

    [Header("Ship Movement parameters")]
    [Tooltip("The velocity of the ship")]
    [SerializeField]
    private float shipSpeed = 3f;
    [SerializeField]
    private float shipRotationSpeed = 10f;

    [Header("Fire Parameters")]
    [SerializeField]
    private GameObject bulletPrefab;
    [SerializeField]
    private Transform spawnBulletPoint;

    private Rigidbody rb;

    private Vector3 shipMovementDirection = Vector3.zero;
    private Quaternion shipRotation;
    private Camera mainCamera;

    private Vector3 lastMousePosition;


    // Initialization
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;

        mainCamera = Camera.main;
    }


    // Physics
    private void FixedUpdate() {
        if (Input.GetKey(KeyCode.LeftShift) && energyAmount>0)
        {
            rb.linearVelocity = shipMovementDirection * ((shipSpeed + shipSpeed * 30/100) * MultSpeedFactor) * Time.fixedDeltaTime;
            if (energyAmount > 0)
            {
                energyAmount = Mathf.Max(0, energyAmount - Time.deltaTime * 30);
            }
            timeLastSprint = 0f;
        }
        else if (energyAmount==0)
        {
            rb.linearVelocity = shipMovementDirection * 0;
            StartCoroutine(CoolEngines());
        }
        else 
        {
            rb.linearVelocity = shipMovementDirection * (shipSpeed * MultSpeedFactor) * Time.fixedDeltaTime;
            if (energyAmount < maxEnergy && timeLastSprint >= 1f)
            {
                energyAmount = Mathf.Min(maxEnergy, energyAmount + Time.deltaTime * 3);
            }
            timeLastSprint += Time.fixedDeltaTime;
        }
        

        Vector3 shipForward = lastMousePosition - rb.position;
        shipForward.y = 0f;

        if (shipForward != Vector3.zero) 
        {
            shipRotation = Quaternion.LookRotation(shipForward);

            if(shipRotation.eulerAngles.sqrMagnitude > 0) {
                rb.rotation = Quaternion.RotateTowards(rb.rotation, shipRotation, Time.fixedDeltaTime * shipRotationSpeed * MultSpeedFactor);
            }
        }
        
    }

    public void OnMove(InputValue inputValue) 
    {
        Vector2 vectorInput = inputValue.Get<Vector2>();
        shipMovementDirection = new Vector3(vectorInput.x, 0f, vectorInput.y);
        shipMovementDirection = shipMovementDirection.normalized;
    }

    public void OnFire(InputValue inputValue)
    {
        SpawnPool.Instance.Spawn(bulletPrefab.transform, spawnBulletPoint.position, spawnBulletPoint.rotation);
    }

    public void OnLook(InputValue inputValue) 
    {
        Vector2 mousePositon = inputValue.Get<Vector2>();
        float zCoord = mainCamera.transform.position.y - rb.position.y;
        Vector3 worldMousePosition = mainCamera.ScreenToWorldPoint(new Vector3(mousePositon.x, mousePositon.y, zCoord));

        lastMousePosition = worldMousePosition;
    }


    public void MakeDamage(int damage)
    {
        if (!invincible && health > 0)
        {
            health -= damage;
            damaged = true;
            StartCoroutine(isInvincible());
            if (health <= 0)
            {
                EditorApplication.isPlaying = false;
                Application.Quit();
                Debug.Log("Has muerto");
            }
            Debug.Log("Tienes " + health + " vidas");
        }
    }

    public void Heal(int heal)
    {
        if(damaged == true)
        {
            health += heal;
        }
        Debug.Log("Tienes " + health + " vidas");
    }

    IEnumerator CoolEngines()
    {
        Debug.Log("Sin energía");
        yield return new WaitForSeconds(1);
        energyAmount += 1;
    }

    IEnumerator isInvincible()
    {
        invincible=true;
        yield return new WaitForSeconds(2);
        invincible=false;
    }

}
