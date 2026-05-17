namespace PathTracingLib.Textures;

public class SolidColorTexture : Texture
{
    private Vector3 color;
    
    public static readonly SolidColorTexture White = new SolidColorTexture(new Vector3(1, 1, 1));
    public static readonly SolidColorTexture Red = new SolidColorTexture(new Vector3(1, 0, 0));
    public static readonly SolidColorTexture Green = new SolidColorTexture(new Vector3(0, 1, 0));
    public static readonly SolidColorTexture Blue = new SolidColorTexture(new Vector3(0, 0, 1));
    public static readonly SolidColorTexture Black = new SolidColorTexture(new Vector3(0, 0, 0));
    

    public SolidColorTexture(Vector3 color)
    {
        this.color = color;
    }
    
    public override Vector3 GetAlbedo(Vector3 hitPoint)
    {
        return color;
    }
}