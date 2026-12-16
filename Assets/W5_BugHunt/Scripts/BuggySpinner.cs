using UnityEngine;

// STATION 1 - The saw won't spin
// What should happen: the saw spins all the time.
// What happens: nothing. And there is no error in the Console... so why?
public class BuggySpinner : MonoBehaviour
{
    public float rotateSpeed = 180f;

    void Update()
    {
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }
}
