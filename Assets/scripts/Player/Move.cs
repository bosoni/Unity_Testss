using UnityEngine;
using UnityEngine.InputSystem;

public class Move : MonoBehaviour
{
    private Anim anim;

    public float speed = 2;
    public float rotationSpeed = 300;
    public float jumpSpeed = 3;
    public float jumpButtonGracePeriod;

    private CharacterController characterController;
    private float ySpeed;
    private float originalStepOffset;
    private float? lastGroundedTime;
    private float? jumpButtonPressedTime;

    [HideInInspector]
    public bool moving = false, jumping = false;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Anim>();
        characterController = GetComponent<CharacterController>();
        originalStepOffset = characterController.stepOffset;
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        if (Singleton.instance.movingMode == Singleton.MovingMode.Axis)
            MoveAxis(horizontalInput, verticalInput);
        else
            MoveForward(horizontalInput, verticalInput);

        anim?.SetAnim("IsJumping", jumping);
        if (!jumping)
            anim?.SetAnim("IsMoving", moving);


    }

    void MoveAxis(float horizontalInput, float verticalInput)
    {
        Vector3 movementDirection = new Vector3(horizontalInput, 0, verticalInput);
        float magnitude = Mathf.Clamp01(movementDirection.magnitude) * speed;
        movementDirection.Normalize();

        ySpeed += Physics.gravity.y * Time.deltaTime;

        if (characterController.isGrounded)
        {
            lastGroundedTime = Time.time;
            jumping = false;
        }

        if (Input.GetButtonDown("Jump"))
        {
            jumpButtonPressedTime = Time.time;
            jumping = true;
        }

        if (Time.time - lastGroundedTime <= jumpButtonGracePeriod)
        {
            characterController.stepOffset = originalStepOffset;
            ySpeed = -0.5f;

            if (Time.time - jumpButtonPressedTime <= jumpButtonGracePeriod)
            {
                ySpeed = jumpSpeed;
                jumpButtonPressedTime = null;
                lastGroundedTime = null;
            }
        }
        else
        {
            characterController.stepOffset = 0;
        }

        Vector3 velocity = movementDirection * magnitude;
        velocity.y = ySpeed;

        characterController.Move(velocity * Time.deltaTime);

        if (movementDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(movementDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
            moving = true;
        }
        else
        {
            moving = false;
        }
    }

    void MoveForward(float horizontalInput, float verticalInput)
    {
        Vector3 movement = characterController.transform.forward * verticalInput * speed;
        characterController.transform.Rotate(Vector3.up * horizontalInput * Time.deltaTime * rotationSpeed);

        ySpeed += Physics.gravity.y * Time.deltaTime;

        if (characterController.isGrounded)
        {
            lastGroundedTime = Time.time;
            jumping = false;
        }

        if (Input.GetButtonDown("Jump"))
        {
            jumpButtonPressedTime = Time.time;
            jumping = true;
        }

        if (Time.time - lastGroundedTime <= jumpButtonGracePeriod)
        {
            characterController.stepOffset = originalStepOffset;
            ySpeed = -0.5f;

            if (Time.time - jumpButtonPressedTime <= jumpButtonGracePeriod)
            {
                ySpeed = jumpSpeed;
                jumpButtonPressedTime = null;
                lastGroundedTime = null;
            }
        }
        else
        {
            characterController.stepOffset = 0;
        }

        Vector3 velocity = movement;
        velocity.y = ySpeed;

        characterController.Move(velocity * Time.deltaTime);

        if (movement != Vector3.zero)
            moving = true;
        else
            moving = false;

    }
}
