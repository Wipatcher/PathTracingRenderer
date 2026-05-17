namespace PathTracingLib;

public static class Utils
{
    private static ThreadLocal<Random> random = new ThreadLocal<Random>(() => new Random());
    //private static Random random = new Random();
    
    public static double ToRadians(double degrees)
    {
        return degrees / 180 * Math.PI;
    }

    public static double GetRandomDouble(double min, double max)
    {
        return min + (max - min) * random.Value.NextDouble();
    }
    
    public static Vector3 GammaCorrection(Vector3 color)
    {
        return new Vector3((float)Math.Pow(color.X, 1 / 2.2), (float)Math.Pow(color.Y, 1 / 2.2), (float)Math.Pow(color.Z, 1 / 2.2));
    }
    
    public static Vector3 ToneMap(Vector3 color)
    {
        return color / (Vector3.One + color);
    }
    
    /*public static Vector3 GetDiffuseVector3(Vector3 normal)
    {
        Vector3 randomVector;
        
        while (true)
        {
            double x = random.NextDouble() * 2 - 1, y = random.NextDouble() * 2 - 1, z = random.NextDouble() * 2 - 1;

            if (Math.Sqrt(x * x + y * y + z * z) > 1) continue;
            randomVector = Vector3.Normalize(new Vector3((float)x, (float)y, (float)z));
            
            if(Vector3.Dot(randomVector, normal) < 0) continue;
            
            break;
        }
        
        return randomVector;
    }*/
}