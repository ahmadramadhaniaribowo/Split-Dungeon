using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;
    Vector2 move;
    Vector2 lastMove;

    // Update is called once per frame
    void Update()
    {
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");

        if (move != Vector2.zero)
            lastMove = move;

        anim.SetFloat("Horizontal", move.x);
        anim.SetFloat("Vertical", move.y);
        anim.SetFloat("LastHorizontal", lastMove.x);
        anim.SetFloat("LastVertical", lastMove.y);
        anim.SetFloat("Speed", move.sqrMagnitude);
    }


    void FixedUpdate()
    {
        Vector2 normalizedMove = move.normalized;
        rb.MovePosition(rb.position + normalizedMove * speed * Time.fixedDeltaTime);

        if (move.x != 0) GetComponent<SpriteRenderer>().flipX = move.x < 0;
    }
}

