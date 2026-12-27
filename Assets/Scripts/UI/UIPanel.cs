using UnityEngine;

// Quản lý phần đóng mở của toàn bộ các Panel
public abstract class UIPanel : MonoBehaviour
{
    public static UIPanel Current { get; private set; }
    public static bool AnyOpen => Current != null;

    public GameObject content;
    public bool pauseGameWhileOpen = true;

    private float timeScaleBefore = 1f;
    private bool paused;

    protected virtual void Start()
    {
        if (content != null) content.SetActive(false);
    }

    public void Open()
    {
        if (Current == this || content == null) return;
        if (Current != null) Current.Close();   // mỗi lúc chỉ mở 1 panel

        Current = this;
        content.SetActive(true);

        paused = pauseGameWhileOpen;
        if (paused)
        {
            timeScaleBefore = Time.timeScale;
            Time.timeScale = 0f;
        }
        OnOpened();
    }

    public void Close()
    {
        if (Current != this) return;

        Current = null;
        if (content != null) content.SetActive(false);
        if (paused) Time.timeScale = timeScaleBefore;
        OnClosed();
    }

    public void Toggle()
    {
        if (Current == this) Close();
        else Open();
    }

    protected virtual void OnOpened() { }
    protected virtual void OnClosed() { }
    protected virtual void OnDestroy() => Close();
}