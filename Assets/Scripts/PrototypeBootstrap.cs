using UnityEngine;

public sealed class PrototypeBootstrap : MonoBehaviour
{
    private void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.58f, 0.61f, 0.68f);
        RenderSettings.skybox = null;
        Camera.main.backgroundColor = new Color(0.42f, 0.62f, 0.82f);

        CreateGround();
        CreatePlayer();
        CreateLighting();
    }

    private void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground - Empty Test World";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(100f, 1f, 100f);
        var renderer = ground.GetComponent<Renderer>();
        renderer.material = MakeMaterial(new Color(0.25f, 0.29f, 0.32f), 0.05f, 0.1f);
    }

    private void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0.1f, 0f);

        CharacterController motor = player.AddComponent<CharacterController>();
        motor.height = 1.82f;
        motor.radius = 0.29f;
        motor.center = new Vector3(0f, 0.91f, 0f);
        motor.slopeLimit = 48f;
        motor.stepOffset = 0.3f;
        motor.skinWidth = 0.045f;

        ProceduralCharacter visual = player.AddComponent<ProceduralCharacter>();
        visual.Build();

        ThirdPersonController movement = player.AddComponent<ThirdPersonController>();
        movement.character = visual;

        ThirdPersonCamera follow = Camera.main.gameObject.AddComponent<ThirdPersonCamera>();
        follow.target = player.transform;
        follow.controller = movement;
    }

    private void CreateLighting()
    {
        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.color = new Color(1f, 0.94f, 0.84f);
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
    }

    public static Material MakeMaterial(Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        return material;
    }
}
