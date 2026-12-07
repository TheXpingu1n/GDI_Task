using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    // This script moves the enemy left and right within the bounds of the tile or platform.
    [SerializeField] float speed = 2.5f;
    [SerializeField] float edgeMargin = 0.6f;
    [SerializeField] LayerMask groundLayer;

    int direction = 1;
    Collider tileCollider;
    Renderer tileRenderer;
    Animator modelAnimator;
    Renderer enemyRenderer;
    float tileMinX;
    float tileMaxX;
    bool hasCustomBounds = false;

    void Start()
    {
        // to make the enemy move in a random direction at the start
        if (Random.value > 0.5f) direction = -1;

        if (transform.parent != null)
        {
            // Get the collider and renderer of the parent tile to enforce strict visual and physical bounds
            tileCollider = transform.parent.GetComponentInChildren<Collider>();
            tileRenderer = transform.parent.GetComponentInChildren<Renderer>();
        }

        // Find the character model Animator and Renderer regardless of child index in the Prefab
        modelAnimator = GetComponentInChildren<Animator>();
        enemyRenderer = GetComponentInChildren<Renderer>();

        if (modelAnimator != null)
        {
            modelAnimator.applyRootMotion = false;
            modelAnimator.transform.localPosition = new Vector3(0f, modelAnimator.transform.localPosition.y, 0f);
        }

        // Set the initial facing direction of the enemy
        UpdateFacingDirection();
    }

    // Receives exact tile X bounds directly from MapGenerator upon spawning
    public void SetTileBounds(float minX, float maxX)
    {
        tileMinX = minX;
        tileMaxX = maxX;
        hasCustomBounds = true;
    }

    bool TryGetRawTileBounds(out float rawMin, out float rawMax)
    {
        rawMin = float.MinValue;
        rawMax = float.MaxValue;
        bool found = false;

        if (hasCustomBounds)
        {
            rawMin = Mathf.Max(rawMin, tileMinX);
            rawMax = Mathf.Min(rawMax, tileMaxX);
            found = true;
        }
        if (tileRenderer != null)
        {
            rawMin = Mathf.Max(rawMin, tileRenderer.bounds.min.x);
            rawMax = Mathf.Min(rawMax, tileRenderer.bounds.max.x);
            found = true;
        }
        if (tileCollider != null)
        {
            rawMin = Mathf.Max(rawMin, tileCollider.bounds.min.x);
            rawMax = Mathf.Min(rawMax, tileCollider.bounds.max.x);
            found = true;
        }

        return found && rawMin < rawMax;
    }

    void Update()
    {
        if (Time.timeScale == 0f || speed <= 0f) return;

        float step = direction * speed * Time.deltaTime;
        Vector3 nextPos = transform.position + (Vector3.right * step);

        if (TryGetRawTileBounds(out float rawMin, out float rawMax))
        {
            float minX = rawMin + edgeMargin;
            float maxX = rawMax - edgeMargin;

            // Ensure minX is not greater than maxX
            if (minX >= maxX)
            {
                float centerX = (rawMin + rawMax) / 2f;
                transform.position = new Vector3(centerX, transform.position.y, transform.position.z);
                return;
            }

            // Check if the next position is outside the bounds of the tile
            if (nextPos.x >= maxX)
            {
                transform.position = new Vector3(maxX, transform.position.y, transform.position.z);
                direction = -1;
                UpdateFacingDirection();
                return;
            }
            // Check if the next position is outside the bounds of the tile
            else if (nextPos.x <= minX)
            {
                transform.position = new Vector3(minX, transform.position.y, transform.position.z);
                direction = 1;
                UpdateFacingDirection();
                return;
            }
        }
        else
        {
            // If no tile collider is found, use raycasting to check for ground ahead
            Vector3 rayOrigin = nextPos + (Vector3.right * direction * edgeMargin) + (Vector3.up * 0.5f);
            if (!Physics.Raycast(rayOrigin, Vector3.down, 2.5f, groundLayer))
            {
                direction *= -1;
                UpdateFacingDirection();
                return;
            }
        }

        transform.position = nextPos;
    }

    void LateUpdate()
    {
        // Runs after Animator so even the animated character mesh bounds never extend past the tile edges
        // This ensures that the enemy's visual representation does not exceed the tile's bounds,
        // even during animations
        // This is important for maintaining visual consistency and preventing the enemy
        // from appearing to float or clip through the environment
        // The edgeMargin is used to provide a buffer
        // so that the enemy does not visually touch the edges of the tile, which could look unnatural
        // The enemy's position is clamped to the tile's bounds,
        // and if the enemy's visual representation exceeds the bounds,
        // it is adjusted accordingly
        // The modelAnimator's local position is reset
        // to ensure that the character model remains centered on the enemy's transform,
        // preventing any visual offset that could occur due to animations
        // This approach ensures that the enemy's movement and visual representation remain consistent and visually appealing within the game environment
        if (TryGetRawTileBounds(out float rawMin, out float rawMax))
        {
            float minX = rawMin + edgeMargin;
            float maxX = rawMax - edgeMargin;
            if (minX < maxX)
            {
                float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
                transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
            }

            if (enemyRenderer != null)
            {
                float safeVisualMin = rawMin + 0.1f;
                float safeVisualMax = rawMax - 0.1f;
                float overflowRight = enemyRenderer.bounds.max.x - safeVisualMax;
                float overflowLeft = safeVisualMin - enemyRenderer.bounds.min.x;

                if (overflowRight > 0f && overflowLeft > 0f)
                {
                    float centerX = (rawMin + rawMax) / 2f;
                    transform.position = new Vector3(centerX, transform.position.y, transform.position.z);
                }
                else if (overflowRight > 0f)
                {
                    transform.position -= new Vector3(overflowRight, 0f, 0f);
                    direction = -1;
                    UpdateFacingDirection();
                }
                else if (overflowLeft > 0f)
                {
                    transform.position += new Vector3(overflowLeft, 0f, 0f);
                    direction = 1;
                    UpdateFacingDirection();
                }
            }
        }

        if (modelAnimator != null)
        {
            modelAnimator.transform.localPosition = new Vector3(0f, modelAnimator.transform.localPosition.y, 0f);
        }
    }

    void UpdateFacingDirection()
    {
        if (modelAnimator != null)
        {
            // Rotate the character model to face the direction of movement
            modelAnimator.transform.localRotation = Quaternion.Euler(0f, direction == 1 ? 90f : -90f, 0f);
        }
    }
}
