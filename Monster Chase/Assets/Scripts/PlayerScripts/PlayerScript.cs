using NUnit.Framework.Constraints;
using Unity.Collections;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public Image vignette;
    public AudioSource audioSource;
    public AudioClip walkSound;
    public AudioClip jumpSound;
    public AudioClip shootSound;
    public AudioClip enemyHitSound;
    public AudioClip playerHitSound;
    public AudioClip powerUpSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
        ToggleVignette(false);
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = walkSound;
        audioSource.loop = true;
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

            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            this.transform.Translate(moveSpeed * Time.deltaTime,0,0);
            animator.SetBool("Walk", true);
            spriteRenderer.flipX = false;

            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            audioSource.Stop();
            animator.SetBool("Walk", false);
        }
    }

    void JumpPlayer()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded == true)
        {
            audioSource.PlayOneShot(jumpSound);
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
                audioSource.PlayOneShot(playerHitSound);
                lives--;
                lives_tmp.SetText("Lives: {0}", lives);
                StartCoroutine(RedFlash());
                StartCoroutine(mainCamera.GetComponent<CameraScript>().Shake(0.12f, 0.08f));
            }
            Destroy(collision.gameObject);
        }
        
        if (collision.collider.CompareTag("Invincibility"))
        {
            audioSource.PlayOneShot(powerUpSound);
            isInvincible = true;
            Destroy(collision.gameObject);
            ToggleVignette(true);
            StartCoroutine(StartInvincibilityTimer());
            StartCoroutine(HeartbeatVignette());
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (isInvincible == false)
            {
                audioSource.PlayOneShot(playerHitSound);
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
            audioSource.PlayOneShot(shootSound);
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
        audioSource.PlayOneShot(enemyHitSound);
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
        ToggleVignette(false);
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

    public void ToggleVignette(bool enable)
    {
        Color color = vignette.color;
        color.a = enable ? 1f : 0f;
        vignette.color = color;
    }

    IEnumerator HeartbeatVignette()
    {
        while (isInvincible)
        {
            // First heartbeat (LUB)
            yield return StartCoroutine(PulseVignette(1f, 1f));

            yield return new WaitForSeconds(0.12f);

            // Pause before next heartbeat
            yield return new WaitForSeconds(0.2f);
        }

        ToggleVignette(false);
    }

    IEnumerator PulseVignette(float peakAlpha, float duration)
    {
        float elapsed = 0f;

        // Fade IN
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Color color = vignette.color;
            color.a = Mathf.Lerp(0f, peakAlpha, elapsed / duration);
            vignette.color = color;

            yield return null;
        }

        elapsed = 0f;

        // Fade OUT
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Color color = vignette.color;
            color.a = Mathf.Lerp(peakAlpha, 0f, elapsed / duration);
            vignette.color = color;

            yield return null;
        }
    }
}

