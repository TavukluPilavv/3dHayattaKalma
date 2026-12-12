using UnityEngine;
using UnityEngine.Rendering;

public class SurvivalGameBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureGame()
    {
        if (FindObjectOfType<SurvivalGameManager>() != null) return;
        var root = new GameObject("3D Hayatta Kalma - Game");
        root.AddComponent<SurvivalGameManager>();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.035f, 0.12f, 0.19f);
        RenderSettings.fogDensity = 0.006f;
        BuildWorld();
    }

    void BuildWorld()
    {
        if (FindObjectOfType<Camera>() == null)
        {
            var camObj = new GameObject("Third Person Camera");
            var cam = camObj.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = 68;
            camObj.AddComponent<AudioListener>();
            camObj.transform.position = new Vector3(0, 6, -9);
        }
        var sunObj = new GameObject("Sun");
        var sun = sunObj.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sunObj.transform.rotation = Quaternion.Euler(35, -25, 0);
        var ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ocean.name = "Endless Ocean";
        ocean.transform.position = new Vector3(0, -1.2f, 0);
        ocean.transform.localScale = new Vector3(1000, 1, 1000);
        ocean.GetComponent<Renderer>().material = MakeMaterial(new Color(0.015f, 0.16f, 0.23f), 0.75f);
        BuildRaft();
        BuildShipIntro();
        BuildPlayer();
        BuildStorm();
        var cycle = sunObj.AddComponent<DayNightCycle>();
        cycle.enabled = true;
    }

    Material MakeMaterial(Color color, float smoothness)
    {
        var shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        material.SetFloat("_Glossiness", smoothness);
        return material;
    }

    void BuildRaft()
    {
        var raft = new GameObject("Player Raft");
        raft.transform.position = Vector3.zero;
        raft.AddComponent<RaftFloatMotion>();
        for (int i = 0; i < 7; i++)
        {
            var log = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            log.name = "Raft Log";
            log.transform.SetParent(raft.transform);
            log.transform.localPosition = new Vector3((i - 3) * 0.55f, 0, 0);
            log.transform.localRotation = Quaternion.Euler(0, 0, 90);
            log.transform.localScale = new Vector3(0.42f, 1.9f, 0.42f);
            log.GetComponent<Renderer>().material = MakeMaterial(new Color(0.29f, 0.16f, 0.075f), 0.18f);
        }
        var deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.name = "Raft Deck";
        deck.transform.SetParent(raft.transform);
        deck.transform.localPosition = new Vector3(0, 0.28f, 0);
        deck.transform.localScale = new Vector3(4.1f, 0.18f, 2.5f);
        deck.GetComponent<Renderer>().material = MakeMaterial(new Color(0.38f, 0.23f, 0.12f), 0.2f);
        var mast = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        mast.name = "Raft Mast";
        mast.transform.SetParent(raft.transform);
        mast.transform.localPosition = new Vector3(0, 1.4f, 0.35f);
        mast.transform.localScale = new Vector3(0.12f, 1.4f, 0.12f);
        mast.GetComponent<Renderer>().material = MakeMaterial(new Color(0.2f, 0.12f, 0.07f), 0.15f);
    }

    void BuildShipIntro()
    {
        var ship=new GameObject("Sinking Ship");
        ship.transform.position=new Vector3(0,1.2f,17f);
        ship.AddComponent<ShipSinkingSequence>();
        var hull=GameObject.CreatePrimitive(PrimitiveType.Cube);
        hull.transform.SetParent(ship.transform);hull.transform.localPosition=Vector3.zero;hull.transform.localScale=new Vector3(7f,1.3f,15f);
        hull.GetComponent<Renderer>().material=MakeMaterial(new Color(.12f,.13f,.15f),.25f);
        var deck=GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.transform.SetParent(ship.transform);deck.transform.localPosition=new Vector3(0,1f,-1f);deck.transform.localScale=new Vector3(6f,.6f,8f);
        deck.GetComponent<Renderer>().material=MakeMaterial(new Color(.28f,.2f,.14f),.2f);
        var mast=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        mast.transform.SetParent(ship.transform);mast.transform.localPosition=new Vector3(0,4f,1f);mast.transform.localScale=new Vector3(.22f,3f,.22f);
        mast.GetComponent<Renderer>().material=MakeMaterial(new Color(.12f,.08f,.05f),.1f);
    }

    void BuildPlayer()
    {
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Survivor";
        player.transform.position = new Vector3(0, 1.2f, -0.25f);
        player.transform.localScale = new Vector3(0.55f, 0.9f, 0.55f);
        player.GetComponent<Renderer>().material = MakeMaterial(new Color(0.12f, 0.22f, 0.28f), 0.2f);
        player.AddComponent<CharacterController>();
        player.AddComponent<ThirdPersonRaftController>();
    }

    void BuildStorm()
    {
        var rainObj = new GameObject("Storm Rain");
        var ps = rainObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 1.4f;
        main.startSpeed = 22;
        main.startSize = 0.035f;
        main.maxParticles = 12000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission;
        emission.rateOverTime = 2600;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(45, 1, 45);
        rainObj.transform.position = new Vector3(0, 14, 0);
        ps.Play();
        var weather = rainObj.AddComponent<StormWeather>();
        weather.enabled = true;
    }
}
