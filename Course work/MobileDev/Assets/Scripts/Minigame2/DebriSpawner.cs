using System.Collections;
using UnityEngine;

public class DebriSpawner : MonoBehaviour
{
    [SerializeField]
    MiniGame2Manager manager;
    [SerializeField]
    float spawnRange;
    [SerializeField]
    GameObject[] debri;
    [SerializeField]
    float SpawnDelay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnTimer());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnTimer()
    {
        yield return new WaitForSeconds(SpawnDelay);
        spawn();
        StartCoroutine(SpawnTimer());
    }

    void spawn()
    {
        Vector2 spawnPosition = new Vector2 (transform.position.x + Random.Range(-spawnRange, spawnRange),transform.position.y) ;
        Instantiate(debri[Random.Range(0, debri.Length - 1)], spawnPosition, Quaternion.identity).GetComponent<DebriContoller>().manager = manager;   
    }
}
