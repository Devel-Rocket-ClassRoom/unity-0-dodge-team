using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed = 8f;

    [SerializeField]
    private GameManger gameManager;

    [SerializeField]
    private int health;

    private Rigidbody rigidBody;
    private MeshRenderer render;

    private float noDamageTime;
    private float timer;
    private float slowTimer;
    private bool isSlow;
    private bool isDamaged;


    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        render = GetComponent<MeshRenderer>();
        health = 3;
        noDamageTime = 1f;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(h, 0f, v);
        //Debug.Log($"({h}, {v})");
        direction = Vector3.ClampMagnitude(direction, 1f);
        rigidBody.linearVelocity = direction * speed;
        noDamageTime += Time.deltaTime;
        timer += Time.deltaTime;

        if (isDamaged)
        {
            if (noDamageTime < 1f)
            {
                if (timer > 0.2f)
                {
                    timer = 0f;
                    render.enabled = !render.enabled;
                }
            }
            else if (noDamageTime >= 1f)
            {
                render.enabled = true;
                isDamaged = false;
            }
        }

        if (isSlow)
        {
            slowTimer += Time.deltaTime;

            if (slowTimer > 4f)
            {
                isSlow = false;
                speed = 8f;
            }
        }
    }

    public void TakeDamage()
    {
        if (noDamageTime > 1f)
        {
            noDamageTime = 0f;
            health -= 1;
            isDamaged = true;
        }

        if (health == 0)
        {
            Die();
        }
    }

    public void Die()
    {
        gameObject.SetActive(false);
        gameManager.EndGame();
    }

    public void Boost()
    {
        if (speed == 8f)
        {
            speed = 12f;
            isSlow = true;
        }
        else
        {
            slowTimer = 0f;
        }
    }

    public int GetHealth()
    {
        return health;
    }
}
