using UnityEngine;

public class BallController : MonoBehaviour
{
    public GameObject portalPrefab;
    // public Transform portalPosition;
    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Detected with " + other);
        if(other.gameObject.name == "BallDetector")
        {
            portalPrefab.transform.position = new Vector3(36.22f,4.15f,-2.08f);
        }
    }
}
