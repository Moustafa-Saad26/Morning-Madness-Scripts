using UnityEngine;

public class Icon : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.1f; // how high it moves
    [SerializeField] private float frequency = 2f;   // speed of hover
    [SerializeField] private bool rotate = false;
    [SerializeField] private float rotateSpeed = 50f; // optional spin

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.localPosition;
    }

    private void Update()
    {
        float newY = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.localPosition = startPos + new Vector3(0f, newY, 0f);

        if (rotate)
            transform.Rotate(Vector3.up * (rotateSpeed * Time.deltaTime), Space.Self);
    }
}
