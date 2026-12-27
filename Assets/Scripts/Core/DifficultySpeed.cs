using UnityEngine;
using EndlessRunner.Run.World;

public class DifficultySpeed : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private ChunkRules rules;

    [Header("Difficulty")]
    [SerializeField] private float distancePerIncrease = 10f;
    [SerializeField] private float speedIncrease = 0.05f;

    [Header("Smooth")]
    [SerializeField] private float acceleration = 1f;

    private float startX;
    private float currentSpeed;

    private void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerController>();

        if (player == null || rules == null)
        {
            enabled = false;
            return;
        }

        startX = player.transform.position.x;
        currentSpeed = rules.minRunSpeed;
        player.RunSpeed = currentSpeed;
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
            return;

        if (GameFlow.Instance != null &&
            GameFlow.Instance.State != GameFlowState.Playing)
            return;

        float distance = Mathf.Max(0f, player.transform.position.x - startX);

        float targetSpeed = rules.minRunSpeed +
            (distance / distancePerIncrease) * speedIncrease;

        targetSpeed = Mathf.Clamp(targetSpeed, rules.minRunSpeed, rules.maxRunSpeed);

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            acceleration * Time.fixedDeltaTime
        );

        player.RunSpeed = currentSpeed;
    }

    // Chỉ cần nếu bạn dùng FloatingOrigin
    public void ShiftOrigin(float dx) => startX -= dx;
}