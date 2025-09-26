using UnityEngine;

public class StopSpinning : MonoBehaviour
{
    void Start()
    {
        // Get the Rigidbody2D component
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Stop spinning by setting high angular drag
            rb.angularDrag = 10f;

            // Optional: Freeze rotation completely
            rb.freezeRotation = true;

            Debug.Log("Fixed spinning for " + gameObject.name);
        }
    }
}
