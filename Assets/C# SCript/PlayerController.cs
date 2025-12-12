    using UnityEngine;

    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 6f;
        public float sprintMultiplier = 1.5f;
        public float jumpForce = 6f;
        public float jumpCooldown = 0.25f;
        public float airMultiplier = 0.5f;
        public float groundDrag = 6f;

        [Header("References")]
        public Transform orientation; // Usually camera or player forward

        [Header("Keybinds")]
        public KeyCode jumpKey = KeyCode.Space;

        // States
        public bool IsGrounded { get; private set; }
        public bool IsSprinting { get; private set; }

        private Rigidbody rb;
        private float horizontalInput;
        private float verticalInput;
        private bool readyToJump = true;
        private Vector3 moveDirection;

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            rb.freezeRotation = true;
            readyToJump = true;
        }

        private void Update()
        {
            HandleInput();
            HandleDrag();
            SpeedControl();
        }

        private void FixedUpdate()
        {
            MovePlayer();
        }

        private void HandleInput()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            verticalInput = Input.GetAxisRaw("Vertical");
            IsSprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            if (Input.GetKey(jumpKey) && readyToJump && IsGrounded)
            {
                readyToJump = false;
                Jump();
                Invoke(nameof(ResetJump), jumpCooldown);
            }
        }

        private void MovePlayer()
        {
            moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
            float speed = moveSpeed * (IsSprinting ? sprintMultiplier : 1f);

            if (IsGrounded)
            {
                rb.AddForce(moveDirection.normalized * speed * 10f, ForceMode.Force);
            }
            else
            {
                rb.AddForce(moveDirection.normalized * speed * 10f * airMultiplier, ForceMode.Force);
            }
        }

        private void SpeedControl()
        {
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            float speed = moveSpeed * (IsSprinting ? sprintMultiplier : 1f);

            if (flatVel.magnitude > speed)
            {
                Vector3 limitedVel = flatVel.normalized * speed;
                rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
            }
        }

        private void Jump()
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z); // reset y velocity
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        private void ResetJump()
        {
            readyToJump = true;
        }

        private void HandleDrag()
        {
            rb.drag = IsGrounded ? groundDrag : 0f;
        }

        // ----------------------
        // Collision-based Ground Check
        // ----------------------
        private void OnCollisionStay(Collision collision)
        {
            foreach (ContactPoint contact in collision.contacts)
            {
                // Check if the contact point is roughly below the player
                if (contact.point.y < transform.position.y - 0.1f)
                {
                    IsGrounded = true;
                    return;
                }
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            // When leaving a surface, assume not grounded
            IsGrounded = false;
        }
    }
