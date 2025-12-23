using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Wave Settings")]
    public GameObject[] wavePrefabs;
    public float timeBetweenWaves = 5f;
    public Vector3 spawnOffset = Vector3.zero;

    private int currentWaveIndex = 0;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    System.Collections.IEnumerator SpawnWaves()
    {
        while (currentWaveIndex < wavePrefabs.Length)
        {
            SpawnWave(wavePrefabs[currentWaveIndex]);
            currentWaveIndex++;

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    void SpawnWave(GameObject wavePrefab)
    {
        Instantiate(wavePrefab, transform.position, Quaternion.identity);
    }
}
