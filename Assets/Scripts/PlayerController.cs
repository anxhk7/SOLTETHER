using UnityEngine;

public class PlayerController : MonoBehaviour
{
  public float moveSpeed = 5f;
  public float minX = -8f, maxX = 8f;
  public float minY = -4f, maxY = 4f;

  private Rigidbody2D rb;
  private Vector2 movement;

  private void Start()
  {
    rb = GetComponent<Rigidbody2D>();
  }

  private void Update()
  {
    // Read input
    movement.x = Input.GetAxis("Horizontal"); // A/D or Arrow keys
    movement.y = Input.GetAxis("Vertical");   // W/S or Arrow keys
  }

  private void FixedUpdate()
  {
    // Apply movement
    rb.velocity = movement * moveSpeed;

    // Clamp position to bounds
    Vector3 pos = transform.position;
    pos.x = Mathf.Clamp(pos.x, minX, maxX);
    pos.y = Mathf.Clamp(pos.y, minY, maxY);
    transform.position = pos;
  }
}
