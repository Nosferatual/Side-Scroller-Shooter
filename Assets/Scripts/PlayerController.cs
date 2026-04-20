using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public Rigidbody2D theRB;

    public float moveSpeed;
    public float jumpForce;

    public Transform groundPoint;
    private bool isOnGround;
    public LayerMask whatIsGround;

    public Animator anim;

    public BulletController shotsToFire;
    public Transform ShotPoint;

    private bool canDoubleJump;

    public float dashSpeed, dashTime;
    private float  dashCounter;

    public SpriteRenderer theSR, afterImage;
    public float afterImageLifetime, timeBetweenAfterImages;
    private float afterImageCounter;
    public Color afterImageColor;

    public float waitAfterDashing;
    private float dashRechargeCounter;

    public GameObject standing, ball;
    public float waitToBall;
    private float ballCounter;
    public Animator ballAnim;

    public Transform bombPoint;
    public GameObject bomb;

    private PlayerAbilityTracker abilities;

    



    // Start is called before the first frame update
    void Start()
    {
        abilities = GetComponent<PlayerAbilityTracker>();
    }

    // Update is called once per frame
    void Update()
    {

        if(dashRechargeCounter > 0)
        {
            dashRechargeCounter -= Time.deltaTime;
        }
        else{

            //dash için if
        if(Input.GetButtonDown("Fire2") && standing.activeSelf && abilities.CanDash)
        {
            dashCounter = dashTime;

            ShowAfterImage();
        }

        }



        //DASH SAYICI
        if(dashCounter > 0)
        {
            dashCounter = dashCounter - Time.deltaTime;

            theRB.linearVelocity = new Vector2(dashSpeed* transform.localScale.x, theRB.linearVelocity.y);

            afterImageCounter -= Time.deltaTime;
            if(afterImageCounter <= 0)
            {
                ShowAfterImage();
            }

            dashRechargeCounter = waitAfterDashing;
        }
        else
        {

             //Move Sideways
        theRB.linearVelocity = new Vector2(Input.GetAxisRaw("Horizontal") * moveSpeed, theRB.linearVelocity.y);

        //handle directions
        if(theRB.linearVelocity.x < 0)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        } else if(theRB.linearVelocity.x > 0 )
        {
            transform.localScale = Vector3.one;
        }

       
        }

        // checking if ground touching
        isOnGround = Physics2D.OverlapCircle(groundPoint.position, .2f, whatIsGround );

        //jumping controles
        if(Input.GetButtonDown("Jump") && (isOnGround || (canDoubleJump && abilities.CanDoubleJump)))
        {
            // duble jump
            if(isOnGround)
            {
                canDoubleJump = true;
            }else
            {
                canDoubleJump = false;

                anim.SetTrigger("doubleJump");
            }
            

            theRB.linearVelocity = new Vector2(theRB.linearVelocity.x, jumpForce);
        }


        //ateş etme
        if(Input.GetButtonDown("Fire1"))
        {
            if(standing.activeSelf)
            {
                
            Instantiate(shotsToFire, ShotPoint.position, ShotPoint.rotation).moveDir = new Vector2(transform.localScale.x, 0);

            anim.SetTrigger("ShotFired");
                
            }else if(ball.activeSelf && abilities.CanDropBomb)
            {
                Instantiate(bomb, bombPoint.position, bombPoint.rotation);
            }

        }

        //ball mode
        if(!ball.activeSelf)
        {
            if(Input.GetAxisRaw("Vertical") <- .9f && abilities.CanBecomeBall)
            {
                ballCounter -= Time.deltaTime;
                if(ballCounter <= 0)
                {
                    ball.SetActive(true);
                    standing.SetActive(false);
                }
            }
            else
            {
                ballCounter = waitToBall;
            }

        }
        else{

            if(Input.GetAxisRaw("Vertical") > .9f)
            {
                ballCounter -= Time.deltaTime;
                if(ballCounter <= 0)
                {
                    ball.SetActive(false);
                    standing.SetActive(true);
                }
            }
            else
            {
                ballCounter = waitToBall;
            }
            
        }


        if(standing.activeSelf)
        {
            anim.SetBool("IsOnGround", isOnGround);
            anim.SetFloat("Speed", Mathf.Abs( theRB.linearVelocity.x));
        }

        if(ball.activeSelf)
        {
            ballAnim.SetFloat("Speed",Mathf.Abs( theRB.linearVelocity.x));
        }
        
    }

    public void ShowAfterImage()
    {
        SpriteRenderer image = Instantiate(afterImage, transform.position, transform.rotation);
        image.sprite = theSR.sprite;
        image.transform.localScale = transform.localScale;
        image.color = afterImageColor;

        Destroy(image.gameObject, afterImageLifetime);

        afterImageCounter = timeBetweenAfterImages;
    }

    
}
