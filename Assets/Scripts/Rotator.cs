using UnityEngine;

// Spins a collectible so it is easy to spot.
public class Rotator : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(15f, 30f, 45f) * Time.deltaTime);
    }
}
