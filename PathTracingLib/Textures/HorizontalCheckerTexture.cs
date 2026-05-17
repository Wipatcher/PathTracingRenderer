namespace PathTracingLib.Textures;

public class HorizontalCheckerTexture : Texture
{
    private double size;
    private Vector3 color1, color2;

    public HorizontalCheckerTexture(double size, Vector3 color1, Vector3 color2)
    {
        this.size = size;
        this.color1 = color1;
        this.color2 = color2;
    }
    
    public override Vector3 GetAlbedo(Vector3 hitPoint)
    {
        return (Math.Floor(hitPoint.X / size) + Math.Floor(hitPoint.Z / size)) % 2 == 0 ? color1 : color2;
    }
}