using UnityEngine;
using System.Collections;
using Assets.Scripts;

[RequireComponent(typeof(Rigidbody2D))]
public class Bird : MonoBehaviour
{
    public Sprite[] smokeSprites;
    public float smokeFrameRate = 0.1f;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GetComponent<Rigidbody2D>().isKinematic = true;
        GetComponent<CircleCollider2D>().radius = Constants.BirdColliderRadiusBig;
        GetComponent<Rigidbody2D>().angularDrag = 10f;
        State = BirdState.BeforeThrown;
    }

    void FixedUpdate()
    {
        if (State == BirdState.Thrown &&
            GetComponent<Rigidbody2D>().velocity.sqrMagnitude <= Constants.MinVelocity)
        {
            StartCoroutine(DestroyAfter(2));
        }
    }

    public void OnThrow()
    {
        GetComponent<AudioSource>().Play();
        GetComponent<Rigidbody2D>().isKinematic = false;
        GetComponent<CircleCollider2D>().radius = Constants.BirdColliderRadiusNormal;
        State = BirdState.Thrown;
    }

    IEnumerator DestroyAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        if (smokeSprites != null && smokeSprites.Length > 0 && spriteRenderer != null)
        {
            for (int i = 0; i < smokeSprites.Length; i++)
            {
                spriteRenderer.sprite = smokeSprites[i];
                yield return new WaitForSeconds(smokeFrameRate);
            }
        }

        Destroy(gameObject);
    }

    public BirdState State
    {
        get;
        private set;
    }
}