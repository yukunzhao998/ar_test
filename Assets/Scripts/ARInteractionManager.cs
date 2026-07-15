using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.EventSystems; 
using NativeGalleryNamespace;
using UnityEngine.InputSystem;

public class ARInteractionManager : MonoBehaviour
{
    public GameObject mudskipper;
    public GameObject crab;
    public GameObject frog;
    public GameObject owl;
    public GameObject bird;

    [SerializeField] public Button takePhotoButton;
    [SerializeField] public Button exitButton;
    [SerializeField] private GameObject lookAroundPanel;
    [SerializeField] private Button closeButton;

    [SerializeField] private GameObject phoneImage;
    [SerializeField] private GameObject planeImage;
    [SerializeField] private GameObject instructionText;

    [SerializeField] private Button rotateClockwiseButton;
    [SerializeField] private Button rotateCounterclockwiseButton;

    [SerializeField] private Button scaleSmallerButton;
    [SerializeField] private Button scaleLargerButton;

    [SerializeField] private Button shareButton;

    // 新增的平面预制体
    [SerializeField] private GameObject groundPlanePrefab;

    private GameObject prefab;
    private GameObject currentObject;
    private GameObject groundPlane; // 新增的平面对象

    private ARRaycastManager aRRaycastManager;
    private ARPlaneManager aRPlaneManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private bool planesHidden = false;
    private float initialDistance;
    private Vector3 initialScale;
    public Canvas uiCanvas;
    public GameObject banner; // 横幅面板
    private Texture2D screenImage; // 新增字段用于保存屏幕图像

    // 旋转角度
    private float rotationAngle = 45f;
    // 缩放比例
    private float scaleFactorIncrease = 1.2f;
    private float scaleFactorDecrease = 0.8f;

    private void Awake()
    {
        aRRaycastManager = GetComponent<ARRaycastManager>();
        aRPlaneManager = GetComponent<ARPlaneManager>();
    }

    void Start()
    {
        GameObject[] animalList = new GameObject[] { mudskipper, crab, frog, owl, bird };
        for (int i = 0; i < 5; i++)
        {
            animalList[i].SetActive(false);
        }
        animalList[GameManager.Instance.ar_id].SetActive(true);
        prefab = animalList[GameManager.Instance.ar_id];

        takePhotoButton.onClick.AddListener(TakePhoto);
        exitButton.onClick.AddListener(ToJournal);
        closeButton.onClick.AddListener(CloseLookAroundPanel);

        rotateClockwiseButton.onClick.AddListener(rotateClockwise);
        rotateCounterclockwiseButton.onClick.AddListener(rotateCounterclockwise);
        scaleSmallerButton.onClick.AddListener(scaleDown);
        scaleLargerButton.onClick.AddListener(scaleUp);
        shareButton.onClick.AddListener(SharePhoto);

        shareButton.gameObject.SetActive(false);
    }

    public void rotateClockwise()
    {
        currentObject.transform.Rotate(0, rotationAngle, 0);
    }

    public void rotateCounterclockwise()
    {
        currentObject.transform.Rotate(0, -rotationAngle, 0);
    }

    public void scaleUp()
    {
        currentObject.transform.localScale *= scaleFactorIncrease;
    }

    public void scaleDown()
    {
        currentObject.transform.localScale *= scaleFactorDecrease;
    }

    private void OnEnable()
    {
        EnhancedTouch.TouchSimulation.Enable();
        EnhancedTouch.EnhancedTouchSupport.Enable();
        EnhancedTouch.Touch.onFingerDown += FingerDown;

        // 订阅平面生成事件
        aRPlaneManager.planesChanged += OnPlanesChanged;
    }

    private void OnDisable()
    {
        EnhancedTouch.TouchSimulation.Disable();
        EnhancedTouch.EnhancedTouchSupport.Disable();
        EnhancedTouch.Touch.onFingerDown -= FingerDown;

        // 取消订阅
        aRPlaneManager.planesChanged -= OnPlanesChanged;
    }

