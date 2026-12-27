using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreen : MonoBehaviour
{
    public static bool IsShowing { get; private set; }
    private static bool skipOnce;

    [SerializeField] private GameObject panel;
    [SerializeField] private bool alwaysShowTutorialInEditor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        IsShowing = false;
        skipOnce = false;
    }

    public static void SkipNextTime() => skipOnce = true;

    private void Awake()
    {
        Show(!skipOnce);
        skipOnce = false;
    }

    private void OnDestroy() => IsShowing = false;

    private void Show(bool show)
    {
        IsShowing = show;
        panel.SetActive(show);
    }

    public void PlayGame()
    {
        bool needTutorial = PlayerPrefs.GetInt("TutorialCompleted", 0) != 1;
#if UNITY_EDITOR
        needTutorial |= alwaysShowTutorialInEditor;
#endif
        if (needTutorial)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Tutorial");
        }
        else Show(false);
    }

    [ContextMenu("Reset Tutorial")]
    public void ResetTutorial()
    {
        PlayerPrefs.DeleteKey("TutorialCompleted");
        PlayerPrefs.Save();
    }
}