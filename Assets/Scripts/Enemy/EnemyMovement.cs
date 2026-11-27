using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float reachDistance = 0.05f;
    [SerializeField] private int damageToBase = 1;

    [Header("Visual Flip")]
    [SerializeField] private bool flipSpriteByDirection = true;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Path currentPath;
    private int currentWaypointIndex = 0;
    private bool isInitialized = false;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Start()
    {

        if (!isInitialized)
        {
            Path foundPath = FindFirstObjectByType<Path>();
            if (foundPath != null)
            {
                SetupPath(foundPath);
            }
            else
            {
                Debug.LogError("EnemyMovement: Không tìm thấy Path nào trong Scene!", this);
            }
        }
    }

    public void SetupPath(Path path)
    {
        currentPath = path;
        currentWaypointIndex = 0;

        if (currentPath != null && currentPath.PointsCount > 0)
        {
            transform.position = currentPath.GetPosition(0);
            currentWaypointIndex = 1;
            isInitialized = true;
        }
    }

    private void Update()
    {
        if (!isInitialized || currentPath == null)
        {
            return;
        }

        if (currentWaypointIndex >= currentPath.PointsCount)
        {
            ReachEndPoint();
            return;
        }

        Vector3 targetPosition = currentPath.GetPosition(currentWaypointIndex);

        if (flipSpriteByDirection && spriteRenderer != null)
        {
            if (targetPosition.x < transform.position.x)
                spriteRenderer.flipX = true; // Đi sang trái
            else if (targetPosition.x > transform.position.x)
                spriteRenderer.flipX = false; // Đi sang phải
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPosition) <= reachDistance)
        {
            currentWaypointIndex++;
        }
    }

    private void ReachEndPoint()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.TakeBaseDamage(damageToBase);
        }

        Debug.Log($"{gameObject.name} đã lọt vào nhà chính!");
        Destroy(gameObject);
    }
}