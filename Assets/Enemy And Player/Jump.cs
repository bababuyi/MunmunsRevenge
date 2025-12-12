using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jump : MonoBehaviour
{
    public float jumpForce = 10f;  // Adjust the jump force as needed
    public Transform jumpTarget;    // Assign the target object in the Unity Editor

    private void Update()
    {
        // Check for spacebar input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Check if the jump target is assigned
            if (jumpTarget != null)
            {
                // Calculate the direction towards the jump target
                Vector3 jumpDirection = (jumpTarget.position - transform.position).normalized;

                // Apply forward and upward force
                Vector3 jumpForceVector = jumpDirection * jumpForce;
                GetComponent<Rigidbody>().AddForce(jumpForceVector, ForceMode.Impulse);
            }
            else
            {
                Debug.LogError("Jump target is not assigned! Please assign a target object in the Unity Editor.");
            }
        }
    }
}
