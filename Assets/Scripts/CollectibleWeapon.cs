using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CollectibleWeapon : MonoBehaviour
{
    public float rotationSpeed = 50f;
    private bool isCollected = false;

    void Update()
    {
        if (!isCollected)
        {
            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        FPSPlayer player = other.GetComponent<FPSPlayer>();
        if (player != null)
        {
            isCollected = true; 
            GetComponent<Collider>().enabled = false; 

            player.EquipWeapon(gameObject);

            Destroy(gameObject);
        }
    }
}
