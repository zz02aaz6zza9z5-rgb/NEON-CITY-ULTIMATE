using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class NeonPlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float gravity = -20f;
    CharacterController cc;
    float verticalVelocity;
    Vector2 touchMove;
    Vector2 lookStart;
    bool looking;

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Application.isMobilePlatform) move = ReadTouchMove();
        Vector3 direction = new Vector3(move.x, 0, move.y);
        if (direction.sqrMagnitude > 1) direction.Normalize();
        if (direction.sqrMagnitude > 0.01f) transform.forward = direction;
        if (cc.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        cc.Move((direction * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);
    }

    Vector2 ReadTouchMove()
    {
        Vector2 result = Vector2.zero;
        foreach (Touch t in Input.touches)
        {
            if (t.position.x < Screen.width * 0.48f)
            {
                Vector2 center = new Vector2(Screen.width * 0.18f, Screen.height * 0.20f);
                result = Vector2.ClampMagnitude((t.position - center) / (Screen.height * 0.16f), 1f);
            }
        }
        return result;
    }
}
