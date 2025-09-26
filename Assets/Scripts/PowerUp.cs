using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public float moveSpeed = 5f;
    public static bool powerUpActive = false; // Make static so it persists after destroy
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
            powerUpActive = true;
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
}