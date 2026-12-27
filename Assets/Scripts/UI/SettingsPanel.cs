using UnityEngine;
using UnityEngine.InputSystem;

// Kế thừa UIPanel, chỉ phục vụ riêng SettingPanel
public class SettingsPanel : UIPanel
{
    public bool toggleWithEscape = true;

    // Giữ tên cũ để GameFlow không bị lỗi; panel nào mở cũng khóa nhảy/bắn
    public static bool IsOpen => AnyOpen;

    private void Update()
    {
        if(HomeScreen.IsShowing) return;
        var kb = Keyboard.current;
        if (!toggleWithEscape || kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        if (Current != null) Current.Close();
        else Open();
    }
}