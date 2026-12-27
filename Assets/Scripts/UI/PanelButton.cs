using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PanelButton : MonoBehaviour
{
    private enum PanelAction
    {
        Open,
        Close,
        Toggle
    }

    [SerializeField] private UIPanel panel;
    [SerializeField] private PanelAction action;

    private void Awake() => GetComponent<Button>().onClick.AddListener(Click);

    private void Click()
    {
        if(panel == null) return;

        if(action == PanelAction.Open) panel.Open();
        else if(action == PanelAction.Close) panel.Close();
        else panel.Toggle();
    }
}