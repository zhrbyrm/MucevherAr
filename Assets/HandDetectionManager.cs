using UnityEngine;
using Vuforia;

public class HandDetectionManager : MonoBehaviour
{
    [Header("Vuforia Frame Provider")]
    public VuforiaFrameProvider frameProvider;

    [Header("Hand Detector (Mock / Brightness)")]
    public MonoBehaviour detectorBehaviour; 

    private IHandDetector detector;          

    [Header("Reaction Object")]
    public GameObject reactionObject;

    [Header("Performance")]
    [Range(1, 10)]
    public int runEveryNFrames = 3;

    private bool lastHandVisible = false;

    void Awake()
    {
        detector = detectorBehaviour as IHandDetector;

        if (detector == null)
        {
            Debug.LogError("DetectorBehaviour IHandDetector implement etmiyor!");
            enabled = false;
            return;
        }

        if (reactionObject != null)
            reactionObject.SetActive(false);
    }

    void Update()
    {
        if (frameProvider == null || detector == null)
            return;

        if (Time.frameCount % runEveryNFrames != 0)
            return;

        Image img = frameProvider.GetLatestImage();
        if (img == null)
            return;

        byte[] pixels = img.Pixels;
        if (pixels == null || pixels.Length == 0)
            return;

        bool handVisible = detector.Detect(pixels, img.Width, img.Height);

        if (handVisible != lastHandVisible)
        {
            lastHandVisible = handVisible;

            if (reactionObject != null)
                reactionObject.SetActive(handVisible);

            Debug.Log("[HandDetectionManager] Hand Visible = " + handVisible);
        }
    }
}
