using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    public float speed = 0.36f;
    public FixedJoystick fixedJoystick;
    public Rigidbody rb;

    // Half the inner board width minus the capsule radius.
    private const float Limit = 0.5f - 0.05f;

    private void FixedUpdate()
    {
        if (!fixedJoystick || !rb) return;

        Vector2 input = fixedJoystick.Direction;
        Vector3 next = transform.localPosition
            + new Vector3(input.x, 0f, input.y) * (speed * Time.fixedDeltaTime);
        next.x = Mathf.Clamp(next.x, -Limit, Limit);
        next.z = Mathf.Clamp(next.z, -Limit, Limit);
        rb.MovePosition(transform.parent.TransformPoint(next));
    }
}
