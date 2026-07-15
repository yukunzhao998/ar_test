using UnityEngine;
using UnityEngine.UI;
using System.Collections;
#if PLATFORM_ANDROID
using UnityEngine.Android;
#endif
using UnityEngine.SceneManagement;

public class GeoCoordinateMapper : MonoBehaviour
{
    [Header("Map Settings")]
    public GameObject marker; // 用于表示经纬度的 GameObject
    public MapView mapView; // 引用 MapView 组件

    [SerializeField] private GameObject detectPanel;
    [SerializeField] private Button closeDetectButton;

    // 已知的两组数据
    private float topLatitude = 22.380592f;
    private float topLongitude = 114.299084f;
    private float bottomLatitude = 22.372719f;
    private float bottomLongitude = 114.306267f;

    // 固定GPS位置
    private (float latitude, float longitude, System.Action action)[] fixedLocations;

    // Canvas的宽度和高度
    private float canvasWidth = 820f; // 你可以根据实际情况调整
    private float canvasHeight = 950f; // 你可以根据实际情况调整

    bool locationIsReady = false;
    bool locationGrantedAndroid = false;
    private float angleToNorth;

    void Start()
    {
        closeDetectButton.onClick.AddListener(CloseDetect);
        // 初始化固定GPS位置
        fixedLocations = new (float, float, System.Action)[]
        {
            (22.375873f, 114.300713f, () => mapView.crab()),       // crab
            (22.376668f, 114.302432f, () => mapView.mudskipper()), // mudskipper
            (22.377262f, 114.303764f, () => mapView.frog()),       // frog
            (22.377105f, 114.301430f, () => mapView.owl()),        // owl
            (22.376131f, 114.301844f, () => mapView.bird())        // bird
        };

        #if PLATFORM_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
        }
        else
        {
            locationGrantedAndroid = true;
            locationIsReady = NativeGPSPlugin.StartLocation();
        }
        #elif PLATFORM_IOS
        locationIsReady = NativeGPSPlugin.StartLocation();
        #endif

        Input.compass.enabled = true;

        // 启动检查 GPS 坐标的协程
        StartCoroutine(CheckGPSLocation());
    }

    private IEnumerator CheckGPSLocation()
    {
        float elapsedTime = 0f;
        while (elapsedTime < 5f) // 等待五秒
        {
            yield return new WaitForSeconds(1f); // 每秒检查一次
            float currentLatitude = (float)NativeGPSPlugin.GetLatitude();
            float currentLongitude = (float)NativeGPSPlugin.GetLongitude();

            // 检查当前坐标是否在指定范围内
            if (IsInRange(currentLatitude, currentLongitude))
            {
                yield break; // 如果在范围内，退出协程
            }

            elapsedTime += 1f;
        }

        // 如果五秒内不在范围内，激活 detectPanel
        detectPanel.SetActive(true);
    }

    private bool IsInRange(float latitude, float longitude)
    {
        return latitude <= topLatitude && latitude >= bottomLatitude && 
               longitude >= topLongitude && longitude <= bottomLongitude;
    }

    void FixedUpdate()
    {
        float currentLatitude = (float)NativeGPSPlugin.GetLatitude();
        float currentLongitude = (float)NativeGPSPlugin.GetLongitude();
        PlaceMarker(currentLatitude, currentLongitude);
        CheckProximityToFixedLocations(currentLatitude, currentLongitude);

        angleToNorth = Input.compass.trueHeading;
        Quaternion rotation = Quaternion.Euler(0, 0, - angleToNorth);
        marker.transform.rotation = rotation;
    }

    public void PlaceMarker(float latitude, float longitude)
    {
        Vector2 pixelPosition = CalculatePixelPosition(longitude, latitude);
        marker.transform.localPosition = pixelPosition;
    }

    private Vector2 CalculatePixelPosition(float longitude, float latitude)
    {
        float x = (longitude - topLongitude) / (bottomLongitude - topLongitude) * canvasWidth;
        float y = (topLatitude - latitude) / (topLatitude - bottomLatitude) * canvasHeight;

        x = -canvasWidth / 2 + x; // 中心调整
        y = canvasHeight / 2 - y; // Y轴翻转并调整到中心

        return new Vector2(x, y);
    }

    private void CheckProximityToFixedLocations(float latitude, float longitude)
    {
        foreach (var location in fixedLocations)
        {
            float distance = CalculateDistance(latitude, longitude, location.latitude, location.longitude);
            if (distance < 25f) // 距离小于
            {
                location.action.Invoke(); // 调用对应的动物方法
                break; // 找到一个后就可以退出循环
            }
        }
    }

    private float CalculateDistance(float lat1, float lon1, float lat2, float lon2)
    {
        const float R = 6371000; // 地球半径（米）
        float dLat = Mathf.Deg2Rad * (lat2 - lat1);
        float dLon = Mathf.Deg2Rad * (lon2 - lon1);

        float a = Mathf.Sin(dLat / 2) * Mathf.Sin(dLat / 2) +
                  Mathf.Cos(Mathf.Deg2Rad * lat1) * Mathf.Cos(Mathf.Deg2Rad * lat2) *
                  Mathf.Sin(dLon / 2) * Mathf.Sin(dLon / 2);
        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));

        return R * c; // 返回距离（米）
    }

    private void CloseDetect()
    {
        detectPanel.SetActive(false);
        PlayerPrefs.SetInt("IsNotOnIsland", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("NotOnIslandMap");
    }
}