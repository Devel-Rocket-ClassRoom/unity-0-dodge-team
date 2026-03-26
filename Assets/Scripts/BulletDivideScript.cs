using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using static UnityEngine.GraphicsBuffer;

public class BulletDivideScript : MonoBehaviour
{
    [SerializeField]
    public float speed = 8f;

    public GameObject bulletPrefab;

    public float timeAfterSpawn;


    private Rigidbody rigidbody1;

    private void Start()
    {
        DeleteBullet.interactive += DestroyBullet; // DeleteBullet의 이벤트에 탄환 삭제 메서드 등록
        rigidbody1 = GetComponent<Rigidbody>();
        rigidbody1.linearVelocity = transform.forward * speed;

    }


    private void OnDestroy() // 현재 객체가 사라지면 이벤트 등록 해제
    {
        DeleteBullet.interactive -= DestroyBullet; 
    }

    private void Update()
    {

        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn >= 1f)
        {
            DivideBullet();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.TakeDamage();
        }
    }


    public void DivideBullet()
    {
        
        // 분할탄
        GameObject bullet1 = Instantiate(bulletPrefab, transform.position, transform.rotation);
        GameObject bullet2 = Instantiate(bulletPrefab, transform.position, transform.rotation);
        GameObject bullet3 = Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet1.transform.Rotate(0f, 15f, 0f);
        bullet3.transform.Rotate(0f, -15f, 0f);
        Destroy(bullet1, 1f);
        Destroy(bullet2, 1f);
        Destroy(bullet3, 1f);
        Destroy(gameObject);

    }

    public void DestroyBullet() // 현재 탄환 객체 삭제하는 메서드
    {
        Destroy(gameObject);
    }
}
