using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 12f;   
    public float xLimit = 6f;

    void Update()
    {
        float input = -Input.GetAxisRaw("Vertical");
        float move = input * speed * Time.deltaTime;

        Vector3 newPosition = transform.position + new Vector3(move, 0, 0);
        newPosition.x = Mathf.Clamp(newPosition.x, -xLimit, xLimit);

        transform.position = newPosition;
    }
}
