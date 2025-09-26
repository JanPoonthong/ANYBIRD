using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpLock : MonoBehaviour
{
    public float moveSpeed = 5f;
    public static bool powerUpLockActive = false; // Make static so it persists after destroy
    public AudioClip hitSound; // Assign in inspector
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        // Move left slowly
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bird"))
        {
            powerUpLockActive = true;
            GameObject keyObj = GameObject.Find("key");
            if (keyObj != null)
            {
                Destroy(keyObj);
            }

            // Find EnemyBuilding and gradually change mass of all child Bricks to 1
            GameObject enemyBuilding = GameObject.Find("EnemyBuilding");
            if (enemyBuilding != null)
            {
                StartCoroutine(GraduallyChangeBrickMasses(enemyBuilding));
            }

            if (hitSound != null)
            {
                audioSource.PlayOneShot(hitSound);
                // Hide the object visually but keep script alive for sound
                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Collider2D>().enabled = false;
                Destroy(gameObject, hitSound.length);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    IEnumerator GraduallyChangeBrickMasses(GameObject enemyBuilding)
    {
        // First, collect all brick rigidbodies and their original properties
        List<Rigidbody2D> brickRigidbodies = new List<Rigidbody2D>();
        List<Vector2> originalVelocities = new List<Vector2>();
        List<float> originalAngularVelocities = new List<float>();
        List<float> originalMasses = new List<float>();

        foreach (Transform child in enemyBuilding.transform)
        {
            if (child.CompareTag("Brick"))
            {
                Rigidbody2D rb = child.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    brickRigidbodies.Add(rb);
                    originalVelocities.Add(rb.velocity);
                    originalAngularVelocities.Add(rb.angularVelocity);
                    originalMasses.Add(rb.mass);
                }
            }
        }

        // Step 1: Temporarily freeze all physics to prevent explosion
        for (int i = 0; i < brickRigidbodies.Count; i++)
        {
            if (brickRigidbodies[i] != null)
            {
                brickRigidbodies[i].isKinematic = true;
            }
        }

        yield return new WaitForFixedUpdate(); // Wait one physics frame

        // Step 2: Change masses while frozen
        for (int i = 0; i < brickRigidbodies.Count; i++)
        {
            if (brickRigidbodies[i] != null)
            {
                brickRigidbodies[i].mass = 1f;
                brickRigidbodies[i].angularDrag = 5f; // Add angular drag
            }
        }

        yield return new WaitForFixedUpdate(); // Wait one physics frame

        // Step 3: Gradually unfreeze with controlled velocities
        float unfreezeDuration = 0.3f;
        float elapsedTime = 0f;

        while (elapsedTime < unfreezeDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / unfreezeDuration;

            for (int i = 0; i < brickRigidbodies.Count; i++)
            {
                if (brickRigidbodies[i] != null)
                {
                    // Gradually reduce velocity to prevent explosion
                    Vector2 dampenedVelocity = originalVelocities[i] * (1f - progress * 0.8f);
                    float dampenedAngularVelocity = originalAngularVelocities[i] * (1f - progress * 0.9f);

                    // Cap maximum velocity
                    if (dampenedVelocity.magnitude > 10f)
                    {
                        dampenedVelocity = dampenedVelocity.normalized * 10f;
                    }

                    brickRigidbodies[i].velocity = dampenedVelocity;
                    brickRigidbodies[i].angularVelocity = dampenedAngularVelocity;
                }
            }

            yield return null;
        }

        // Step 4: Unfreeze all rigidbodies
        for (int i = 0; i < brickRigidbodies.Count; i++)
        {
            if (brickRigidbodies[i] != null)
            {
                brickRigidbodies[i].isKinematic = false;
            }
        }

        // Step 5: Final velocity check and stabilization
        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < brickRigidbodies.Count; i++)
        {
            if (brickRigidbodies[i] != null)
            {
                // Final velocity cap to prevent any remaining explosion
                Vector2 velocity = brickRigidbodies[i].velocity;
                if (velocity.magnitude > 15f)
                {
                    velocity = velocity.normalized * 15f;
                    brickRigidbodies[i].velocity = velocity;
                }

                // Cap angular velocity
                if (Mathf.Abs(brickRigidbodies[i].angularVelocity) > 180f)
                {
                    brickRigidbodies[i].angularVelocity = Mathf.Sign(brickRigidbodies[i].angularVelocity) * 180f;
                }
            }
        }
    }
}