    private bool IsPointerOverUIObject()
    {
        var touchPosition = Touchscreen.current.position.ReadValue();
        var eventData = new PointerEventData(EventSystem.current) { position = touchPosition };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
    }

    private void FingerDown(EnhancedTouch.Finger finger)
    {
        if (finger.index != 0) return; // Ignore if not the first finger

        if (IsPointerOverUIObject())
        {
            return; // Do not proceed if touching the UI
        }

        if (aRRaycastManager.Raycast(finger.currentTouch.screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            foreach (ARRaycastHit hit in hits)
            {
                Pose pose = hit.pose;

                if (currentObject == null)
                {
                    currentObject = Instantiate(prefab, pose.position, pose.rotation);

                    // 实例化5x5的平面并设置位置
                    groundPlane = Instantiate(groundPlanePrefab, pose.position, Quaternion.identity);
                    groundPlane.transform.localScale = new Vector3(5, 1, 5); // 确保平面大小为5x5

                    // Hide planes after placing the object for the first time
                    if (!planesHidden)
                    {
                        planesHidden = true;
                        planeImage.SetActive(false);
                        CanvasGroup canvasGroup = phoneImage.GetComponent<CanvasGroup>();
                        if (canvasGroup != null)
                        {
                            canvasGroup.alpha = 0; // 设置透明度为0
                            canvasGroup.interactable = false; // 禁用交互
                            canvasGroup.blocksRaycasts = false; // 禁用射线检测
                        }
                        instructionText.SetActive(false);
                        HideAllPlanes(); // 调用隐藏平面的函数
                    }
                }
                else
                {
                    currentObject.transform.position = pose.position;
                    // 更新平面位置
                    groundPlane.transform.position = new Vector3(pose.position.x, groundPlane.transform.position.y, pose.position.z);
                }
            }
        }
    }

    private void OnPlanesChanged(ARPlanesChangedEventArgs eventArgs)
    {
        // 不再隐藏平面，保持平面可见
    }

    // 新增函数：隐藏所有平面
    private void HideAllPlanes()
    {
        foreach (var plane in aRPlaneManager.trackables)
        {
            plane.gameObject.SetActive(false); // 将所有平面设置为不可见
        }
    }

    public void ToJournal()
    {
        SceneManager.LoadScene("JournalPage1");
    }

    private void CloseLookAroundPanel()
    {
        lookAroundPanel.SetActive(false);
    }

    private void TakePhoto()
    {
        StartCoroutine(CaptureAndSavePhoto());
        StartCoroutine(ShowBanner());
        shareButton.gameObject.SetActive(true);
    }

private IEnumerator CaptureAndSavePhoto()
    {
        uiCanvas.gameObject.SetActive(false);
        takePhotoButton.interactable = false;

        yield return new WaitForEndOfFrame();

        screenImage = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenImage.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenImage.Apply();

        // 保存到相册
        NativeGallery.SaveImageToGallery(screenImage, "AR Photos", "ARPhoto_{0}.png");

        uiCanvas.gameObject.SetActive(true);
        planeImage.SetActive(false);
        phoneImage.SetActive(false);
        takePhotoButton.interactable = true;
    }

        private void SharePhoto()
    {
        // 将Texture2D转换为PNG格式
        byte[] imageBytes = screenImage.EncodeToPNG();

        // 创建一个临时文件路径
        string path = System.IO.Path.Combine(Application.temporaryCachePath, "shared_image.png");
        System.IO.File.WriteAllBytes(path, imageBytes);

        // 使用NativeShare插件分享图片
        SunShineNativeShare. instance.ShareSingleFile(path,SunShineNativeShare.TYPE_IMAGE,"","");
    }

    private IEnumerator ShowBanner()
    {
        banner.SetActive(true);
        yield return new WaitForSeconds(3);
        banner.SetActive(false);
    }

    private void Update()
    {
        if(planesHidden)
        {
            HideAllPlanes();
        }
    }
}