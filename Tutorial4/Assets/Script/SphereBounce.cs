using UnityEngine;

public class SphereBounce : MonoBehaviour
{
    public float bounceForce = 10f;
    private Rigidbody rb;
    void Start()
    {
        // Get the Rigidbody component attached to the sphere
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        // Check if the space key is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Apply an upward force to the sphere
            rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);
        }
    }
    private void OnGUI()
    {
        GUI.color = Color.red;
        GUI.Label(new Rect(10, 10, Screen.width, Screen.height), "The asteroid has hit the" + gameObject.name);
    }
}
