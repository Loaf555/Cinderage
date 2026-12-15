using Unity.Mathematics;
using UnityEngine;

public class Attacks : MonoBehaviour
{
    public GameObject AttackHitbox;
    public Camera cam;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {

            Vector3 spawnPoint = cam.ScreenToWorldPoint(Input.mousePosition);
            spawnPoint.z = 0;
             var hitbox = Instantiate(AttackHitbox, spawnPoint, transform.rotation) as GameObject;
        }
    }
}
