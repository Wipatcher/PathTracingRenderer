namespace PathTracingLib.Textures;

public abstract class Texture
{
    public abstract Vector3 GetAlbedo(Vector3 hitPoint);
}