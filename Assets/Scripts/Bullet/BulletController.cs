using System;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float bulletSpeed;
    [SerializeField] GameObject player ;
    public GameObject pedasos;
    
void Start()
{
    pedasos = Resources.Load<GameObject>("Pedasos");
       if (pedasos == null) {
            Debug.LogError("No se encontró el prefab 'pedasos' en Assets/Resources");
        }

    rb = GetComponent<Rigidbody>();
    player = GameObject.Find("Robot");
    

    Vector3 direction = player.transform.forward;
    rb.linearVelocity = direction * bulletSpeed;
    Destroy(gameObject, 0.5f);
}
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name =="Wall" || collision.gameObject.name == "Ball")
        {
            Instantiate(pedasos, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

}
