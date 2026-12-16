using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovementPlayer : NetworkBehaviour
{
    [Header("Movimiento")]
    public float moveForce = 5f;
    public float maxSpeed = 5f;

    private Rigidbody rb;
    private Vector2 input;
    private Vector2 lastInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnNetworkSpawn()
    {
        rb.isKinematic = !IsServer;

        if (IsServer)
        {
            rb.position = new Vector3(
                OwnerClientId % 2 == 0 ? -2f : 2f,
                1f,
                0f
            );
        }
    }

    void Update()
    {
        if (!IsSpawned || !IsOwner) return;

        input = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        input = Vector2.ClampMagnitude(input, 1f);

        if (input != lastInput)
        {
            SendInputRpc(input);
            lastInput = input;
        }
    }

    [Rpc(SendTo.Server)]
    void SendInputRpc(Vector2 movement, RpcParams rpc = default)
    {
        if (rpc.Receive.SenderClientId != OwnerClientId)
            return;

        input = Vector2.ClampMagnitude(movement, 1f);
    }

    void FixedUpdate()
    {
        if (!IsSpawned || !IsServer) return;

        Vector3 force = new Vector3(input.x, 0f, input.y);
        rb.AddForce(force * moveForce);

        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontal = new Vector3(
            velocity.x, 0f, velocity.z
        );

        if (horizontal.magnitude > maxSpeed)
        {
            horizontal = horizontal.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(
                horizontal.x,
                velocity.y,
                horizontal.z
            );
        }

        if (transform.position.y < -10f)
        {
            rb.position = new Vector3(
                OwnerClientId % 2 == 0 ? -2f : 2f,
                1f,
                0f
            );

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    [Rpc(SendTo.Server)]
    public void RequestColorRpc(RpcParams rpcParams = default)
    {
        if (rpcParams.Receive.SenderClientId != OwnerClientId)
            return;

        Color color = Random.ColorHSV(0f, 1f, 0.65f, 1f, 0.75f, 1f);
        ApplyColorRpc(color);
    }

    [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
    private void ApplyColorRpc(Color color)
    {
        GetComponent<Renderer>().material.color = color;
    }
}
