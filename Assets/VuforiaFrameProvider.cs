using UnityEngine;
using Vuforia;

public class VuforiaFrameProvider : MonoBehaviour
{
    public PixelFormat pixelFormat = PixelFormat.RGB888;

    private bool formatSet = false;

    void Start()
    {
        VuforiaApplication.Instance.OnVuforiaStarted += OnVuforiaStarted;
        VuforiaApplication.Instance.OnVuforiaStopped += OnVuforiaStopped;
    }

    void OnDestroy()
    {
        if (VuforiaApplication.Instance != null)
        {
            VuforiaApplication.Instance.OnVuforiaStarted -= OnVuforiaStarted;
            VuforiaApplication.Instance.OnVuforiaStopped -= OnVuforiaStopped;
        }
    }

    void OnVuforiaStarted()
    {
        // YENÝ API
        formatSet = VuforiaBehaviour.Instance.CameraDevice.SetFrameFormat(pixelFormat, true);
        Debug.Log($"[VuforiaFrameProvider] SetFrameFormat({pixelFormat}) = {formatSet}");
    }

    void OnVuforiaStopped()
    {
        formatSet = false;
    }

    public Image GetLatestImage()
    {
        if (!formatSet) return null;

        // YENÝ API
        return VuforiaBehaviour.Instance.CameraDevice.GetCameraImage(pixelFormat);
    }
}
