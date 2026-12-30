using UnityEngine;

namespace LifePet.UnityShell
{
    // Single entry point. The Main scene contains only this component;
    // camera, house, pet and UI are built in code on first Play.
    // Why: a hand-written scene YAML full of objects is fragile
    // without the Editor to validate it, while a bootstrap scene is
    // tiny, reviewable and opens with zero manual setup. The same
    // approach keeps this experiment comparable to the Godot shell,
    // whose house is also code-built.
    public sealed class LifePetBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Application.targetFrameRate = 60;

            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            var cam = cameraGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.2f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.10f, 0.08f, 0.18f);
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cameraGo.AddComponent<AudioListener>();

            var houseGo = new GameObject("House");
            var house = houseGo.AddComponent<HouseBuilder>();
            house.Build();

            var petGo = new GameObject("Lux");
            petGo.transform.position = new Vector3(
                HouseBuilder.HomeX, HouseBuilder.FloorY, 0f);
            var pet = petGo.AddComponent<LuxPet>();
            pet.Build();

            // Contact shadow under the pet.
            GameObject shadow = ShapeFactory.Ellipse(petGo.transform,
                "contact-shadow", 0f, 0.03f, 1.7f, 0.30f,
                new Color(0f, 0f, 0f, 0.30f), 5, soft: true);
            shadow.transform.localPosition = new Vector3(0f, 0.03f, 0f);

            var store = new StateStore();
            var appGo = new GameObject("HouseApp");
            var app = appGo.AddComponent<HouseApp>();
            app.Init(store, pet);
        }
    }
}
