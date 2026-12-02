using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class FridgeScript : MonoBehaviour
{
    public float damage;
    public float fireRate;
    public float range;
    public GameObject ice;
    public float slowMultiplier = 0.5f; 
    public float slowDuration = 3f;
    public List<GameObject> enemies = new List<GameObject>();
    public GameObject selectedEnemy;

    public bool isShooting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var size = gameObject.GetComponent<BoxCollider>().size;
        size.x = range*1.2f;
        gameObject.GetComponent<BoxCollider>().size = size;
        var vector3 = gameObject.GetComponent<BoxCollider>().size;
        vector3.z = range * 1.2f;
        gameObject.GetComponent<BoxCollider>().size = vector3;
        enemies.RemoveAll(enem => enem == null);
        selectedEnemy = null;
        float highestPoint = float.MinValue;
        foreach (GameObject instance in enemies)
        {
            EnemeyMovment enemy = instance.GetComponent<EnemeyMovment>();

            if (enemy.currentPoint > highestPoint)
            {
                highestPoint = enemy.currentPoint;
                selectedEnemy = instance;
            }
        }

        if (selectedEnemy != null && !isShooting)
        {
            StartCoroutine(Shoot(selectedEnemy));
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemies.Add(other.gameObject);
        }
    }

    void OnTriggerExit(Collider other)
    {
        enemies.Remove(other.gameObject);
    }

    public IEnumerator Shoot(GameObject target)
    {
        isShooting = true;
        if (target != null && Vector3.Distance(transform.position, target.transform.position) <= range)
        {
            Vector3 facing = target.transform.position - transform.position;
            facing.y = 0f;
            if (facing.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(facing, Vector3.up) * Quaternion.Euler(0, - 90, 0);
            }

            target.GetComponent<EnemeyMovment>().TakeDamage(damage);
            target.GetComponent<EnemeyMovment>().ApplySlow(slowMultiplier, slowDuration);
            GameObject cube = Instantiate(ice, transform.position, Quaternion.LookRotation(facing, Vector3.up));
            cube.GetComponent<Ice>().Init(transform.right);
        }
        yield return new WaitForSeconds(fireRate);
        isShooting = false;
    }
}
