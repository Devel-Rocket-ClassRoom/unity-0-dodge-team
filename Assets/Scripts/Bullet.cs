using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    public float speed = 8f;

    public Rigidbody rigidbody;

    private void Start()
    {
        DeleteBullet.interactive += DestroyBullet; // DeleteBullet의 이벤트에 탄환 삭제 메서드 등록
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.linearVelocity = transform.forward * speed;


        Destroy(gameObject, 3f);
    }

    private void OnDestroy() // 현재 객체가 사라지면 이벤트 등록 해제
    {
        DeleteBullet.interactive -= DestroyBullet; 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.TakeDamage();
        }
    }

    public void DestroyBullet() // 현재 탄환 객체 삭제하는 메서드
    {
        Destroy(gameObject);
    }
}
