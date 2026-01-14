public interface IHandDetector
{
    // Kamera frame'inden elde el var mý?
    bool Detect(byte[] rgb, int width, int height);
}
