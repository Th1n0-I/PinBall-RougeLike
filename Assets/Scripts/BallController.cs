using Unity.Mathematics;
using UnityEngine;

public class BallController : MonoBehaviour
{
	//* Settings
	[SerializeField] private float bounceForce;
	
	//* Refs
	private Rigidbody rigidBody;
	
    private void Start()
    {
	    //* Get Refs
	    rigidBody = GetComponent<Rigidbody>();
	    
        gameObject.GetComponent<Rigidbody>().AddForce(Vector3.left * 1000, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision other) {
	    switch (other.gameObject.tag) {
		    case "Bounce" :
			    Bounce(other.gameObject);
			    break;
	    }
    }

    private void Bounce(GameObject other) {
	    Vector3 direction = (transform.position - other.transform.position).normalized;
	    
	    rigidBody.AddForce(direction * bounceForce, ForceMode.Impulse);
    }
}
