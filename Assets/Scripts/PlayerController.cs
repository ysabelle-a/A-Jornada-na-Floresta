
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Climbing")]
    public float climbSpeed = 4f;
    public float climbHorizontalSpeed = 2f;

    [Header("Animation")]
    public float animationSpeed = 0.12f;

    [Header("Lives")]
    public int lives = 3;
    public float invulnerabilityTime = 1f;

    [Header("Score")]
    public int score = 0;
    public int pointsPerCollectible = 10;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Sprite[] idleFrames;
    private Sprite[] walkFrames;
    private Sprite[] jumpFrames;
    private Sprite[] fallFrames;
    private Sprite[] currentFrames;

    private float horizontal;
    private float verticalInput;

    private bool isGrounded;
    private bool isRunning;
    private bool isClimbing;
    private bool canClimb;

    private bool gameOver;
    private bool gameWon;
    private bool levelComplete;

    private float originalGravityScale;

    private int currentFrame;
    private float animationTimer;
    private float nextDamageTime;

    private GUIStyle hudStyle;
    private GUIStyle messageStyle;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (rb == null || spriteRenderer == null)
        {
            Debug.LogError(
                "Player precisa de Rigidbody2D e SpriteRenderer!"
            );

            enabled = false;
            return;
        }

        originalGravityScale = rb.gravityScale;

        idleFrames = LoadFrames("idle");
        walkFrames = LoadFrames("walk");
        jumpFrames = LoadFrames("jump");
        fallFrames = LoadFrames("fall");

        SetAnimation(idleFrames);
    }

    Sprite[] LoadFrames(string animationName)
    {
        Sprite[] frames = Resources.LoadAll<Sprite>(
            "Player/" + animationName
        );

        Array.Sort(frames, (a, b) =>
            string.Compare(
                a.name,
                b.name,
                StringComparison.Ordinal
            )
        );

        if (frames.Length == 0)
        {
            Debug.LogError(
                "Animação não encontrada: " + animationName
            );
        }

        return frames;
    }

    void Update()
    {
        if (gameOver || gameWon || levelComplete ||
            Keyboard.current == null)
            return;

        horizontal = 0f;
        verticalInput = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            horizontal = -1f;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            horizontal = 1f;
        }

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            verticalInput = 1f;
        }

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            verticalInput = -1f;
        }

        isRunning =
            Keyboard.current.leftShiftKey.isPressed ||
            Keyboard.current.rightShiftKey.isPressed;

        if (horizontal != 0)
        {
            spriteRenderer.flipX = horizontal < 0;
        }

        // Começar a escalar ao pressionar para cima ou para baixo
        if (canClimb && verticalInput != 0 && !isClimbing)
        {
            StartClimbing();
        }

        // Pular normalmente ou sair da escalada com um pulo
        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            (isGrounded || isClimbing))
        {
            if (isClimbing)
            {
                StopClimbing();
            }

            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            isGrounded = false;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayJump();
        }

        UpdateAnimation();

        if (transform.position.y < -10f)
        {
            lives = 0;
            GameOver();
        }
    }

    void FixedUpdate()
    {
        if (rb == null || gameOver || gameWon || levelComplete)
            return;

        // Movimento durante a escalada
        if (isClimbing)
        {
            rb.linearVelocity = new Vector2(
                horizontal * climbHorizontalSpeed,
                verticalInput * climbSpeed
            );

            return;
        }

        // Movimento normal
        float speed = isRunning ? runSpeed : walkSpeed;

        rb.linearVelocity = new Vector2(
            horizontal * speed,
            rb.linearVelocity.y
        );
    }

    void StartClimbing()
    {
        isClimbing = true;
        isGrounded = false;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        Debug.Log("Personagem começou a escalar!");
    }

    void StopClimbing()
    {
        isClimbing = false;

        rb.gravityScale = originalGravityScale;

        Debug.Log("Personagem saiu da escalada!");
    }

    void LateUpdate()
    {
        if (gameOver || gameWon)
            return;

        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            Vector3 cameraPosition =
                mainCamera.transform.position;

            mainCamera.transform.position = new Vector3(
                transform.position.x,
                cameraPosition.y,
                cameraPosition.z
            );
        }
    }

    void UpdateAnimation()
    {
        if (isClimbing)
        {
            SetAnimation(walkFrames);
        }
        else if (!isGrounded)
        {
            SetAnimation(
                rb.linearVelocity.y > 0.1f
                    ? jumpFrames
                    : fallFrames
            );
        }
        else if (horizontal != 0)
        {
            SetAnimation(walkFrames);
        }
        else
        {
            SetAnimation(idleFrames);
        }

        if (currentFrames == null ||
            currentFrames.Length == 0)
            return;

        float speed = animationSpeed;

        if (isRunning && isGrounded && horizontal != 0)
        {
            speed *= 0.65f;
        }

        animationTimer += Time.deltaTime;

        if (animationTimer >= speed)
        {
            animationTimer = 0f;

            currentFrame =
                (currentFrame + 1) % currentFrames.Length;

            spriteRenderer.sprite =
                currentFrames[currentFrame];
        }
    }

    void SetAnimation(Sprite[] frames)
    {
        if (frames == null ||
            frames.Length == 0 ||
            currentFrames == frames)
            return;

        currentFrames = frames;
        currentFrame = 0;
        animationTimer = 0f;

        spriteRenderer.sprite = currentFrames[0];
    }

    bool IsValidGround(Collision2D collision)
    {
        return collision.gameObject.CompareTag("Ground") ||
               collision.gameObject.name == "BushPlatform";
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (isClimbing || !IsValidGround(collision))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (IsValidGround(collision))
        {
            isGrounded = false;
        }
    }

    // SOMENTE OS INIMIGOS CAUSAM DANO
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name != "Enemy")
            return;

        if (Time.time < nextDamageTime || lives <= 0)
            return;

        lives--;

        nextDamageTime =
            Time.time + invulnerabilityTime;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayDamage();

        Debug.Log("Inimigo atingiu o jogador!");
        Debug.Log("Vidas restantes: " + lives);

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Climbable")
        {
            canClimb = true;
        }

        if (other.gameObject.name == "Collectible")
        {
            score += pointsPerCollectible;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayCollect();

            Destroy(other.gameObject);

            Debug.Log("Pontuação: " + score);
        }

        if (other.gameObject.name == "Finish" &&
            !levelComplete && !gameOver && !gameWon)
        {
            levelComplete = true;
            horizontal = 0f;

            StopClimbing();

            rb.linearVelocity = Vector2.zero;

            LevelGenerator generator =
                FindFirstObjectByType<LevelGenerator>();

            if (generator != null)
            {
                generator.CompleteLevel();
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.name == "Climbable")
        {
            canClimb = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.name == "Climbable")
        {
            canClimb = false;

            if (isClimbing)
            {
                StopClimbing();
            }
        }
    }

    public void PrepareNextLevel()
    {
        StopClimbing();

        canClimb = false;
        gameOver = false;
        gameWon = false;
        levelComplete = false;

        horizontal = 0f;
        verticalInput = 0f;
        isGrounded = false;

        rb.linearVelocity = Vector2.zero;

        transform.position = new Vector3(0f, 0f, 0f);

        Debug.Log("Próxima fase iniciada!");
    }

    public void WinGame()
    {
        StopClimbing();

        gameWon = true;
        levelComplete = true;

        rb.linearVelocity = Vector2.zero;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayVictory();

        Debug.Log("PARABÉNS! VOCÊ TERMINOU O JOGO!");
    }

    void GameOver()
    {
        StopClimbing();

        gameOver = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("GAME OVER!");
    }

    void OnGUI()
    {
        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.label);

            hudStyle.fontSize = 24;
            hudStyle.fontStyle = FontStyle.Bold;
            hudStyle.normal.textColor = Color.white;

            messageStyle = new GUIStyle(GUI.skin.label);

            messageStyle.fontSize = 42;
            messageStyle.fontStyle = FontStyle.Bold;
            messageStyle.alignment = TextAnchor.MiddleCenter;
            messageStyle.normal.textColor = Color.yellow;
        }

        LevelGenerator generator =
            FindFirstObjectByType<LevelGenerator>();

        int level =
            generator != null ? generator.currentLevel : 1;

        GUI.Label(
            new Rect(20, 20, 250, 40),
            "Vidas: " + lives,
            hudStyle
        );

        GUI.Label(
            new Rect(20, 55, 300, 40),
            "Pontos: " + score,
            hudStyle
        );

        GUI.Label(
            new Rect(20, 90, 250, 40),
            "Fase: " + level + "/3",
            hudStyle
        );

        if (gameOver)
        {
            GUI.Label(
                new Rect(
                    0,
                    Screen.height / 2 - 50,
                    Screen.width,
                    100
                ),
                "GAME OVER",
                messageStyle
            );
        }

        if (gameWon)
        {
            GUI.Label(
                new Rect(
                    0,
                    Screen.height / 2 - 50,
                    Screen.width,
                    100
                ),
                "VOCE VENCEU!",
                messageStyle
            );
        }
    }
}
