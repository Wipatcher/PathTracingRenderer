namespace PathTracingLib;

public static class Renderer
{

    public static Vector3[,] RenderImage(Camera camera, Scene scene, int width, int height, int samples, int bounces)
    {
        double aspectRatio = (double)width / height;
        
        Vector3[,] buffer = new Vector3[height, width];
        Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++)
            {
                
                Vector2 uv = new Vector2((2 * x / ((float)width - 1) - 1) * (float)aspectRatio, -2 * y / ((float)height - 1) + 1);
                
                Vector3 color = Utils.GammaCorrection(Utils.ToneMap(Renderer.RenderPixel(camera, scene, uv, samples, bounces)));
                //Vector3 color = Utils.ToneMap(camera.RenderPixel(rayDirection, samples, 10));
                
                
                buffer[y, x] = color;
            }
        });

        return buffer;
    }
    
    public static Vector3 RenderPixel(Camera camera, Scene scene, Vector2 uv, int samples, int bounces)
    {
        Vector3 finalColor = Vector3.Zero;
        for (int sample = 0; sample < samples; sample++)
        {
            finalColor += TraceRay(scene, camera.GetRay(uv), bounces);
        }

        return finalColor / samples;
    }

    public static Vector3 TraceRay(Scene scene, Ray ray, int bounces)
    {
        Vector3 accumulatedLight = Vector3.Zero, throughput = Vector3.One;
        for (int bounce = 0; bounce < bounces; bounce++)
        {
            HitInfo hitInfo = scene.GetHitInfo(ray);

            if (hitInfo.HasIntersection)
            {
                accumulatedLight += throughput * hitInfo.Material.EmissionColor * (float)hitInfo.Material.EmissionStrength;
                
                Vector3 albedo = hitInfo.Material.Texture.GetAlbedo(hitInfo.HitPoint);
                if (albedo == Vector3.Zero) break;
                
                throughput *= albedo;


                Vector3 diffuseVector = Vector3.GetDiffuseVector3(hitInfo.Normal), specularVector = Vector3.Reflect(ray.Direction, hitInfo.Normal);
                    
                ray.Origin = hitInfo.HitPoint + hitInfo.Normal * 0.001f;
                ray.Direction = Vector3.Normalize(specularVector + (diffuseVector - specularVector) * (float)hitInfo.Material.Roughness);
            }
            else
            {
                accumulatedLight += throughput * scene.Sky.GetSkyEmission(ray);
                break;
            }
        }

        return accumulatedLight;
    }
}