using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject Item1;
    public GameObject Item2;
    public GameObject Item3;
    public GameObject Level;

    public float spawnRateMin = 0.5f;
    public float spawnRateMax = 3f;

    private float spawnRate;
    private float timeAfterSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
    }

    // Update is called once per frame
    void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);

            RandomItem();
        }
    }

    public void RandomItem()
    {
        float x = Random.Range(-8.0f, 8.0f);
        float z = Random.Range(-8.0f, 8.0f);

        Vector3 Position = new Vector3 (x, 0.5f, z);

        int i = Random.Range(1, 4);
        switch (i)
        {
            case 1:
                GameObject item1 = Instantiate(Item1, Position, transform.rotation, Level.transform);
                break;
            case 2:
                GameObject item2 = Instantiate(Item2, Position, transform.rotation, Level.transform);
                break;

            case 3:
                GameObject item3 = Instantiate(Item3, Position, transform.rotation, Level.transform);
                break;
        }

    }

    
}
