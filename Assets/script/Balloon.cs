using UnityEngine;

public enum BalloonType { Good = 0, Bomb = 1, Golden = 2 }

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Rigidbody2D))]
public class Balloon : MonoBehaviour
{
    [Header("Type (set per prefab)")]
    public BalloonType type = BalloonType.Good;

    [Header("Movement")]
    [SerializeField] float minSpeed = 1.5f;
    [SerializeField] float maxSpeed = 3.5f;
    [SerializeField] float spawnY = -5f;
    [SerializeField] float topMargin = 0.2f;

    [Header("Variety")]
    [SerializeField] Vector2 randomScaleRange = new Vector2(0.9f, 1.1f);

    [Header("Scoring")]
    [SerializeField] int goodScore = 1;
    [SerializeField] int badPenalty = -1;
    [SerializeField] int goldenScore = 50;

    [Header("Audio Clips")]
    [SerializeField] AudioClip sfxGood;
    [SerializeField] AudioClip sfxBad;
    [SerializeField] AudioClip sfxGolden;

    [Header("FX")]
    [SerializeField] ParticleSystem vfx;

    SpriteRenderer sr;
    AudioSource sfx;
    Rigidbody2D rb;
    Camera cam;
    GameManager gm;
    float speed;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sfx = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        gm = FindObjectOfType<GameManager>();

        if (sfx)
        {
            sfx.playOnAwake = false;
            sfx.loop = false;
        }

        if (rb)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    void Start() => Randomize();

    void FixedUpdate()
    {
        if (gm && gm.IsGameOver) return;
        transform.Translate(Vector3.up * speed * Time.fixedDeltaTime, Space.World);
        if (IsAboveScreen())
        {
            gm?.OnBalloonMissed(type);
            Randomize();
        }
    }

    void OnMouseDown()
    {
        if (gm && gm.IsGameOver) return;
        switch (type)
        {
            case BalloonType.Good:
                gm?.AddScore(goodScore);
                PlayOneShot(sfxGood);
                break;
            case BalloonType.Bomb:
                gm?.AddScore(badPenalty);
                PlayOneShot(sfxBad);
                break;
            case BalloonType.Golden:
                gm?.AddScore(goldenScore);
                PlayOneShot(sfxGolden);
                break;
        }
        if (vfx) Instantiate(vfx, transform.position, Quaternion.identity).Play();
        Randomize();
    }

    bool IsAboveScreen()
    {
        var vp = cam.WorldToViewportPoint(transform.position);
        return vp.y > 1f + topMargin;
    }

    Vector2 CameraXLimits(float halfWidth)
    {
        float leftWorld = cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, 0f)).x;
        float rightWorld = cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, 0f)).x;
        return new Vector2(leftWorld + halfWidth, rightWorld - halfWidth);
    }

    void Randomize()
    {
        speed = Random.Range(minSpeed, maxSpeed);
        if (type == BalloonType.Bomb) speed *= 1.15f;
        float s = Random.Range(randomScaleRange.x, randomScaleRange.y);
        transform.localScale = new Vector3(s, s, 1f);
        float halfW = sr ? sr.bounds.extents.x : 0.25f;
        var limits = CameraXLimits(halfW);
        float x = Random.Range(limits.x, limits.y);
        transform.position = new Vector3(x, spawnY, 0f);
    }

    void PlayOneShot(AudioClip clip)
    {
        if (sfx && clip) sfx.PlayOneShot(clip);
    }

    public void ForceRespawn() => Randomize();
}
