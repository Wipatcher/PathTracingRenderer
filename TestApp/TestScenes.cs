using System.Numerics;
using PathTracingLib;
using PathTracingLib.Primitives;
using PathTracingLib.Textures;

namespace TestApp;

public class TestScenes
{
    public static readonly Scene TestScene1 = GetTestScene1();
    public static readonly Scene TestScene2 = GetTestScene2();
    public static readonly Scene TestScene3 = GetTestScene3();
    public static readonly Scene TestScene4 = GetTestScene4();
    
    private static Scene GetTestScene1()
    {
        Scene scene = new Scene();

        HorizontalCheckerTexture horizontalCheckerTexture = new HorizontalCheckerTexture(0.5, Vector3.One, Vector3.Zero);

        PlanePrimitive frontPlane = new PlanePrimitive(new Vector3(0, 0, 5), new Vector3(0, 0, -1), 
            new Material().SetTexture(SolidColorTexture.White).SetRoughness(1));
        PlanePrimitive topPlane = new PlanePrimitive(new Vector3(0, 5, 0), new Vector3(0, -1, 0), 
            new Material().SetTexture(SolidColorTexture.White).SetRoughness(1));
        PlanePrimitive bottomPlane = new PlanePrimitive(new Vector3(0, 0, 0), new Vector3(0, 1, 0), 
            new Material().SetTexture(horizontalCheckerTexture).SetRoughness(1));
        PlanePrimitive leftPlane = new PlanePrimitive(new Vector3(-5, 0, 0), new Vector3(1, 0, 0), 
            new Material().SetTexture(SolidColorTexture.Red).SetRoughness(1));
        PlanePrimitive rightPlane = new PlanePrimitive(new Vector3(5, 0, 0), new Vector3(-1, 0, 0),
            new Material().SetTexture(SolidColorTexture.Green).SetRoughness(1));
        PlanePrimitive darkPlane = new PlanePrimitive(new Vector3(0, 0, 0), new Vector3(0, 0, 1),
            new Material().SetTexture(SolidColorTexture.Black));

        SpherePrimitive sphere1 = new SpherePrimitive(new Vector3(-3, 1, 3), 0.5, new Material().SetTexture(SolidColorTexture.White).SetRoughness(1));
        SpherePrimitive sphere2 = new SpherePrimitive(new Vector3(-1, 1, 3), 0.5, new Material().SetTexture(SolidColorTexture.White).SetRoughness(0.5));
        SpherePrimitive sphere3 = new SpherePrimitive(new Vector3(1, 1, 3), 0.5, new Material().SetTexture(SolidColorTexture.White).SetRoughness(0.3));
        SpherePrimitive sphere4 = new SpherePrimitive(new Vector3(3, 1, 3), 0.5, new Material().SetTexture(SolidColorTexture.White).SetRoughness(0));
        
        DiskPrimitive lightDisk = new DiskPrimitive(new Vector3(0, 5, 3), new Vector3(0, -1, 0), 1,
            new Material().SetTexture(SolidColorTexture.Black).SetRoughness(1).SetEmissionColor(Vector3.One).SetEmissionStrength(5));
        
        scene.AddObject(frontPlane);
        scene.AddObject(topPlane);
        scene.AddObject(bottomPlane);
        scene.AddObject(leftPlane);
        scene.AddObject(rightPlane);
        scene.AddObject(darkPlane);
        
        scene.AddObject(sphere1);
        scene.AddObject(sphere2);
        scene.AddObject(sphere3);
        scene.AddObject(sphere4);
        
        scene.AddObject(lightDisk);

        return scene;
    }
    
    private static Scene GetTestScene2()
    {
        Scene scene = new Scene();
        scene.Sky
            .SetColor1(new Vector3(0.9f, 1.0f, 1.0f))
            .SetColor2(new Vector3(0.1f, 0.6f, 0.8f))
            .SetSunColor(Vector3.One)
            .SetSunDirection(Vector3.Normalize(new Vector3(1, 0.5f, -1)))
            .SetSkyEmissionStrength(1)
            .SetSunEmissionStrength(30)
            .SetSunCosine(0.97);
        
        PlanePrimitive plane = new PlanePrimitive(new Vector3(0, 0, 0), new Vector3(0, 1, 0), 
            new Material().SetTexture(SolidColorTexture.White).SetRoughness(1));
        
        SpherePrimitive sphere1 = new SpherePrimitive(new Vector3(-2, 1, 4), 1,
            new Material().SetTexture(SolidColorTexture.White).SetRoughness(1));
        BoxPrimitive sphere2 = new BoxPrimitive(new Vector3(2, 1, 4), 1,
            new Material().SetTexture(SolidColorTexture.Red));
        
        scene.AddObject(plane);
        
        scene.AddObject(sphere1);
        scene.AddObject(sphere2);

        return scene;
    }
    
    private static Scene GetTestScene3()
    {
        Scene scene = new Scene();
        
        PlanePrimitive plane = new PlanePrimitive(new Vector3(0, 0, 0), new Vector3(0, 1, 0), 
            new Material().SetTexture(SolidColorTexture.White).SetRoughness(1));
        
        SpherePrimitive sphere1 = new SpherePrimitive(new Vector3(-3, 1, 3), 1,
            new Material().SetTexture(SolidColorTexture.White).SetRoughness(0.1));
        SpherePrimitive sphere2 = new SpherePrimitive(new Vector3(0, 0.5f, 3.5f), 0.5,
            new Material().SetTexture(SolidColorTexture.Green).SetRoughness(1));
        SpherePrimitive sphere3 = new SpherePrimitive(new Vector3(1, 0.5f, 3), 0.5,
            new Material().SetTexture(new SolidColorTexture(new Vector3(1, 1, 0))).SetRoughness(1));


        SpherePrimitive lightSource = new SpherePrimitive(new Vector3(1, 2, 5.5f), 2,
            new Material().SetTexture(SolidColorTexture.White).SetRoughness(1).SetEmissionColor(Vector3.One).SetEmissionStrength(5));
        
        scene.AddObject(plane);
        
        scene.AddObject(sphere1);
        scene.AddObject(sphere2);
        scene.AddObject(sphere3);
        
        scene.AddObject(lightSource);

        return scene;
    }

    private static Scene GetTestScene4()
    {
        Scene scene = new Scene();

        SpherePrimitive sphere = new SpherePrimitive(new Vector3(0, 2.5f, 2), 1,
            new Material().SetTexture(SolidColorTexture.Red));
        DiskPrimitive lightSource = new DiskPrimitive(new Vector3(1, 2 + 2.5f, 0), Vector3.Normalize(new Vector3(-1, 0, 1)), 1,
            new Material().SetTexture(SolidColorTexture.White).SetEmissionColor(Vector3.One).SetEmissionStrength(2));
        
        scene.AddObject(sphere);
        scene.AddObject(lightSource);
        
        return scene;
    }
}