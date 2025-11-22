using System.Collections;
using UnityEngine;

public class AsteroidsSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject asteroidPrefab;
    [SerializeField]
    private int maxAsteroidsAmount;

    private int currentAsteroidsAmount;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        StartCoroutine(Spawn());
    }

    IEnumerator Spawn() {
        yield return new WaitForSeconds(1.5f);

        SpawnAsteroid();
        currentAsteroidsAmount++;

        if (currentAsteroidsAmount < maxAsteroidsAmount) {
            StartCoroutine(Spawn());
        }
    }

    private void SpawnAsteroid() {
        int randomScreenSide = Random.Range(0, 3);

        Vector3 viewportPosition = mainCamera.WorldToViewportPoint(transform.position);

        Quaternion randomRotation = Quaternion.identity;
        Vector3 spawnPosition = Vector3.zero;
        float randomPoint = Random.Range(0f, 1f);

        switch (randomScreenSide) {
            case 0: // Top
                spawnPosition = new Vector3(randomPoint, 1.05f, viewportPosition.z);
                randomRotation = Quaternion.LookRotation(-Vector3.forward);
                break;
            case 1: // Bottom
                spawnPosition = new Vector3(randomPoint, -0.05f, viewportPosition.z);
                randomRotation = Quaternion.LookRotation(Vector3.forward);
                break;
            case 2: // Right
                spawnPosition = new Vector3(1.05f, randomPoint, viewportPosition.z);

                randomRotation = Quaternion.LookRotation(-Vector3.right);
                break;
            case 3: // Left
                spawnPosition = new Vector3(-0.05f, randomPoint, viewportPosition.z);
                randomRotation = Quaternion.LookRotation(Vector3.right);
                break;
        }
        
        Vector3 spawnWorldPosition = mainCamera.ViewportToWorldPoint(spawnPosition);
        Quaternion randomRotationOffset = Quaternion.Euler(0f, Random.Range(-30f, 30f), 0f);

        SpawnPool.Instance.Spawn(asteroidPrefab.transform, spawnWorldPosition, randomRotation * randomRotationOffset);
    }
}
