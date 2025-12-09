using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Collider))]
public class HumanController : MonoBehaviour
{   
    CharacterController controller;
    Animator animator;
    public float speed = 0;
    public float maxSpeed = 0;
    public float defaultSpeed = 0;
    
    public ParticleSystem runParticle;
    public ParticleSystem jumpParticle;

    private bool isJumping = false;
    
    public GameObject hitboxPrefab;
    public Transform spawnPoint;
    
    public GameObject attacker;
    
    public AudioClip kickSound;
    private AudioSource audioSource;
    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        
        audioSource = GetComponent<AudioSource>();
        
        animator.applyRootMotion = false;
        // StartCoroutine(TriggerBoots());
        // StartCoroutine(KickSpawn());
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Kick");
            audioSource.PlayOneShot(kickSound);
            StartCoroutine(KickSpawn());
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            animator.SetTrigger("Dance");
        }

        Debug.Log("isGrounded: " + controller.isGrounded + " | isJumping: " + isJumping);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.ResetTrigger("Dance");
            animator.SetBool("isRunning", false);
            animator.SetBool("isWalking", false);
            animator.ResetTrigger("Kick");
            animator.ResetTrigger("Walk");
            
            isJumping = true;
            
            animator.Play("Jump", 0, 0f);
        }

        if (isJumping && controller.isGrounded)
        {
            jumpParticle.Play();
            isJumping = false;
        }

        Vector3 move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        if (move.magnitude > 0)
        {
            animator.SetBool("isWalking", true);
            
            Quaternion toRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, Time.deltaTime * speed);
            
            controller.Move(move.normalized * speed * Time.deltaTime);

            if (Input.GetKey(KeyCode.LeftShift))
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isRunning", true);
                speed = maxSpeed;

                if (!runParticle.isPlaying)
                {
                    runParticle.Play();
                }
            }
            else
            {
                speed = defaultSpeed;
            }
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
        StartCoroutine(TriggerBoots());
    }
    IEnumerator TriggerBoots()
    {
        speed = speed * 10;
        yield return new WaitForSeconds(10f);
        speed = defaultSpeed;
    }

    IEnumerator KickSpawn()
    {
        yield return new WaitForSeconds(0.5f);
        CreateHitbox();
    }
    
    public void CreateHitbox()
    {
        GameObject hb = Instantiate(hitboxPrefab, spawnPoint.position, spawnPoint.rotation);
    }
    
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
