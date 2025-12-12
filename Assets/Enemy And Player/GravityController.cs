using UnityEngine;

public class GravityController : MonoBehaviour
{
    [SerializeField] private float customGravityY = -9.81f;
    void Start()
    {
        Physics.gravity = new Vector3(0f, customGravityY, 0f);
    }
}
