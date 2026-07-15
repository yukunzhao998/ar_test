using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Analytics;
using System.Threading.Tasks; // 需要导入 System.Threading.Tasks 命名空间

public class ButtonClick : MonoBehaviour
{
    public Button photoButton; // 在 Inspector 中将您的按钮拖拽到此处
    public Button shareButton;
    private bool isFirebaseInitialized = false; // 标记，确保 Firebase 初始化逻辑只执行一次

    void Start()
    {
        // 异步初始化 Firebase
        InitializeFirebase();

        // 为按钮添加点击事件监听器
        photoButton.onClick.AddListener(OnPhotoButtonClick);
        shareButton.onClick.AddListener(OnShareButtonClick);
    }

    private void InitializeFirebase()
    {
        if (isFirebaseInitialized)
        {
            Debug.LogWarning("Firebase 已初始化。跳过重复初始化。");
            return;
        }

        Debug.Log("----------Firebase 开始检查依赖并初始化...");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                // **请删除或注释掉下面这一行，它是导致错误的原因**
                // FirebaseApp.DefaultInstance.Set|||; // <--- 移除这一行
                
                Debug.Log("----------Firebase 依赖检查通过，初始化完成。");

                // 在 Firebase 初始化成功后启用 Analytics 收集并记录初始事件
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                Debug.Log("----------Firebase Analytics 收集已启用。");

                FirebaseAnalytics.SetUserProperty(FirebaseAnalytics.UserPropertySignUpMethod, "Google");
                FirebaseAnalytics.SetUserId(SystemInfo.deviceUniqueIdentifier);
                FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAppOpen);
                Debug.Log("----------Firebase 发送了 'app_open' 事件。");

                isFirebaseInitialized = true; // 设置初始化标志为 true
            }
            else
            {
                UnityEngine.Debug.LogError(System.String.Format(
                      "错误：无法解决所有 Firebase 依赖项：{0}", dependencyStatus));
                Debug.LogError("----------Firebase 初始化失败。");
            }
        });
    }


    void OnPhotoButtonClick()
    {
        if (!isFirebaseInitialized)
        {
            Debug.LogWarning("Firebase 尚未初始化完成，无法记录事件。请稍候。");
            return;
        }

        Debug.Log("----------按钮被点击！记录 Firebase Analytics 事件。");

        // 记录一个带有参数的自定义事件。
        // 事件名称: "ui_button_click"
        // 参数名称: "button_name"
        // 参数值: "main_menu_button" (您可以根据按钮的实际功能动态设置此值)
        FirebaseAnalytics.LogEvent("photo_taken_times", new Parameter[]{
            new Parameter("photo_taken", "photo_taken_button") 
        });

        // 如果您还需要一个不带参数的通用按钮点击事件，可以取消注释下面一行
        // FirebaseAnalytics.LogEvent("generic_button_clicked");
    }

        void OnShareButtonClick()
    {
        if (!isFirebaseInitialized)
        {
            Debug.LogWarning("Firebase 尚未初始化完成，无法记录事件。请稍候。");
            return;
        }

        Debug.Log("----------分享按钮被点击！记录 Firebase Analytics 事件。");

        // 记录一个带有参数的自定义事件。
        // 事件名称: "ui_button_click"
        // 参数名称: "button_name"
        // 参数值: "main_menu_button" (您可以根据按钮的实际功能动态设置此值)
        FirebaseAnalytics.LogEvent("share_times", new Parameter[]{
            new Parameter("share_function", "share_function_button") 
        });

        // 如果您还需要一个不带参数的通用按钮点击事件，可以取消注释下面一行
        // FirebaseAnalytics.LogEvent("generic_button_clicked");
    }
}
