using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class GuidedBullet : MonoBehaviour
{
    [SerializeField]
    public float speed = 4f;
    
    private GameObject t;

    private Rigidbody rigidbody;

    private Transform target;
    private void Start()
    {
        DeleteBullet.interactive += DestroyBullet; // DeleteBullet의 이벤트에 탄환 삭제 메서드 등록
        t = GameObject.FindWithTag("Player"); 
        
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.linearVelocity = transform.forward * speed;

        Destroy(gameObject, 2f);
    }

    private void OnDestroy() // 현재 객체가 사라지면 이벤트 등록 해제
    {
        DeleteBullet.interactive -= DestroyBullet;
    }

    public void Update()
    {
        if (t != null)
        {
            target = t.transform;

            transform.LookAt(target);
            rigidbody.linearVelocity = transform.forward * speed;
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
    public void DestroyBullet() // 현재 탄환 객체 삭제하는 메서드
    {
        Destroy(gameObject);
    }
}
