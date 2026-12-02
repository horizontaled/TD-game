using UnityEngine;

public class Ice : MonoBehaviour
{
   
    public float speed;
    Vector3 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Init(Vector3 dir)
    {
        direction = dir.normalized;
    }
    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        Destroy(gameObject);
    }
}
