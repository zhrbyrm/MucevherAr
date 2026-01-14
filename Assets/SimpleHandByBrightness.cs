using UnityEngine;

public class SimpleHandByBrightness : MonoBehaviour
{
    [Header("Tuning")]
    [Range(0f, 1f)] public float darknessThreshold = 0.35f; // daha küçük = daha karanlýk
    public int sampleStep = 40; // hýz için: her 40 pikselde bir örnekle
    public bool debugLog = false;

    private float baseline = -1f;
    public bool CalibrateOnStart = true;

    void Start()
    {
        if (CalibrateOnStart) baseline = -1f; // ilk birkaç framede baseline toplayacaðýz
    }

    // HandDetectionManager'ýn çaðýracaðý fonksiyon
    public bool Detect(byte[] rgb, int width, int height)
    {
        if (rgb == null || rgb.Length < width * height * 3) return false;

        // Ortalama parlaklýk (0..1)
        float avg = AverageLuma(rgb, width, height, sampleStep);

        // baseline: ilk ölçümü referans al (istersen 1-2 saniye el göstermeden çalýþtýr)
        if (baseline < 0f) baseline = avg;

        // El yaklaþýnca luma düþer. Baseline'a göre de bakabiliriz:
        // bool hand = avg < baseline * darknessThreshold;
        bool hand = avg < darknessThreshold;

        if (debugLog && Time.frameCount % 30 == 0)
            Debug.Log($"[Brightness] avg={avg:0.000} baseline={baseline:0.000} hand={hand}");

        return hand;
    }

    private float AverageLuma(byte[] rgb, int w, int h, int step)
    {
        long sum = 0;
        long count = 0;

        // RGB888: [R,G,B, R,G,B...]
        int totalPixels = w * h;
        for (int p = 0; p < totalPixels; p += step)
        {
            int i = p * 3;
            byte r = rgb[i];
            byte g = rgb[i + 1];
            byte b = rgb[i + 2];

            // Luma approx: 0.299R + 0.587G + 0.114B
            int y = (299 * r + 587 * g + 114 * b) / 1000;
            sum += y;
            count++;
        }

        return (count == 0) ? 1f : (sum / (255f * count));
    }
}
