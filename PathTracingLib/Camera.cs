namespace PathTracingLib;

public sealed class Camera
{
    public Vector3 Position { get; }
    public Vector3 Forward, Right, Up;

    private double fov;
    
    public Camera(Vector3 position, double fov)
    {
        Position = position;
        this.fov = Utils.ToRadians(fov);
    }

    public Ray GetRay(Vector2 uv)
    {
        return new Ray(Position, Vector3.Normalize(new Vector3(uv, 1)));
    }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    /*public Vector3 RenderPixel(Vector3 cameraRayDirection, int samples)
    {
        Vector3 sampleColor = Vector3.Zero;
        for (int sample = 0; sample < samples; sample++)
        {
            Vector3 pixelColor = Vector3.One;

            Ray ray = new Ray(Position, cameraRayDirection);
                    
            bool intersectionWithLight = false;
            for (int reflections = 0; reflections < 10; reflections++)
            {
                HitInfo hitInfo = Scene.GetHitInfo(ray);

                if (hitInfo.HasIntersection)
                {
                    pixelColor *= hitInfo.Material.Color;

                    if (hitInfo.Material.IsEmissive)
                    {
                        intersectionWithLight = true;
                        break;
                    }

                    Vector3 diffuseVector = VMath.GetDiffuseVector3(hitInfo.Normal);
                    Vector3 reflectedVector = Vector3.Reflect(ray.Direction, hitInfo.Normal);
                    
                    ray.Origin = hitInfo.HitPoint + hitInfo.Normal * 0.0001f;
                    ray.Direction = Vector3.Normalize(reflectedVector + (diffuseVector - reflectedVector) * (float)hitInfo.Material.Roughness);
                }
                else break;
            }


            if (!intersectionWithLight) pixelColor = Vector3.Zero;

            sampleColor += pixelColor;
        }

        sampleColor /= samples;
        
        return sampleColor;
    }*/
}