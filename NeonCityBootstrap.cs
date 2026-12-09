using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Prototype bootstrap: creates a simple playable city from Unity primitives.
// Add this component to an empty GameObject in a new 3D Core scene.
public class NeonCityBootstrap : MonoBehaviour
{
    public int cityBlocks = 5;
    public float blockSize = 34f;
    public float roadWidth = 9f;

    void Start()
    {
        CreateLighting();
        CreateGroundAndRoads();
        CreateBuildings();
        CreatePlayer();
        CreateTraffic();
        CreateMission();
        CreateHud();
    }

    void CreateLighting()
    {
        RenderSettings.ambientLight = new Color(0.38f, 0.40f, 0.48f);
        var sun = new GameObject("NeonCity Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
    }

    void CreateGroundAndRoads()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "City Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(12, 1, 12);
        ground.GetComponent<Renderer>().material.color = new Color(0.12f, 0.16f, 0.17f);

        float extent = cityBlocks * blockSize;
        for (int i = -cityBlocks; i <= cityBlocks; i++)
        {
            MakeRoad(new Vector3(i * blockSize, 0.015f, 0), new Vector3(roadWidth, 0.02f, extent * 2));
            MakeRoad(new Vector3(0, 0.02f, i * blockSize), new Vector3(extent * 2, 0.02f, roadWidth));
        }
    }

    void MakeRoad(Vector3 pos, Vector3 scale)
    {
        var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Road";
        road.transform.position = pos;
        road.transform.localScale = scale;
        road.GetComponent<Renderer>().material.color = new Color(0.045f, 0.05f, 0.065f);
    }

    void CreateBuildings()
    {
        var rng = new System.Random(17);
        for (int x = -cityBlocks; x < cityBlocks; x++)
        for (int z = -cityBlocks; z < cityBlocks; z++)
        {
            float cx = (x + 0.5f) * blockSize;
            float cz = (z + 0.5f) * blockSize;
            for (int n = 0; n < 3; n++)
            {
                float h = 8 + (float)rng.NextDouble() * 32;
                float px = cx + (float)(rng.NextDouble() - 0.5) * 17;
                float pz = cz + (float)(rng.NextDouble() - 0.5) * 17;
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.name = "Neon Building";
                b.transform.position = new Vector3(px, h / 2, pz);
                b.transform.localScale = new Vector3(5 + (float)rng.NextDouble() * 5, h, 5 + (float)rng.NextDouble() * 5);
                b.GetComponent<Renderer>().material.color = new Color(0.10f, 0.12f, 0.20f);
            }
        }
    }

    void CreatePlayer()
    {
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1.2f, -7);
        player.GetComponent<Renderer>().material.color = new Color(0.1f, 0.85f, 1f);
        var controller = player.AddComponent<CharacterController>();
        player.AddComponent<NeonPlayerController>();
        var camObj = new GameObject("Player Camera");
        var cam = camObj.AddComponent<Camera>();
        camObj.tag = "MainCamera";
        camObj.transform.position = player.transform.position + new Vector3(0, 4, -7);
        camObj.transform.LookAt(player.transform.position + Vector3.up);
        var follow = camObj.AddComponent<NeonCameraFollow>();
        follow.target = player.transform;
    }

    void CreateTraffic()
    {
        for (int i = 0; i < 8; i++)
        {
            var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            car.name = "Traffic Car";
            car.transform.position = new Vector3(-65 + i * 18, 0.8f, 9);
            car.transform.localScale = new Vector3(3.2f, 1.4f, 5.5f);
            car.GetComponent<Renderer>().material.color = i % 2 == 0 ? new Color(0.9f, 0.18f, 0.45f) : new Color(0.1f, 0.8f, 0.65f);
            car.AddComponent<NeonTrafficCar>().speed = 4 + (i % 3);
        }
    }

    void CreateMission()
    {
        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "Mission Marker";
        marker.transform.position = new Vector3(0, 0.2f, 32);
        marker.transform.localScale = new Vector3(2, 0.15f, 2);
        marker.GetComponent<Renderer>().material.color = Color.yellow;
        marker.AddComponent<NeonMission>();
    }

    void CreateHud()
    {
        var canvasObj = new GameObject("Neon HUD");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();
        var hud = canvasObj.AddComponent<NeonHud>();
        hud.Build(canvas.transform);
    }
}
