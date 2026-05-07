using UnityEngine;

public class Move : MonoBehaviour

{
    [SerializeField] private float speed = 10.0f; // Speed at which the obstacles move
    [SerializeField] private PlayerController playerController; // Assign via Inspector or auto-find at runtime
    private float baseSpeed;
    private int lastSpeedMilestone = 0;
    public TagHandle Obstacle; // Reference to the obstacle's tag for collision detection

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        baseSpeed = speed;

        if (playerController == null)
        {
            var playerObject = GameObject.Find("Player");
            if (playerObject != null)
                playerController = playerObject.GetComponent<PlayerController>();
        }

    }

    // Update is called once per frame
    void Update()
    {
        UpdateSpeedByScore();
        transform.Translate(Vector3.right * speed * Time.deltaTime); // Move the obstacle to the right at the specified speed

        if (transform.position.x > 30) // Check if the obstacle has moved off-screen to the right
        {
            Destroy(gameObject); // Destroy the obstacle game object to free up resources
        }
    }

    private void UpdateSpeedByScore()
    {
        if (playerController == null)
            return;

        int currentScore = playerController.GetScore();
        int scoreMilestone = currentScore / 50;

        if (scoreMilestone > lastSpeedMilestone)
        {
            lastSpeedMilestone = scoreMilestone;
            speed = baseSpeed + (scoreMilestone * 5f);
        }
    }
}




