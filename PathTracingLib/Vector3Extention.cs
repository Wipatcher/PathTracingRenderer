namespace PathTracingLib;

public static class Vector3Extension
{
    private static ThreadLocal<Random> random = new ThreadLocal<Random>(() => new Random());
    
    extension(Vector3)
    {
        public static Vector3 GetDiffuseVector3(Vector3 normal)
        {
            Vector3 randomVector;
        
            while (true)
            {
                double x = Utils.GetRandomDouble(-1, 1), y = Utils.GetRandomDouble(-1, 1), z = Utils.GetRandomDouble(-1, 1);

                double lengthSquared = x * x + y * y + z * z;
                if (lengthSquared > 1 || lengthSquared == 0) continue;
            
                randomVector = Vector3.Normalize(new Vector3((float)x, (float)y, (float)z));
            
                break;
            }

            Vector3 finalVector3 = (randomVector + normal).Length() > 0 ? Vector3.Normalize(randomVector + normal) : normal;
            return finalVector3;
        }
    }
}