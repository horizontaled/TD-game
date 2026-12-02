using System.Collections;
using UnityEngine;
public class EnemeyMovment : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float distanceToReach = 0.1f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private float destroyDelay = 0.8f;

    [Header("Health")]
    [SerializeField] private float startHealth = 100f;
    [SerializeField] private float damagePerHit = 10f;

    [Header("Hit Detection")]
    [SerializeField] private string damageTag = "Unit";
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private GameObject deathEffect;
    [SerializeField] private float effectLifetime = 2f;
    [SerializeField] private int damageToPlayer = 1;
    
    [Header("Audio")]
    public AudioClip Attacksound;
    public AudioClip Deathsound;
    public AudioClip Hitsound;

    private Transform[] waypoints;
    public float health;
    private float speed;
    private int waypointIndex = 0;
    private bool reachedEnd = false;
    private bool isDead = false;
    public float currentPoint;
    private Coroutine slowRoutine;
    
    public void Init(Transform[] path)
    {
        waypoints = path;
    }

    private void Start()
    {
        health = startHealth * Waves.HealthMultiplier;
        speed = moveSpeed * Waves.SpeedMultiplier;
        transform.position = waypoints[waypointIndex].position;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        currentPoint = 0;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (!reachedEnd && !isDead) Move();
    }

    private void Move()
    {
        Vector3 movement = waypoints[waypointIndex].position - transform.position;
        transform.position = Vector3.MoveTowards(transform.position, waypoints[waypointIndex].position, speed * 0.15f);
        Quaternion targetRotation = Quaternion.LookRotation(movement,Vector3.up);
        gameObject.GetComponent<Rigidbody>().MoveRotation(Quaternion.Slerp(gameObject.GetComponent<Rigidbody>().rotation, targetRotation, 10f * Time.fixedDeltaTime));
        if (Vector3.Distance(transform.position, waypoints[waypointIndex].position) <= distanceToReach)
        {
            waypointIndex++;
            currentPoint++;
            if (waypointIndex >= waypoints.Length)
            {
                reachedEnd = true;
                StartCoroutine(HitAndDie());
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(damageTag)) TakeDamage(damagePerHit);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || reachedEnd) return;

        health -= amount;
        if (Hitsound != null) AudioSource.PlayClipAtPoint(Hitsound, Camera.main.transform.position);
        foreach (ParticleSystem ps in gameObject.GetComponentsInChildren<ParticleSystem>())
        {
            ps.Play();
        }

        if (health <= 0f)
            Die();
    }

    private void Die()
    {
        isDead = true;
        SpawnEffect(deathEffect);
        ScoreSystem.instance.Add(10);
        Waves.EnemiesAlive--;
        if (Deathsound != null) AudioSource.PlayClipAtPoint(Deathsound, Camera.main.transform.position);
        Destroy(gameObject);
    }

    private void SpawnEffect(GameObject effectPrefab)
    {
        if (effectPrefab == null) return;
        GameObject fx = Instantiate(effectPrefab, transform.position, Quaternion.identity);
        Destroy(fx, effectLifetime);
    }

    private IEnumerator HitAndDie()
    {
        if (animator != null)
            animator.SetTrigger(hitTrigger);

        yield return new WaitForSeconds(destroyDelay);
        if (Attacksound != null) AudioSource.PlayClipAtPoint(Attacksound, Camera.main.transform.position);
        Health.instance.TakeDamage(health);
        Waves.EnemiesAlive--;
        Destroy(gameObject);
    }
    
    public void ApplySlow(float multiplier, float duration)
    {
        if (isDead || reachedEnd) return;

        if (slowRoutine != null)
            StopCoroutine(slowRoutine);

        slowRoutine = StartCoroutine(SlowRoutine(multiplier, duration));
    }

    private IEnumerator SlowRoutine(float multiplier, float duration)
    {
        speed = moveSpeed * Waves.SpeedMultiplier * multiplier;
        yield return new WaitForSeconds(duration);
        speed = moveSpeed * Waves.SpeedMultiplier;
        slowRoutine = null;
    }
}