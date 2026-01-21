using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 120f;

    private CharacterController controller;
    private Animator anim;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        bool moveForward = Input.GetKey(KeyCode.W);
        bool moveBackward = Input.GetKey(KeyCode.S);
        bool turnLeft = Input.GetKey(KeyCode.A);
        bool turnRight = Input.GetKey(KeyCode.D);
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        // Rotation
        if (turnLeft)
            transform.Rotate(Vector3.up * -rotationSpeed * Time.deltaTime);

        if (turnRight)
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // Movement
        if (moveForward || moveBackward)
        {
            float speed = isRunning ? runSpeed : walkSpeed;
            Vector3 direction = moveForward ? transform.forward : -transform.forward;

            controller.Move(direction * speed * Time.deltaTime);

            if (isRunning)
                anim.SetInteger("State", 2); // Run
            else
                anim.SetInteger("State", 1); // Walk
        }
        else
        {
            anim.SetInteger("State", 0); // Idle
        }
    }
}