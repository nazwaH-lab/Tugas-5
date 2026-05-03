using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public Transform pointA;
    public Transform pointB;

    private Rigidbody2D rb;
    private Vector2 target;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        target = pointB.position;
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        Vector2 currentPosition = rb.position;

        // Gerak pakai Rigidbody2D
        Vector2 newPosition = Vector2.MoveTowards(currentPosition, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);

        // Arah gerak
        Vector2 direction = target - currentPosition;

        // Flip (rotasi kiri-kanan)
        if (direction.x > 0)
            transform.localScale = new Vector2(1, 1);
        else
            transform.localScale = new Vector2(-1, 1);

        // Ganti target
        if (Vector2.Distance(currentPosition, target) < 0.1f)
        {
            if (target == (Vector2)pointA.position)
                target = pointB.position;
            else
                target = pointA.position;
        }
    }
}