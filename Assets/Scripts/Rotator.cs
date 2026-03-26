using UnityEngine;
using System.Collections;

public class Rotator : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed;

    private void Start()
    {
        rotationSpeed = 60f;
        SlowRotate.interactive += Slow; // 이벤트 등록
    }

    private void OnDestroy() // 이벤트 등록 해제
    {
        SlowRotate.interactive -= Slow;
    }

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    public void Slow()
    {
        StartCoroutine(IndependentSlowRoutine(20f, 3f));
    }

    private IEnumerator IndependentSlowRoutine(float amount, float duration)
    {
        // 1. amount 값만큼 속도 감소
        rotationSpeed -= amount;

        // 2. 정확히 자신만의 3초를 기다림 (메서드 호출될때마다 고유하게 가지는 3초)
        yield return new WaitForSeconds(duration);

        // 3. 속도 다시 복구
        rotationSpeed += amount;
    }
}
