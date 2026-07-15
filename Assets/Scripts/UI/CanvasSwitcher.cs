using UnityEngine;

public class CanvasSwitcher : MonoBehaviour
{
    public GameObject mobileCanvas; // 手机版的 Canvas
    public GameObject tabletCanvas;  // 平板的 Canvas

    // 设置平板的宽高比阈值
    private const float tabletAspectRatioThreshold = 1.5f;

    void Start()
    {
        // 获取当前屏幕的宽高比
        float aspectRatio = (float)Screen.height / (float)Screen.width;
        Debug.Log("Aspect Ratio: " + aspectRatio);
        // 根据宽高比选择 Canvas
        if (aspectRatio <= tabletAspectRatioThreshold)
        {
            tabletCanvas.SetActive(true);
            mobileCanvas.SetActive(false);
        }
        else
        {
            tabletCanvas.SetActive(false);
            mobileCanvas.SetActive(true);
        }
    }
}