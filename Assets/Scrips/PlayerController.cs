using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float jumpForce = 10.0f;
    [SerializeField] private float laneSnapSpeed = 8.0f;

    [Header("Boundary")]
    [SerializeField] private float destroyAtX = 30f;

    private Rigidbody rb;
    private int currentLane = 1;
    private readonly float[] lanePositions = { 1.5f, -1.0f, -3.5f };

    public bool GameOver = false;
    public bool IsGrounded = true;
    public bool PowerUpActive = false;
    public bool CanJump = false; 
    [SerializeField] private Image PowerJump;
    [SerializeField] private Image PowerJumpBack;

    [Header("Score")]
    [SerializeField] private float scoreMultiplier = 1f;
    [SerializeField] private float bonusMultiplier = 2f;
    [SerializeField] private TextMeshProUGUI scoreText;
   

    private float score = 0f;
    private float timeAlive = 0f;
    private int lastBonusThreshold = 0;


    [Header("Components")]
    [SerializeField] private Animator anim;



    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Get the Rigidbody component attached to the player
        rb.linearDamping = 1f; // Add some drag to smooth out movement
        anim = GetComponent<Animator>(); // Get the Animator component for handling animations

        // Snap to middle lane on start
        Vector3 startPos = transform.position;
        startPos.z = lanePositions[currentLane];
        rb.MovePosition(startPos); 

      
    }

    void Update()
    {
        if (GameOver)
        {transform.Translate(Vector3.back * speed * Time.deltaTime);if (transform.position.x > destroyAtX){Destroy(gameObject); }
            return;}

        if (Input.GetKeyDown(KeyCode.A)) currentLane--;
        if (Input.GetKeyDown(KeyCode.D)) currentLane++;
        currentLane = Mathf.Clamp(currentLane, 0, 2);
         // Smoothly transition to the target lane on Z axis
            Vector3 targetPos = new Vector3(transform.position.x, transform.position.y, lanePositions[currentLane]);
            rb.MovePosition(Vector3.Lerp(rb.position, targetPos, Time.deltaTime * laneSnapSpeed));

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded && CanJump)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            IsGrounded = false;
            CanJump = false;
            anim.SetTrigger("Jump_trig");
        }

         timeAlive += Time.deltaTime;
        score += (scoreMultiplier + 1f) * Time.deltaTime;

        int currentThreshold = (int)(timeAlive / 10f);
        if (currentThreshold > lastBonusThreshold)
        {
            float bonus = bonusMultiplier * currentThreshold;
            score += bonus;
            lastBonusThreshold = currentThreshold;
        }

        if (scoreText != null)
        scoreText.text = "Score: " + (int)score + "\nDays: " + (int)(score / 100);
          if (GameOver) return;


        float alpha = CanJump ? 1f : 0.5f;
        float alphaBack = CanJump ? 1f : 0f;

        Color c = PowerJump.color;
        c.a = alpha;
        PowerJump.color = c;

        Color c1 = PowerJumpBack.color;
        c1.a = alphaBack;
        PowerJumpBack.color = c1;
       
    }


 public int GetScore() => (int)(score / 100);
   


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            IsGrounded = true;

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver = true;
            anim.SetBool("Death_b", true);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PowerUp"))
        {
            PowerUpActive = true;
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("JumpPowerUp"))
        {
            CanJump = true;
            Destroy(other.gameObject);
        }
    }
}