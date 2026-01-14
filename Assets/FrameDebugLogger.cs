using UnityEngine;
using Vuforia;

public class FrameDebugLogger : MonoBehaviour
{
    public VuforiaFrameProvider provider;

    void Update()
    {
        if (!provider) return;

        Image img = provider.GetLatestImage();
        if (img != null && Time.frameCount % 60 == 0)
        {
            Debug.Log($"[FrameDebug] Frame: {img.Width}x{img.Height} Format={img.PixelFormat}");
        }
    }
}
