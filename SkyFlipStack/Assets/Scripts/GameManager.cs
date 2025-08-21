using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game Objects")]
    public GameObject currentPlatform;
    public GameObject previousPlatform;

    [Header("Game Settings")]
    public float moveSpeed = 2f;
    public float moveRange = 3f;
    public float stackBounceAmount = 0.2f;
    public float stackBounceSpeed = 5f;
    private float speedIncreaseRate = 0.02f;
    private int perfectStreakCount = 0;

    [Header("Score")]
    public int score = 0;
    public int highScore = 0;
    private float lastPlatformPosition;
    private bool isMovingOnX = true;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject gameOverPanel;
    public GameObject gameUi;
    public TextMeshProUGUI finalScoreText;
    public GameObject startPanel;

    [Header("Colors")]
    public Color[] platformColors;
    private int currentColorIndex = 0;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip dropSound;
    public AudioClip perfectSound;
    public AudioClip gameOverSound;

    private bool isGameActive = false;
    private bool isMovingRight = true;
    private Vector3 lastPlatformSize;
    private Vector3 lastPlatformFullPosition;
    private CameraController cameraController;

    [Header("GameOver View")]
    [Range(1f, 3f)] public float gameOverZoomOut = 1.6f; // 1.6-2.0 par chhota dikhai dega

    // Tower bounds (for perfect centering at Game Over)
    private float towerMinY, towerMaxY;
    private float towerMinX, towerMaxX;
    private float towerMinZ, towerMaxZ;

    void Start()
    {
        Application.targetFrameRate = 60;

        // Setup Physics Layers to prevent falling pieces from affecting tower
        Physics.IgnoreLayerCollision(8, 9);

        // Find or create camera controller
        if (Camera.main != null)
        {
            cameraController = Camera.main.GetComponent<CameraController>();
            if (cameraController == null)
            {
                cameraController = Camera.main.gameObject.AddComponent<CameraController>();
                Debug.Log("CameraController added to Main Camera");
            }
        }

        // Load high score
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (highScoreText != null)
            highScoreText.text = "Best: " + highScore.ToString();

        // Set default colors if none assigned
        if (platformColors == null || platformColors.Length == 0)
        {
            platformColors = new Color[] {
                new Color(1f, 0.7f, 0.7f),     // Pastel Red
                new Color(0.7f, 0.9f, 1f),     // Pastel Blue
                new Color(0.7f, 1f, 0.7f),     // Pastel Green
                new Color(1f, 1f, 0.7f),       // Pastel Yellow
                new Color(0.9f, 0.7f, 1f),     // Pastel Purple
                new Color(1f, 0.85f, 0.7f),    // Pastel Orange
                new Color(1f, 0.7f, 0.9f)      // Pastel Pink
            };
        }

        InitializeGame();
    }

    void InitializeGame()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (startPanel != null)
            startPanel.SetActive(true);

        // Create base platform
        previousPlatform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        previousPlatform.transform.position = new Vector3(0, 0, 0);
        previousPlatform.transform.localScale = new Vector3(3, 0.5f, 3);
        previousPlatform.GetComponent<Renderer>().material.color = platformColors[0];
        previousPlatform.name = "BasePlatform";
        previousPlatform.layer = 8; // Tower layer

        // Make base completely immovable
        Rigidbody baseRb = previousPlatform.AddComponent<Rigidbody>();
        baseRb.isKinematic = true;
        baseRb.useGravity = false;
        baseRb.constraints = RigidbodyConstraints.FreezeAll;

        lastPlatformSize = previousPlatform.transform.localScale;
        lastPlatformFullPosition = previousPlatform.transform.position;
        lastPlatformPosition = previousPlatform.transform.position.x;

        // Start with X axis movement
        isMovingOnX = true;

        // Init tower bounds from base
        Vector3 bp = previousPlatform.transform.position;
        Vector3 be = previousPlatform.transform.localScale * 0.5f;
        towerMinX = bp.x - be.x; towerMaxX = bp.x + be.x;
        towerMinY = bp.y - be.y; towerMaxY = bp.y + be.y;
        towerMinZ = bp.z - be.z; towerMaxZ = bp.z + be.z;
    }

    public void StartGame()
    {
        if (startPanel != null)
            startPanel.SetActive(false);
        if (gameUi != null)
            gameUi.SetActive(true);

        isGameActive = true;
        score = 0;
        moveSpeed = 2f;
        UpdateScore();
        SpawnNewPlatform();
    }

    void Update()
    {
        if (!isGameActive) return;

        if (currentPlatform != null)
        {
            MovePlatform();
        }

        if (Input.GetMouseButtonDown(0) && currentPlatform != null)
        {
            DropPlatform();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    void MovePlatform()
    {
        float movement = moveSpeed * Time.deltaTime;

        if (isMovingOnX)
        {
            if (isMovingRight)
            {
                currentPlatform.transform.position += new Vector3(movement, 0, 0);
                if (currentPlatform.transform.position.x > moveRange)
                {
                    currentPlatform.transform.position = new Vector3(
                        moveRange,
                        currentPlatform.transform.position.y,
                        currentPlatform.transform.position.z
                    );
                    isMovingRight = false;
                }
            }
            else
            {
                currentPlatform.transform.position -= new Vector3(movement, 0, 0);
                if (currentPlatform.transform.position.x < -moveRange)
                {
                    currentPlatform.transform.position = new Vector3(
                        -moveRange,
                        currentPlatform.transform.position.y,
                        currentPlatform.transform.position.z
                    );
                    isMovingRight = true;
                }
            }
        }
        else
        {
            if (isMovingRight)
            {
                currentPlatform.transform.position += new Vector3(0, 0, movement);
                if (currentPlatform.transform.position.z > moveRange)
                {
                    currentPlatform.transform.position = new Vector3(
                        currentPlatform.transform.position.x,
                        currentPlatform.transform.position.y,
                        moveRange
                    );
                    isMovingRight = false;
                }
            }
            else
            {
                currentPlatform.transform.position -= new Vector3(0, 0, movement);
                if (currentPlatform.transform.position.z < -moveRange)
                {
                    currentPlatform.transform.position = new Vector3(
                        currentPlatform.transform.position.x,
                        currentPlatform.transform.position.y,
                        -moveRange
                    );
                    isMovingRight = true;
                }
            }
        }
    }

    void DropPlatform()
    {
        Rigidbody rb = currentPlatform.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }

        StartCoroutine(ProcessPlatformDrop());
    }

    IEnumerator ProcessPlatformDrop()
    {
        yield return new WaitForSeconds(0.1f);

        float overlap = GetOverlapAmount();

        if (overlap <= 0)
        {
            StartCoroutine(GameOver());
            yield break;
        }

        // Lock the platform
        LockPlatform(currentPlatform);

        float difference;

        if (isMovingOnX)
        {
            difference = currentPlatform.transform.position.x - lastPlatformFullPosition.x;
        }
        else
        {
            difference = currentPlatform.transform.position.z - lastPlatformFullPosition.z;
        }

        if (Mathf.Abs(difference) < 0.1f)
        {
            perfectStreakCount++;
            score += 2;

            currentPlatform.transform.position = new Vector3(
                lastPlatformFullPosition.x,
                previousPlatform.transform.position.y + 0.5f,
                lastPlatformFullPosition.z
            );

            if (perfectSound != null)
                PlaySound(perfectSound);

            Debug.Log("PERFECT! Streak: " + perfectStreakCount);
        }
        else
        {
            perfectStreakCount = 0;
            score++;

            if (isMovingOnX)
            {
                float newWidth = lastPlatformSize.x - Mathf.Abs(difference);
                float newXPosition = lastPlatformFullPosition.x + (difference / 2f);

                CreateFallingPiece(difference, newWidth, true);

                currentPlatform.transform.localScale = new Vector3(
                    newWidth,
                    currentPlatform.transform.localScale.y,
                    lastPlatformSize.z
                );

                currentPlatform.transform.position = new Vector3(
                    newXPosition,
                    previousPlatform.transform.position.y + 0.5f,
                    lastPlatformFullPosition.z
                );

                lastPlatformSize = currentPlatform.transform.localScale;
            }
            else
            {
                float newDepth = lastPlatformSize.z - Mathf.Abs(difference);
                float newZPosition = lastPlatformFullPosition.z + (difference / 2f);

                CreateFallingPiece(difference, newDepth, false);

                currentPlatform.transform.localScale = new Vector3(
                    lastPlatformSize.x,
                    currentPlatform.transform.localScale.y,
                    newDepth
                );

                currentPlatform.transform.position = new Vector3(
                    lastPlatformFullPosition.x,
                    previousPlatform.transform.position.y + 0.5f,
                    newZPosition
                );

                lastPlatformSize = currentPlatform.transform.localScale;
            }

            lastPlatformFullPosition = currentPlatform.transform.position;
        }

        // Update tower bounds with this locked block
        UpdateTowerBoundsWith(currentPlatform.transform);

        PlaySound(dropSound);
        StartCoroutine(BounceEffect(currentPlatform));
        UpdateScore();

        if (cameraController != null)
        {
            cameraController.MoveToTarget(currentPlatform.transform.position.y);
        }

        if (currentPlatform.transform.localScale.x <= 0.3f ||
            currentPlatform.transform.localScale.z <= 0.3f)
        {
            StartCoroutine(GameOver());
            yield break;
        }

        previousPlatform = currentPlatform;
        currentPlatform = null;

        moveSpeed += speedIncreaseRate;
        isMovingOnX = !isMovingOnX;

        Invoke("SpawnNewPlatform", 0.5f);
    }

    void LockPlatform(GameObject platform)
    {
        if (platform == null) return;

        platform.layer = 8;

        Rigidbody rb = platform.GetComponent<Rigidbody>();
        if (rb == null)
            rb = platform.AddComponent<Rigidbody>();

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero; // agar error aaye to rb.velocity = Vector3.zero; use karna
            rb.angularVelocity = Vector3.zero;
        }

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        Collider col = platform.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = true;
        }
    }

    void CreateFallingPiece(float difference, float newSize, bool isXAxis)
    {
        GameObject fallingPiece = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fallingPiece.name = "FallingPiece";
        fallingPiece.layer = 9; // Falling layer - won't affect tower

        float fallingPieceSize = Mathf.Abs(difference);
        Vector3 piecePosition;
        Vector3 pieceScale;

        if (isXAxis)
        {
            float fallingPieceX = currentPlatform.transform.position.x +
                                  (newSize / 2f) + (fallingPieceSize / 2f);

            if (difference < 0)
            {
                fallingPieceX = currentPlatform.transform.position.x -
                               (newSize / 2f) - (fallingPieceSize / 2f);
            }

            piecePosition = new Vector3(
                fallingPieceX,
                currentPlatform.transform.position.y,
                currentPlatform.transform.position.z
            );

            pieceScale = new Vector3(
                fallingPieceSize,
                currentPlatform.transform.localScale.y,
                currentPlatform.transform.localScale.z
            );
        }
        else
        {
            float fallingPieceZ = currentPlatform.transform.position.z +
                                  (newSize / 2f) + (fallingPieceSize / 2f);

            if (difference < 0)
            {
                fallingPieceZ = currentPlatform.transform.position.z -
                               (newSize / 2f) - (fallingPieceSize / 2f);
            }

            piecePosition = new Vector3(
                currentPlatform.transform.position.x,
                currentPlatform.transform.position.y,
                fallingPieceZ
            );

            pieceScale = new Vector3(
                currentPlatform.transform.localScale.x,
                currentPlatform.transform.localScale.y,
                fallingPieceSize
            );
        }

        fallingPiece.transform.position = piecePosition;
        fallingPiece.transform.localScale = pieceScale;

        fallingPiece.GetComponent<Renderer>().material.color =
            currentPlatform.GetComponent<Renderer>().material.color;

        Rigidbody fallingRb = fallingPiece.AddComponent<Rigidbody>();
        fallingRb.mass = 1f;

        Vector3 pushForce;
        if (isXAxis)
        {
            pushForce = new Vector3(
                difference > 0 ? 2f : -2f,
                0,
                Random.Range(-0.5f, 0.5f)
            );
        }
        else
        {
            pushForce = new Vector3(
                Random.Range(-0.5f, 0.5f),
                0,
                difference > 0 ? 2f : -2f
            );
        }

        fallingRb.AddForce(pushForce, ForceMode.Impulse);
        fallingRb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);

        Destroy(fallingPiece, 2f);
    }

    float GetOverlapAmount()
    {
        if (isMovingOnX)
        {
            float currentLeft = currentPlatform.transform.position.x -
                               (currentPlatform.transform.localScale.x / 2f);
            float currentRight = currentPlatform.transform.position.x +
                                (currentPlatform.transform.localScale.x / 2f);

            float previousLeft = previousPlatform.transform.position.x -
                                (previousPlatform.transform.localScale.x / 2f);
            float previousRight = previousPlatform.transform.position.x +
                                 (previousPlatform.transform.localScale.x / 2f);

            float overlapLeft = Mathf.Max(currentLeft, previousLeft);
            float overlapRight = Mathf.Min(currentRight, previousRight);

            return overlapRight - overlapLeft;
        }
        else
        {
            float currentFront = currentPlatform.transform.position.z -
                                (currentPlatform.transform.localScale.z / 2f);
            float currentBack = currentPlatform.transform.position.z +
                               (currentPlatform.transform.localScale.z / 2f);

            float previousFront = previousPlatform.transform.position.z -
                                 (previousPlatform.transform.localScale.z / 2f);
            float previousBack = previousPlatform.transform.position.z +
                                (previousPlatform.transform.localScale.z / 2f);

            float overlapFront = Mathf.Max(currentFront, previousFront);
            float overlapBack = Mathf.Min(currentBack, previousBack);

            return overlapBack - overlapFront;
        }
    }

    void SpawnNewPlatform()
    {
        currentPlatform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        currentPlatform.name = "Platform_" + score + (isMovingOnX ? "_X" : "_Z");
        currentPlatform.layer = 0; // Default layer while moving

        Vector3 spawnPosition;
        if (isMovingOnX)
        {
            spawnPosition = new Vector3(
                moveRange,
                previousPlatform.transform.position.y + 0.5f,
                lastPlatformFullPosition.z
            );
            isMovingRight = false;
        }
        else
        {
            spawnPosition = new Vector3(
                lastPlatformFullPosition.x,
                previousPlatform.transform.position.y + 0.5f,
                -moveRange
            );
            isMovingRight = true;
        }

        currentPlatform.transform.position = spawnPosition;
        currentPlatform.transform.localScale = lastPlatformSize;

        Rigidbody rb = currentPlatform.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.mass = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        currentColorIndex = (currentColorIndex + 1) % platformColors.Length;
        currentPlatform.GetComponent<Renderer>().material.color = platformColors[currentColorIndex];
    }

    void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = "Score : " + score.ToString();

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            if (highScoreText != null)
                highScoreText.text = "Best: " + highScore.ToString();
        }
    }

    IEnumerator BounceEffect(GameObject platform)
    {
        if (platform == null) yield break;

        Vector3 originalScale = platform.transform.localScale;
        Vector3 targetScale = new Vector3(
            originalScale.x,
            originalScale.y - stackBounceAmount,
            originalScale.z
        );

        platform.transform.localScale = targetScale;

        float elapsed = 0;
        while (elapsed < 0.2f)
        {
            if (platform == null) yield break;

            platform.transform.localScale = Vector3.Lerp(
                targetScale,
                originalScale,
                elapsed / 0.2f
            );
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (platform != null)
            platform.transform.localScale = originalScale;
    }

    IEnumerator GameOver()
    {
        isGameActive = false;

        // Center and fit full tower
        ShowFullTower();

        PlaySound(gameOverSound);

        if (currentPlatform != null)
        {
            Rigidbody rb = currentPlatform.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = true;
                rb.isKinematic = false;
            }
        }

        yield return new WaitForSeconds(1f);

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + score.ToString();
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        if (gameUi != null)
            gameUi.SetActive(false);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // Update full bounds with any finalized (locked) block
    void UpdateTowerBoundsWith(Transform t)
    {
        Vector3 p = t.position;
        Vector3 e = t.localScale * 0.5f;

        float xMin = p.x - e.x, xMax = p.x + e.x;
        float yMin = p.y - e.y, yMax = p.y + e.y;
        float zMin = p.z - e.z, zMax = p.z + e.z;

        if (xMin < towerMinX) towerMinX = xMin;
        if (xMax > towerMaxX) towerMaxX = xMax;

        if (yMin < towerMinY) towerMinY = yMin;
        if (yMax > towerMaxY) towerMaxY = yMax;

        if (zMin < towerMinZ) towerMinZ = zMin;
        if (zMax > towerMaxZ) towerMaxZ = zMax;
    }

    // Perfect centering + proper fit (height and width) in orthographic
    void ShowFullTower()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        // 1) Bounds center and corners
        Vector3 min = new Vector3(towerMinX, towerMinY, towerMinZ);
        Vector3 max = new Vector3(towerMaxX, towerMaxY, towerMaxZ);
        Vector3 center = (min + max) * 0.5f;

        Vector3[] corners = new Vector3[8];
        corners[0] = new Vector3(min.x, min.y, min.z);
        corners[1] = new Vector3(max.x, min.y, min.z);
        corners[2] = new Vector3(min.x, max.y, min.z);
        corners[3] = new Vector3(min.x, min.y, max.z);
        corners[4] = new Vector3(max.x, max.y, min.z);
        corners[5] = new Vector3(min.x, max.y, max.z);
        corners[6] = new Vector3(max.x, min.y, max.z);
        corners[7] = new Vector3(max.x, max.y, max.z);

        // 2) Disable follow so we can position freely
        if (cameraController != null) cameraController.enabled = false;

        // 3) Move camera onto the line looking at center (no rotation change)
        Transform tr = cam.transform;
        float depth = Vector3.Dot(tr.position - center, tr.forward); // keep same forward distance
        tr.position = center + tr.forward * depth;                   // now center is screen-center

        // 4) Orthographic fit by projecting bounds on camera up/right
        Vector3 right = tr.right;
        Vector3 up = tr.up;

        float halfH = 0f; // vertical extent in view
        float halfW = 0f; // horizontal extent in view

        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 d = corners[i] - center;
            halfH = Mathf.Max(halfH, Mathf.Abs(Vector3.Dot(d, up)));
            halfW = Mathf.Max(halfW, Mathf.Abs(Vector3.Dot(d, right)));
        }

        float pad = 0.6f; // extra breathing room
        cam.orthographic = true;

        // Tight size needed to fit both height and width
        float neededSize = Mathf.Max(halfH + pad, (halfW + pad) / Mathf.Max(cam.aspect, 0.01f));

        // Zoom-out multiplier (makes tower smaller)
        cam.orthographicSize = neededSize * gameOverZoomOut;
    }
}