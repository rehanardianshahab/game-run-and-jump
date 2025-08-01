using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ClearSky;

public class PlayerScript : MonoBehaviour
{
    public float jump;
    public float speed;
    public GameObject world;
    private float Move;
    private Rigidbody2D rb;
    public int point = 0;

    // private bool canMove = true;
    // private bool canJump = true;

    private WizDemo1 animController;
    private PointsManagerScript pointManager;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    void Awake()
    {
        animController = GetComponent<WizDemo1>();
    }

    // Update is called once per frame
    void Update()
    {
        // if (canMove)
        // {
        //     Move = Input.GetAxis("Horizontal");
        //     rb.velocity = new Vector2(speed * Move, rb.velocity.y);
        // }

        // if (canJump && Input.GetButtonDown("Jump"))
        // {
        //     rb.AddForce(new Vector2(rb.velocity.x, jump));
        //     animController.Jump();
        // }

        // if (Input.GetKeyDown(KeyCode.H))
        // {
        //     animController.LookUp();
        // }

        // if (Input.GetKeyDown(KeyCode.G))
        // {
        //     animController.Die();
        // }

        // if (Input.GetKeyDown(KeyCode.F))
        // {
        //     StartCoroutine(AttackRoutine());
        // }
    }

    // IEnumerator AttackRoutine()
    // {
    //     canMove = false;
    //     canJump = false;

    //     rb.velocity = new Vector2(0, rb.velocity.y); // freeze posisi horizontal
    //     animController.Attack();

    //     yield return new WaitForSeconds(0.8f);

    //     canMove = true;
    //     canJump = true;
    // }
}
