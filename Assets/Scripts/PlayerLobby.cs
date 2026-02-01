using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerLobby : MonoBehaviour
{
    public float horizontalMovement;
    public int carrots;
    public int healt = 100;
    public int stamina = 100;
    public float moveSpeed = 30f;
    public float jumpForce = 20f;
    public Image healthImage;
    public Image staminaImage;
    public Image KeysImage;
    public bool canJump=false;

    public Vector2 moveInput;

    private Rigidbody2D rb;
    private bool isGrounded;

    private SpriteRenderer spriteRender;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRender = GetComponent<SpriteRenderer>();
        StartCoroutine(MoreStamina());
    }


    void Update()
    {
        //float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity =moveInput* moveSpeed;

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded && canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        healthImage.fillAmount = healt / 100f;
        staminaImage.fillAmount = stamina / 100f;
        if(Input.GetKeyDown(KeyCode.F) ||Input.GetKeyDown(KeyCode.Space) && canJump)         //if Player presses F, stamina is used 
        {
            System.Random random = new System.Random();
            int randomNumber = random.Next(10,26);  //random stamina value 
            stamina -=randomNumber;                 //current stamina minus random value
            if (stamina <0)                         //if the new value is less than 0, it is =0
            {
                stamina=0;
            }
        }
        if (stamina <= 25)
            {
                moveSpeed = 2.5f;
            }
        else
            {
                moveSpeed = 10f;
            }



    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Damage")
        {
            healt -=100;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            StartCoroutine(BlinkRed());
            if (healt <= 0)
            {
                Die();
            }
        }

    }


    private IEnumerator BlinkRed()
    {
        spriteRender.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRender.color = Color.white;
    }
    private IEnumerator MoreStamina()
    {
        while (true)
        {
            if(stamina<100)
            {
                stamina+=1;
            }
            yield return new WaitForSeconds(1f);
        }

    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lobby");
    }
}
