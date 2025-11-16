using UnityEngine;

public class PokeballThrow : MonoBehaviour
{
    public float throwForce = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.AddForce(Vector3.right * throwForce, ForceMode.Impulse);
    }
}

