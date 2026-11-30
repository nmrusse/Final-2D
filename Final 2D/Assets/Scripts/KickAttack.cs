
using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = new Vector3(5f, 8f, 0f);

    
    // Add a member variable to represent the timer.
    private float _timeLeft;

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer
        _timeLeft = _lifetime;
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out

    private void Update ()
    {
        _timeLeft -= Time.deltaTime;
        
        if (_timeLeft <= 0.0f)
        {
            gameObject.SetActive(false);
        }

        Debug.Log("PLAYER UPDATE RUNNING");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("KICK COLLIDED WITH: " + collision.gameObject.name);

        Kickable kickable = collision.GetComponent<Kickable>();

        if (kickable != null)
        {
            Debug.Log("KICKABLE FOUND!");
            kickable.Kick(_kickAmount);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
}
