using UnityEngine;

/// <summary>
/// Gerçek el algýlama yerine test amaçlý kullanýlýr.
/// H tuþu  -> el algýlandý
/// J tuþu  -> el kayboldu
/// </summary>
public class MockHandDetector : MonoBehaviour, IHandDetector
{
    private bool handVisible = false;

    public bool Detect(byte[] rgb, int width, int height)
    {
        // TEST KONTROLLERÝ
        if (Input.GetKeyDown(KeyCode.H))
        {
            handVisible = true;
            Debug.Log("[MockHandDetector] El ALGILANDI (H)");
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            handVisible = false;
            Debug.Log("[MockHandDetector] El KAYBOLDU (J)");
        }

        return handVisible;
    }
}
