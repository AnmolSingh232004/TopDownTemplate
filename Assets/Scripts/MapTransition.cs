using Unity.Cinemachine;
using UnityEngine;

public class MapTransition : MonoBehaviour
{

    [SerializeField]PolygonCollider2D mapBoundary; // Defines which mapBoundary is inputed in inspector
    CinemachineConfiner2D confiner;
    
    enum Direction {up, down, right, left} // Custom enum type with 4 allowed values
    [SerializeField] Direction direction; // Field holding 1 of those 4 values; chosen in Inspector
    [SerializeField] float posChange = 1.5f;

    private void Awake()
    {
        confiner = FindAnyObjectByType<CinemachineConfiner2D>(); // Finds current confiner's object
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) // Collision is with the player object this finds that 
        {
            confiner.BoundingShape2D = mapBoundary; // Updates current confiner's shaape(polygon) to assigned map boundary in trasnition
            updatePlayerLocation(collision.gameObject); // Since we know collision is with game object so we get that and pass it in
        }
    }

    private void updatePlayerLocation(GameObject player)
    {
        Vector3 currentPos = player.transform.position; // Gives players current position

        switch (direction)
        {
            case Direction.up: // Since direciton can only have up, down, right or left. We use switch here but we also mention class
                currentPos.y += posChange;
                break;
            case Direction.down:
                currentPos.y -= posChange;
                break;
            case Direction.right:
                currentPos.x += posChange;
                break;
            case Direction.left:
                currentPos.x -= posChange;
                break;
        }

        Vector3 newPos = currentPos; // Redundant but for better readiblity
        player.transform.position = newPos;
    }
}
