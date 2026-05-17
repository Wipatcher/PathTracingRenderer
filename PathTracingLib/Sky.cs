namespace PathTracingLib;

public class Sky
{
    private Vector3 color1;
    private Vector3 color2;
    private Vector3 sunColor;
    private Vector3 sunDirection;
    private double skyEmissionStrength;
    private double sunEmissionStrength;
    public double sunCosine;
    
    public Vector3 GetSkyEmission(Ray ray)
    {
        double c = Vector3.Dot(ray.Direction, sunDirection);
        if (c > sunCosine)
        {
            return sunColor * (float)sunEmissionStrength;
        }
        
        double u = ray.Direction.Y * 0.5 + 0.5;

        return (color1 + (color2 - color1) * (float)u) * (float)skyEmissionStrength;
    }

    public Sky SetColor1(Vector3 color)
    {
        color1 = color;
        return this;
    }
    
    public Sky SetColor2(Vector3 color)
    {
        color2 = color;
        return this;
    }

    public Sky SetSunColor(Vector3 color)
    {
        sunColor = color;
        return this;
    }

    public Sky SetSunDirection(Vector3 direction)
    {
        sunDirection = direction;
        return this;
    }

    public Sky SetSkyEmissionStrength(double value)
    {
        skyEmissionStrength = value;
        return this;
    }

    public Sky SetSunEmissionStrength(double value)
    {
        sunEmissionStrength = value;
        return this;
    }

    public Sky SetSunCosine(double value)
    {
        sunCosine = value;
        return this;
    }
}