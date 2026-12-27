using UnityEngine;
using EndlessRunner.Run.World;

[DefaultExecutionOrder(-100)] // Chạy trước ChunkGenerator và CameraController
public class FloatingOrigin : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] ChunkGenerator generator;
    [SerializeField] ScoreTracker score;
    [SerializeField] DifficultySpeed difficulty;
    [SerializeField] float threshold = 50f;
    float startX;

    void Start() => startX = player.position.x;

    void LateUpdate()
    {
        float shift = player.position.x - startX;
        if(shift < threshold) return;

        // Đạn, khói, camera, chunk đều được dời
        foreach(var root in gameObject.scene.GetRootGameObjects())
        {
            root.transform.position += Vector3.left * shift;
        }
        Physics2D.SyncTransforms();

        generator.ShiftOrigin(shift);
        score.ShiftOrigin(shift);
        if(difficulty != null) difficulty.ShiftOrigin(shift);
    }
}