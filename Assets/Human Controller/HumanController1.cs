using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Collider))]
public class HumanController1 : MonoBehaviour
{   
    CharacterController controller;
    Animator animator;
    
    public float minSpeed = 0;
    public float maxSpeed = 0;
    
    public float speed = 0;
    public float runSpeed = 0;
    public float defaultSpeed = 0;
    public float bootsMultiplier = 0;
    
    public ParticleSystem runParticle;
    public ParticleSystem jumpParticle;
    
    public float jumpCount = 0;
    public float jumpMax = 0;

    private bool isJumping = false;
    
    // public GameObject hitboxPrefab;
    // public Transform spawnPoint;
    //
    // public GameObject attacker;
    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        
        animator.applyRootMotion = false;
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Kick");
            StartCoroutine(KickSpawn());
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            animator.SetTrigger("Dance");
        }

        Debug.Log("isGrounded: " + controller.isGrounded + " | isJumping: " + isJumping);

        if (Input.GetKey(KeyCode.Space))
        {
            animator.SetTrigger("Jump");
        }

        if (Input.GetKey(KeyCode.M))
        {
            animator.SetTrigger("Jump2nd");
        }
        
        // if (jumpCount < jumpMax)
        // {
        //     if (Input.GetKeyDown(KeyCode.Space))
        //     {
        //         animator.ResetTrigger("Dance");
        //         animator.SetBool("isRunning", false);
        //         animator.SetBool("isWalking", false);
        //         animator.ResetTrigger("Kick");
        //         animator.ResetTrigger("Walk");
        //     
        //         isJumping = true;
        //     
        //         animator.Play("Jump", 0, 0f);
        //
        //         jumpCount += 1;
        //     }
        // }
        // else if (jumpCount >= jumpMax)
        // {
        //     isJumping = false;
        // }
        //
        // if (isJumping && controller.isGrounded)
        // {
        //     jumpParticle.Play();
        //     isJumping = false;
        // }

        Vector3 move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        if (move.magnitude > 0)
        {
            animator.SetBool("isWalking", true);
            
            Quaternion toRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, Time.deltaTime * speed);
            
            // controller.Move(move.normalized * speed * Time.deltaTime);

            if (Input.GetKey(KeyCode.LeftShift))
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isRunning", true);
                speed = runSpeed;

                if (!runParticle.isPlaying)
                {
                    runParticle.Play();
                }
            }
            else
            {
                speed = Random.Range(minSpeed, maxSpeed);
            }
            
            float finalSpeed = speed * bootsMultiplier;
            controller.Move(move.normalized * finalSpeed * Time.deltaTime);
            Debug.Log("Final Speed: " + finalSpeed);
        }
        else
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isRunning", false);
            if (runParticle.isPlaying)
            {
                runParticle.Stop();
            }
        }

        if (!controller.isGrounded)
        {
            controller.Move(Vector3.down * 9.81f * Time.deltaTime);
        }
        else
        {
            controller.Move(Vector3.zero);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Boots"))
        {
            StartCoroutine(TriggerBootsSpeed());
            // StartCoroutine(TriggerBootsScale());
        }
    }
    IEnumerator TriggerBootsSpeed()
    {
        bootsMultiplier = 3f;
        yield return new WaitForSeconds(10f);
        bootsMultiplier = 1f;
    }
    // IEnumerator TriggerBootsScale()
    // {
    //     transform.localScale *= 3;
    //     yield return new WaitForSeconds(10f);
    //     transform.localScale = Vector3.one;
    // }

    IEnumerator KickSpawn()
    {
        yield return new WaitForSeconds(0.5f);
        // CreateHitbox();
    }
    
    // public void CreateHitbox()
    // {
    //     GameObject hb = Instantiate(hitboxPrefab, spawnPoint.position, spawnPoint.rotation);
    // }
    
    public void PlayJumpParticle()
    {
        if (jumpParticle != null)
        {
            jumpParticle.Play();
        }
    }
    public void OnJumpLand()
    {
        jumpParticle.Play();
        isJumping = false;
    }
}
