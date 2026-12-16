using UnityEngine;

public class Cannon : MonoBehaviour
{
    [Header("References")]
    public Transform head;             // the Head child
    public Transform firePoint;        // empty object at the barrel tip
    public Transform player;           // the part of the player that moves
    public Rigidbody cannonballPrefab;

    [Header("Settings")]
    public float turnSpeed = 90f;      // degrees per second
    public float fireInterval = 2f;    // seconds between shots
    public float shotSpeed = 25f;
    public float range = 40f;
    public float ballLifetime = 5f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private float timer;

    void Update()
    {
        Vector3 toPlayer = player.position - head.position;
        if (toPlayer.magnitude > range) return;

        // Turn the head toward the player
        Quaternion target = Quaternion.LookRotation(toPlayer);
        head.rotation = Quaternion.RotateTowards(
            head.rotation, target, turnSpeed * Time.deltaTime);

        // Fire on a timer
        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            Shoot();
            timer = 0f;
        }
    }
    void ShotSFX()
    {
        audioSource.Play();
    }

    void Shoot()
    {
        Rigidbody ball = Instantiate(cannonballPrefab, firePoint.position, firePoint.rotation);
        ShotSFX();
        ball.linearVelocity = firePoint.forward * shotSpeed;
        Destroy(ball.gameObject, ballLifetime);
    }
}