using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class BallController : MonoBehaviour
{
    [Header("Ball Settings")]
    public float startSpeed = 10f;
    public int lives = 3;
    public float minZVelocity = 2f; 

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text livesText;

    private Rigidbody rb;
    private int score = 0;
    private bool isRespawning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;

        LaunchBall();
        UpdateUI();
    }

    void LaunchBall()
    {
        Vector3 launchDir = new Vector3(Random.Range(-1f, 1f), 0, 1).normalized;
        rb.linearVelocity = launchDir * startSpeed;
    }

    void Update()
    {
        float currentSpeed = rb.linearVelocity.magnitude;
        if (Mathf.Abs(currentSpeed - startSpeed) > 0.01f)
            rb.linearVelocity = rb.linearVelocity.normalized * startSpeed;

        Vector3 v = rb.linearVelocity;
        if (Mathf.Abs(v.z) < 0.3f)
        {
            v.z = Mathf.Sign(v.z) * minZVelocity;
            rb.linearVelocity = v;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isRespawning) return;

        if (collision.gameObject.CompareTag("NormalWall"))
        {
            HandleBounce(collision);
        }
        else if (collision.gameObject.CompareTag("Paddle"))
        {
            HandlePaddleBounce(collision);
        }
        else if (collision.gameObject.CompareTag("DeathWall"))
        {
            StartCoroutine(HandleRespawn());
        }
    }

    void HandleBounce(Collision collision)
    {
        Vector3 normal = collision.contacts[0].normal;
        Vector3 reflected = Vector3.Reflect(rb.linearVelocity.normalized, normal);
        reflected.y = 0f;
        reflected.x += Random.Range(-0.03f, 0.03f);

        rb.linearVelocity = reflected.normalized * startSpeed;

        GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
        score++;
        UpdateUI();
    }

    void HandlePaddleBounce(Collision collision)
    {
        float hitOffset = transform.position.x - collision.transform.position.x;
        Vector3 newDir = new Vector3(hitOffset, 0, 1).normalized;

        if (newDir.z < 0)
            newDir.z = Mathf.Abs(newDir.z);

        rb.linearVelocity = newDir * startSpeed;
        transform.position += newDir * 0.2f;

        GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
        score++;
        UpdateUI();
    }

    System.Collections.IEnumerator HandleRespawn()
    {
        isRespawning = true;
        lives--;
        UpdateUI();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        GetComponent<Renderer>().enabled = false; 
        GetComponent<Collider>().enabled = false; 

        yield return new WaitForSeconds(0.2f);

        if (lives > 0)
        {
            transform.position = new Vector3(0, 0.5f, -3);
            GetComponent<Renderer>().enabled = true;
            GetComponent<Collider>().enabled = true;
            LaunchBall();
        }
        else
        {
            PlayerPrefs.SetInt("LastScore", score);
            PlayerPrefs.Save();
            SceneManager.LoadScene("GameOver");
        }

        isRespawning = false;
    }
    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score: " + score;
        if (livesText) livesText.text = "Lives: " + lives;
    }
}
