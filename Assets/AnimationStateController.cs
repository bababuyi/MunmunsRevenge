using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationStateController : MonoBehaviour
{
    Animator anim;
    PlayerController player;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (player == null) return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        bool moving = Mathf.Abs(horizontal) > 0.01f || Mathf.Abs(vertical) > 0.01f;

        // Jump
        anim.SetBool("IsJump", !player.IsGrounded);

        // Left / Right movement
        anim.SetBool("IsLeft", horizontal < 0);
        anim.SetBool("IsRight", horizontal > 0);

        // Running diagonals (example using horizontal + vertical)
        anim.SetBool("IsRunningLeft", moving && horizontal < 0);
        anim.SetBool("IsRunningRight", moving && horizontal > 0);

        // Running general (optional)
        anim.SetBool("IsRunning", moving);
    }
}
