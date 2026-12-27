using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D rb;
    public float movespeed;
    public float pushForce;
    public float filpForce;
    public Transform bottomRight;
    public Transform bottomLeft;
    public List<Transform> corners;
    public int cornerCounter;
    public bool rotating;
    public Animator roll;
    public GameObject jetpackOff;
    public GameObject jetpackOn;
    public float fuel = 0;
    public float fuelRate = 1f;
    public GameObject collected = null;
    public GameObject JetPackFuel;
    public Image fuelUI;
    

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //roll = GetComponent<Animator>();
        bottomRight = corners[1];
        bottomLeft = corners[0];
        fuel = 0;

    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        rb.AddForce(Vector2.right * horizontal * movespeed * Time.deltaTime);
        if (horizontal > 0)
        {
            roll.SetBool("Right", true);
            roll.SetBool("Left", false);
            //if (rotating == false)
            //{
            //    rotating = true;
            //    //cornercounter needs to be updated and link/recursive the list!!!!
                
            //    cornerCounter++;
            //    transform.RotateAround(bottomRight.position,-Vector3.forward,60);
            //    if (cornerCounter == 4)
            //        cornerCounter = 0;
            //    bottomRight = corners[cornerCounter];
            //    Debug.Log(bottomRight.name);
            //}
        }
        if(horizontal < 0)
        {
            roll.SetBool("Left", true);
            roll.SetBool("Right", false);
        }
        if (horizontal == 0)
        {
            roll.SetBool("Right", false);
            roll.SetBool("Left", false);
            rotating = false;
        }

        if (fuel > 0)
        {
            fuelUI.fillAmount = fuel / 100;
            if ((Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow)))
            {
                jetpackOff.SetActive(false);
                jetpackOn.SetActive(true);
                rb.AddForce(Vector3.up + (transform.up * 2));
                fuel -= fuelRate * Time.deltaTime;
            }
            if ((Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.UpArrow)))
            {
                jetpackOff.SetActive(true);
                jetpackOn.SetActive(false);
            }
        }
        else
        {
            jetpackOff.SetActive(false);
            jetpackOn.SetActive(false);
        }


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == ("Lava"))
        {
            Invoke("ResetScene", 3f);
            gameObject.SetActive(false);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("FuelCan"))
        {
            fuel += 30;
            Destroy(collision.gameObject);
        }
       
        if (collision.gameObject.tag == ("Bounce Pad"))
        {
            Animator bouncePadAnimator = collision.gameObject.GetComponent<Animator>();
            bouncePadAnimator.SetTrigger("bounce");
            rb.AddForce(Vector2.up * pushForce, ForceMode2D.Impulse);
        }

        if (collision.gameObject.tag == ("Door") && collected != null )
        {
            Destroy(collision.gameObject);
            Destroy(collected);
        }
    }
    
    private void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void EquipJetpack(float amt)
    {
        jetpackOff.SetActive(true);
        JetPackFuel.SetActive(true);
        fuel = amt;
    }
}
