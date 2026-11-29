using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f; // default speed
    private Rigidbody2D rb; // rigidbody for physics
    private Vector2 moveInput; // for directional input
    private Animator animator; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // assigns rb to the RigiBody2D attached to the object we are attaching this script to
        animator = GetComponent<Animator>(); // This is kinda like constructor, initalizing values for animator
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = moveInput * movementSpeed;  
    }

    public void Move(InputAction.CallbackContext context) // context kinda represnts user input I think
    {
        animator.SetBool("isWalking", true); // We get a input from user so isWalking = true

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }

        moveInput = context.ReadValue<Vector2>(); // Vector2 in readvalue seems to be mapping Vector2 given by player to our 
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);

    }
}
