using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace HorrorPrototype.Editor
{
    public static class HorrorApartmentBuilder
    {
        [MenuItem("Horror/Build Apartment Blockout")]
        static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("Soviet Apartment");

            Color floorColor = new Color(0.12f, 0.12f, 0.12f);
            Color wallColor = new Color(0.25f, 0.25f, 0.25f);
            Color doorColor = Color.black;

            CreateCube(root.transform, "Hallway Floor", new Vector3(0f, 0f, 1f), new Vector3(1.5f, 0.2f, 6f), floorColor);
            CreateCube(root.transform, "Bathroom Floor", new Vector3(0f, 0f, -3f), new Vector3(1.5f, 0.2f, 2f), floorColor);
            CreateCube(root.transform, "Kitchen Floor", new Vector3(-3.375f, 0f, 2.5f), new Vector3(5.25f, 0.2f, 3f), floorColor);
            CreateCube(root.transform, "Living Room Floor", new Vector3(3.375f, 0f, 2.5f), new Vector3(5.25f, 0.2f, 3f), floorColor);
            CreateCube(root.transform, "Bedroom 1 Floor", new Vector3(-3.375f, 0f, -1.5f), new Vector3(5.25f, 0.2f, 5f), floorColor);
            CreateCube(root.transform, "Bedroom 2 Floor", new Vector3(3.375f, 0f, -1.5f), new Vector3(5.25f, 0.2f, 5f), floorColor);

            CreateCube(root.transform, "Left Outer Wall", new Vector3(-6f, 1.5f, 0f), new Vector3(0.2f, 3f, 8f), wallColor);
            CreateCube(root.transform, "Right Outer Wall", new Vector3(6f, 1.5f, 0f), new Vector3(0.2f, 3f, 8f), wallColor);
            CreateCube(root.transform, "Back Outer Wall", new Vector3(0f, 1.5f, -4f), new Vector3(12.2f, 3f, 0.2f), wallColor);
            CreateCube(root.transform, "Front Outer Wall Left", new Vector3(-3.375f, 1.5f, 4f), new Vector3(5.25f, 3f, 0.2f), wallColor);
            CreateCube(root.transform, "Front Outer Wall Right", new Vector3(3.375f, 1.5f, 4f), new Vector3(5.25f, 3f, 0.2f), wallColor);

            CreateCube(root.transform, "Left Hall Wall Back", new Vector3(-0.75f, 1.5f, -2.5f), new Vector3(0.2f, 3f, 3f), wallColor);
            CreateCube(root.transform, "Left Hall Wall Middle", new Vector3(-0.75f, 1.5f, 1f), new Vector3(0.2f, 3f, 2f), wallColor);
            CreateCube(root.transform, "Left Hall Wall Front", new Vector3(-0.75f, 1.5f, 3.5f), new Vector3(0.2f, 3f, 1f), wallColor);
            CreateCube(root.transform, "Right Hall Wall Back", new Vector3(0.75f, 1.5f, -2.5f), new Vector3(0.2f, 3f, 3f), wallColor);
            CreateCube(root.transform, "Right Hall Wall Middle", new Vector3(0.75f, 1.5f, 1f), new Vector3(0.2f, 3f, 2f), wallColor);
            CreateCube(root.transform, "Right Hall Wall Front", new Vector3(0.75f, 1.5f, 3.5f), new Vector3(0.2f, 3f, 1f), wallColor);

            CreateCube(root.transform, "Kitchen Bedroom Wall", new Vector3(-3.375f, 1.5f, 1f), new Vector3(5.25f, 3f, 0.2f), wallColor);
            CreateCube(root.transform, "Living Bedroom Wall", new Vector3(3.375f, 1.5f, 1f), new Vector3(5.25f, 3f, 0.2f), wallColor);

            CreateCube(root.transform, "Door Front", new Vector3(0f, 1.5f, 4f), new Vector3(1.5f, 3f, 0.25f), doorColor);
            CreateCube(root.transform, "Door Kitchen", new Vector3(-0.75f, 1.5f, 2.5f), new Vector3(0.25f, 3f, 1f), doorColor);
            CreateCube(root.transform, "Door Living Room", new Vector3(0.75f, 1.5f, 2.5f), new Vector3(0.25f, 3f, 1f), doorColor);
            CreateCube(root.transform, "Door Bedroom 1", new Vector3(-0.75f, 1.5f, -0.5f), new Vector3(0.25f, 3f, 1f), doorColor);
            CreateCube(root.transform, "Door Bedroom 2", new Vector3(0.75f, 1.5f, -0.5f), new Vector3(0.25f, 3f, 1f), doorColor);
            CreateCube(root.transform, "Door Bathroom", new Vector3(0f, 1.5f, -2f), new Vector3(1.5f, 3f, 0.25f), doorColor);

            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.1f, 3.5f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 2f;
            character.center = new Vector3(0f, 1f, 0f);
            FirstPersonController firstPerson = player.AddComponent<FirstPersonController>();

            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            cam.transform.SetParent(player.transform, false);
            cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            cam.AddComponent<Camera>();
            cam.AddComponent<AudioListener>();
            firstPerson.CameraTransform = cam.transform;

            GameObject directionalObject = new GameObject("Directional Light");
            Light directional = directionalObject.AddComponent<Light>();
            directional.type = LightType.Directional;
            directional.intensity = 0.2f;
            directionalObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            CreatePointLight(root.transform, "Hallway Light", new Vector3(0f, 2.5f, 2f));
            CreatePointLight(root.transform, "Kitchen Light", new Vector3(-3f, 2.5f, 2.5f));
            CreatePointLight(root.transform, "Living Room Light", new Vector3(3f, 2.5f, 2.5f));
            CreatePointLight(root.transform, "Bedroom Light", new Vector3(0f, 2.5f, -3f));

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/HorrorApartmentBlockout.unity");
            Debug.Log("Horror apartment blockout saved to Assets/Scenes/HorrorApartmentBlockout.unity");
        }

        static void CreatePointLight(Transform parent, string name, Vector3 position)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.intensity = 0.8f;
            light.range = 6f;
            light.color = new Color(1f, 0.85f, 0.65f);
        }

        static GameObject CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = color;

            return go;
        }
    }
}
