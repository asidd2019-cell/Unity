using NUnit.Framework.Constraints;
using Unity.Collections;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    public float moveSpeed;
    public Animator animator;
    public float jumpForce;
    public bool isGrounded;
    public Rigidbody2D rigidbody2D;
    public SpriteRenderer spriteRenderer;
    public int lives;
    public TMP_Text lives_tmp;
    public TMP_Text scores_tmp;
    public TMP_Text invincibilityTimerText;
    public GameObject bulletObject;
    public GameObject invincibilityOrb;
    public GameObject mainCamera;
    public bool isBulletOnScreen;
    public int scores;
    public int lastInvincibilityScore;
    public bool isInvincible;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveSpeed = 6;
        isGrounded = true;
        isInvincible = false;
        animator = GetComponent<Animator>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        lives_tmp.SetText("Lives: {0}", lives);
        ScoreStatic.Score = scores;
        scores_tmp.SetText("Score: {0}", scores);
        invincibilityTimerText.SetText("");
        isBulletOnScreen = false;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        JumpPlayer();
        shootBullet();
        if (lives == 0)
        {
            SceneManager.LoadScene("GameOver");
        }
        GenerateInvincibilityOrb();
    }

    void MovePlayer()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            this.transform.Translate(-moveSpeed * Time.deltaTime,0,0);
            animator.SetBool("Walk", true);
            spriteRenderer.flipX = true;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            this.transform.Translate(moveSpeed * Time.deltaTime,0,0);
            animator.SetBool("Walk", true);
            spriteRenderer.flipX = false;
        }
        else
        {
            animator.SetBool("Walk", false);
        }
    }

    void JumpPlayer()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded == true)
        {
            rigidbody2D.linearVelocity = new Vector2(rigidbody2D.linearVelocity.x, jumpForce);
            animator.SetBool("Jump", true);
            isGrounded = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            animator.SetBool("Jump", false);
            isGrounded = true;
        }

        if (collision.collider.CompareTag("EnemyBullet"))
        {
            if (isInvincible == false)
            {
                lives--;
                lives_tmp.SetText("Lives: {0}", lives);
                StartCoroutine(RedFlash());
                StartCoroutine(mainCamera.GetComponent<CameraScript>().Shake(0.12f, 0.08f));
            }
            Destroy(collision.gameObject);
        }
        
        if (collision.collider.CompareTag("Invincibility"))
        {
            isInvincible = true;
            Destroy(collision.gameObject);
            StartCoroutine(StartInvincibilityTimer());
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (isInvincible == false)
            {
                lives--;
                lives_tmp.SetText("Lives: {0}", lives);
                StartCoroutine(RedFlash());
                StartCoroutine(mainCamera.GetComponent<CameraScript>().Shake(0.12f, 0.08f));
            }
            Destroy(other.gameObject);
        }
    }

    void shootBullet()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && isBulletOnScreen == false)
        {
            StartCoroutine(YellowFlash());
            if (spriteRenderer.flipX == true)
            {
                var bullet = Instantiate(bulletObject);
                bullet.transform.position = new Vector3(this.GetComponent<BoxCollider2D>().bounds.center.x + this.GetComponent<BoxCollider2D>().bounds.extents.x-1.5f,this.GetComponent<BoxCollider2D>().bounds.center.y,1);
                bullet.GetComponent<BulletScript>().movespeed = -8;
                bullet.GetComponent<BulletScript>().BulletHit += BulletHitEnemy;
                bullet.GetComponent<BulletScript>().EnemyHit += IncreaseScore;
            }
            else
            {
                var bullet = Instantiate(bulletObject);
                bullet.transform.position = new Vector3(this.GetComponent<BoxCollider2D>().bounds.center.x + this.GetComponent<BoxCollider2D>().bounds.extents.x+0.5f,this.GetComponent<BoxCollider2D>().bounds.center.y,1);
                bullet.GetComponent<BulletScript>().movespeed = 8;
                bullet.GetComponent<BulletScript>().BulletHit += BulletHitEnemy;
                bullet.GetComponent<BulletScript>().EnemyHit += IncreaseScore;
            }
            isBulletOnScreen = true;
        }
    }

    void BulletHitEnemy()
    {
        isBulletOnScreen = false;
    }

    void IncreaseScore()
    {
        scores=scores+1;
        ScoreStatic.Score = scores;
        scores_tmp.SetText("Score: {0}", scores);
    }

    void GenerateInvincibilityOrb()
    {
        if (scores % 5 == 0 && scores != 0 && scores != lastInvincibilityScore && isInvincible == false)
        {
            var orb = Instantiate(invincibilityOrb);
            lastInvincibilityScore = scores;
        }
    }

    IEnumerator StartInvincibilityTimer()
    {
        float timeRemaining = 20f;

        while (timeRemaining > 0)
        {
            invincibilityTimerText.text = "Invincibility: " + Mathf.Ceil(timeRemaining).ToString();

            yield return new WaitForSeconds(1f);

            timeRemaining -= 1f;
        }

        invincibilityTimerText.text = "";
        isInvincible = false;
        lastInvincibilityScore = scores;
    }

    IEnumerator RedFlash()
    {
        spriteRenderer.color = new Color(1f, 0.5f, 0.5f, 1f);

        yield return new WaitForSeconds(0.15f);

        spriteRenderer.color = Color.white;
    }

    IEnumerator YellowFlash()
    {
        spriteRenderer.color = new Color(1f, 1f, 0.7f, 1f);

        yield return new WaitForSeconds(0.15f);

        spriteRenderer.color = Color.white;
    }
}

