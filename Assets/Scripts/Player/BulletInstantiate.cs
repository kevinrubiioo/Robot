using UnityEngine;

public class BulletInstantiate : MonoBehaviour
{
    public GameObject bulletPrefab;
     public Transform bulletPosition;
     
    public void InstantiateBullet(Transform shootPoint)
    {
        Instantiate(bulletPrefab,bulletPosition.position,bulletPosition.rotation);
    }
}
