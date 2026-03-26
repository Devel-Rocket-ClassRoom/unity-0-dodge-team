using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab1;
    public GameObject bulletPrefab2;
    public GameObject bulletPrefab3;


    public float spawnRateMin = 0.5f;
    public float spawnRateMax = 3f;

    private Transform target;
    private float spawnRate;
    private float timeAfterSpawn;

    private void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        if (go != null)
        {
            target = go.transform;
        }

        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
    }

    private void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);

            RandomBullet();
        }
    }

    public void RandomBullet()
    {
        int i = Random.Range(1, 4);
        switch (i)
        {
            case 1:
                GameObject bulletGo1 = Instantiate(bulletPrefab1, transform.position, transform.rotation);
                bulletGo1.transform.LookAt(target);
                break;
            case 2:
                GameObject bulletGo2 = Instantiate(bulletPrefab2, transform.position, transform.rotation);
                bulletGo2.transform.LookAt(target);
                break;
            case 3:
                GameObject bulletGo3 = Instantiate(bulletPrefab3, transform.position, transform.rotation);
                bulletGo3.transform.LookAt(target);
                break;
        }
    }
}
