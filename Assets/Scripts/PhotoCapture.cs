using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using NativeGalleryNamespace; // Ensure NativeGallery is imported

public class PhotoCapture : MonoBehaviour
{
    public Button takePhotoButton; // Assign this in the inspector

    private void Start()
    {
        takePhotoButton.onClick.AddListener(TakePhoto);
    }

    private void TakePhoto()
    {
        StartCoroutine(CaptureAndSavePhoto());
    }

    private IEnumerator CaptureAndSavePhoto()
    {
        // Disable the UI
        takePhotoButton.interactable = false;

        // Wait for the end of the frame to ensure the UI is hidden
        yield return new WaitForEndOfFrame();

        // Capture the screenshot
        Texture2D screenImage = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenImage.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenImage.Apply();

        // Save the image to the gallery
        NativeGallery.SaveImageToGallery(screenImage, "AR Photos", "ARPhoto_{0}.png");

        // Clean up
        Destroy(screenImage);

        // Re-enable the UI
        takePhotoButton.interactable = true;
    }
}