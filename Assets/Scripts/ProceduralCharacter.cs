using UnityEngine;

public sealed class ProceduralCharacter : MonoBehaviour
{
    public Transform leftArm, rightArm, leftLeg, rightLeg;
    public Transform leftForearm, rightForearm, leftShin, rightShin;
    public Transform torso, head;
    private float animClock;
    private float blend;

    public void Build()
    {
        Material skin = PrototypeBootstrap.MakeMaterial(new Color(0.72f, 0.48f, 0.32f), 0f, 0.25f);
        Material shirt = PrototypeBootstrap.MakeMaterial(new Color(0.12f, 0.34f, 0.72f), 0f, 0.35f);
        Material pants = PrototypeBootstrap.MakeMaterial(new Color(0.12f, 0.15f, 0.2f), 0f, 0.25f);
        Material shoes = PrototypeBootstrap.MakeMaterial(new Color(0.055f, 0.06f, 0.075f), 0f, 0.2f);
        Material hair = PrototypeBootstrap.MakeMaterial(new Color(0.09f, 0.055f, 0.035f), 0f, 0.15f);

        torso = Part(PrimitiveType.Capsule, "Torso", transform, new Vector3(0f, 1.12f, 0f), new Vector3(0.48f, 0.43f, 0.27f), shirt);
        Part(PrimitiveType.Sphere, "Neck", transform, new Vector3(0f, 1.48f, 0f), new Vector3(0.14f, 0.13f, 0.14f), skin);

        head = Part(PrimitiveType.Sphere, "Head", transform, new Vector3(0f, 1.68f, 0f), new Vector3(0.25f, 0.31f, 0.235f), skin);
        Part(PrimitiveType.Sphere, "Hair", head, new Vector3(0f, 0.67f, -0.015f), new Vector3(1.03f, 0.48f, 1.02f), hair);
        Part(PrimitiveType.Sphere, "Nose", head, new Vector3(0f, -0.02f, 0.98f), new Vector3(0.13f, 0.13f, 0.13f), skin);
        Part(PrimitiveType.Sphere, "Left Ear", head, new Vector3(-0.98f, 0f, 0f), new Vector3(0.2f, 0.3f, 0.24f), skin);
        Part(PrimitiveType.Sphere, "Right Ear", head, new Vector3(0.98f, 0f, 0f), new Vector3(0.2f, 0.3f, 0.24f), skin);

        Part(PrimitiveType.Sphere, "Pelvis", transform, new Vector3(0f, 0.79f, 0f), new Vector3(0.37f, 0.22f, 0.25f), pants);

        leftArm = MakeLimb("Left Upper Arm", new Vector3(-0.31f, 1.38f, 0f), skin, 0.39f, 0.105f);
        rightArm = MakeLimb("Right Upper Arm", new Vector3(0.31f, 1.38f, 0f), skin, 0.39f, 0.105f);
        leftForearm = MakeLimb("Left Forearm", new Vector3(0f, -0.39f, 0f), skin, 0.36f, 0.085f, leftArm);
        rightForearm = MakeLimb("Right Forearm", new Vector3(0f, -0.39f, 0f), skin, 0.36f, 0.085f, rightArm);
        Part(PrimitiveType.Sphere, "Left Hand", leftForearm, new Vector3(0f, -0.43f, 0f), new Vector3(0.11f, 0.13f, 0.1f), skin);
        Part(PrimitiveType.Sphere, "Right Hand", rightForearm, new Vector3(0f, -0.43f, 0f), new Vector3(0.11f, 0.13f, 0.1f), skin);

        leftLeg = MakeLimb("Left Thigh", new Vector3(-0.18f, 0.76f, 0f), pants, 0.48f, 0.14f);
        rightLeg = MakeLimb("Right Thigh", new Vector3(0.18f, 0.76f, 0f), pants, 0.48f, 0.14f);
        leftShin = MakeLimb("Left Shin", new Vector3(0f, -0.48f, 0f), pants, 0.46f, 0.105f, leftLeg);
        rightShin = MakeLimb("Right Shin", new Vector3(0f, -0.48f, 0f), pants, 0.46f, 0.105f, rightLeg);
        Part(PrimitiveType.Sphere, "Left Shoe", leftShin, new Vector3(0f, -0.53f, 0.11f), new Vector3(0.15f, 0.105f, 0.25f), shoes);
        Part(PrimitiveType.Sphere, "Right Shoe", rightShin, new Vector3(0f, -0.53f, 0.11f), new Vector3(0.15f, 0.105f, 0.25f), shoes);

        // Small collar detail gives the shirt a finished silhouette.
        Part(PrimitiveType.Sphere, "Collar", transform, new Vector3(0f, 1.46f, 0.015f), new Vector3(0.18f, 0.07f, 0.16f), shirt);
    }

    private Transform MakeLimb(string label, Vector3 localPosition, Material material, float length, float radius, Transform parent = null)
    {
        Transform owner = parent == null ? transform : parent;
        GameObject pivot = new GameObject(label + " Pivot");
        pivot.transform.SetParent(owner, false);
        pivot.transform.localPosition = localPosition;
        Part(PrimitiveType.Capsule, label, pivot.transform, new Vector3(0f, -length * 0.5f, 0f), new Vector3(radius, length * 0.5f, radius), material);
        return pivot.transform;
    }

    private GameObject Part(PrimitiveType type, string label, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = label;
        item.transform.SetParent(parent, false);
        item.transform.localPosition = localPosition;
        item.transform.localRotation = Quaternion.identity;
        item.transform.localScale = localScale;
        Collider collider = item.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        item.GetComponent<Renderer>().material = material;
        return item;
    }

    public void Animate(float movementAmount, bool running, float deltaTime)
    {
        float target = Mathf.Clamp01(movementAmount);
        blend = Mathf.MoveTowards(blend, target, deltaTime * 7f);
        animClock += deltaTime * (running ? 10.5f : 7f);
        float wave = Mathf.Sin(animClock) * blend;
        float counterWave = Mathf.Sin(animClock + Mathf.PI) * blend;

        leftLeg.localRotation = Quaternion.Euler(wave * 48f, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(counterWave * 48f, 0f, 0f);
        leftShin.localRotation = Quaternion.Euler(Mathf.Max(0f, -wave) * 55f, 0f, 0f);
        rightShin.localRotation = Quaternion.Euler(Mathf.Max(0f, -counterWave) * 55f, 0f, 0f);

        leftArm.localRotation = Quaternion.Euler(counterWave * 38f - 4f, 0f, -7f);
        rightArm.localRotation = Quaternion.Euler(wave * 38f - 4f, 0f, 7f);
        leftForearm.localRotation = Quaternion.Euler(-18f - Mathf.Max(0f, wave) * 24f, 0f, 0f);
        rightForearm.localRotation = Quaternion.Euler(-18f - Mathf.Max(0f, counterWave) * 24f, 0f, 0f);

        torso.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(animClock * 0.5f) * blend * 2f);
        head.localRotation = Quaternion.Euler(0f, Mathf.Sin(animClock * 0.3f) * 2f, 0f);
    }
}
