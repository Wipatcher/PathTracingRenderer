using PathTracingLib.Textures;

namespace PathTracingLib;

public struct Material
{
    public Texture Texture = new SolidColorTexture(Vector3.One);
    public Vector3 EmissionColor = Vector3.Zero;
    public double Roughness = 1, EmissionStrength = 0;
    
    public Material(){}

    public Material SetTexture(Texture texture)
    {
        Texture = texture;
        return this;
    }

    public Material SetEmissionColor(Vector3 color)
    {
        EmissionColor = color;
        return this;
    }

    public Material SetRoughness(double value)
    {
        Roughness = value;
        return this;
    }

    public Material SetEmissionStrength(double value)
    {
        EmissionStrength = value;
        return this;
    }
}