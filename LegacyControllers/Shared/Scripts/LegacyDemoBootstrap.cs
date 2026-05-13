using UnityEngine;
using UnityStandardAssets.Cameras;
using UnityStandardAssets.Vehicles.Car;

namespace UnityStandardAssets.Legacy
{
    public class LegacyDemoBootstrap : MonoBehaviour
    {
        [SerializeField] private GameObject m_FirstPersonPrefab;
        [SerializeField] private GameObject m_ThirdPersonPrefab;
        [SerializeField] private GameObject m_CarPrefab;
        [SerializeField] private GameObject m_ThirdPersonCameraRigPrefab;
        [SerializeField] private GameObject m_VehicleCameraRigPrefab;
        [SerializeField] private bool m_CreateSimpleEnvironment = true;
        [SerializeField] private KeyCode m_FirstPersonKey = KeyCode.Alpha1;
        [SerializeField] private KeyCode m_ThirdPersonKey = KeyCode.Alpha2;
        [SerializeField] private Vector3 m_FirstPersonSpawn = new Vector3(-6f, 1.1f, -4f);
        [SerializeField] private Vector3 m_ThirdPersonSpawn = new Vector3(0f, 0f, -4f);
        [SerializeField] private Vector3 m_CarSpawn = new Vector3(6f, 0.35f, 0f);

        private GameObject m_FirstPerson;
        private GameObject m_ThirdPerson;
        private GameObject m_Car;
        private GameObject m_ThirdPersonCameraRig;
        private GameObject m_VehicleCameraRig;
        private Camera m_FirstPersonCamera;
        private Camera m_ThirdPersonCamera;
        private Camera m_VehicleCamera;
        private LegacyVehicleEnterExit m_VehicleEnterExit;

        private void Start()
        {
            if (m_CreateSimpleEnvironment)
            {
                CreateSimpleEnvironment();
            }

            SpawnFirstPerson();
            SpawnThirdPerson();
            SpawnCar();
            SetPlayerMode(0);
        }

        private void Update()
        {
            if (m_VehicleEnterExit != null && m_VehicleEnterExit.IsOccupied)
            {
                return;
            }

            if (Input.GetKeyDown(m_FirstPersonKey))
            {
                SetPlayerMode(0);
            }
            else if (Input.GetKeyDown(m_ThirdPersonKey))
            {
                SetPlayerMode(1);
            }
        }

        private void SpawnFirstPerson()
        {
            if (m_FirstPersonPrefab == null)
            {
                return;
            }

            m_FirstPerson = Instantiate(m_FirstPersonPrefab, m_FirstPersonSpawn, Quaternion.identity);
            m_FirstPerson.name = "Legacy FPS Controller";
            SetTag(m_FirstPerson, "Player");

            m_FirstPersonCamera = FindCamera(m_FirstPerson);
            LegacyPlayerInteractor interactor = GetOrAdd<LegacyPlayerInteractor>(m_FirstPerson);
            interactor.Configure(m_FirstPersonCamera, m_FirstPerson);
            AddFlashlight(m_FirstPersonCamera);
        }

        private void SpawnThirdPerson()
        {
            if (m_ThirdPersonPrefab == null)
            {
                return;
            }

            m_ThirdPerson = Instantiate(m_ThirdPersonPrefab, m_ThirdPersonSpawn, Quaternion.identity);
            m_ThirdPerson.name = "Legacy TPS Controller";
            SetTag(m_ThirdPerson, "Player");

            if (m_ThirdPersonCameraRigPrefab != null)
            {
                m_ThirdPersonCameraRig = Instantiate(m_ThirdPersonCameraRigPrefab, m_ThirdPersonSpawn, Quaternion.identity);
                m_ThirdPersonCameraRig.name = "Legacy TPS Camera";
                SetCameraRigTarget(m_ThirdPersonCameraRig, m_ThirdPerson.transform);
                m_ThirdPersonCamera = FindCamera(m_ThirdPersonCameraRig);
            }
            else
            {
                m_ThirdPersonCameraRig = CreateFallbackCameraRig("Legacy TPS Camera", m_ThirdPerson.transform, new Vector3(0f, 3f, -6f));
                m_ThirdPersonCamera = FindCamera(m_ThirdPersonCameraRig);
            }

            LegacyPlayerInteractor interactor = GetOrAdd<LegacyPlayerInteractor>(m_ThirdPerson);
            interactor.Configure(m_ThirdPersonCamera, m_ThirdPerson);
        }

        private void SpawnCar()
        {
            if (m_CarPrefab == null)
            {
                return;
            }

            m_Car = Instantiate(m_CarPrefab, m_CarSpawn, Quaternion.Euler(0f, -90f, 0f));
            m_Car.name = "Legacy Drivable Car";

            if (m_VehicleCameraRigPrefab != null)
            {
                m_VehicleCameraRig = Instantiate(m_VehicleCameraRigPrefab, m_CarSpawn, Quaternion.identity);
                m_VehicleCameraRig.name = "Legacy Vehicle Camera";
                SetCameraRigTarget(m_VehicleCameraRig, m_Car.transform);
                m_VehicleCamera = FindCamera(m_VehicleCameraRig);
            }
            else
            {
                m_VehicleCameraRig = CreateFallbackCameraRig("Legacy Vehicle Camera", m_Car.transform, new Vector3(0f, 3f, -7f));
                m_VehicleCamera = FindCamera(m_VehicleCameraRig);
            }

            Transform exitPoint = CreateExitPoint(m_Car.transform);
            CarUserControl carInput = m_Car.GetComponent<CarUserControl>();
            m_VehicleEnterExit = GetOrAdd<LegacyVehicleEnterExit>(m_Car);
            m_VehicleEnterExit.Configure(m_VehicleCamera, exitPoint, new MonoBehaviour[] { carInput });
        }

        private void SetPlayerMode(int mode)
        {
            bool useFirstPerson = mode == 0 || m_ThirdPerson == null;
            bool useThirdPerson = !useFirstPerson;

            SetActive(m_FirstPerson, useFirstPerson);
            SetActive(m_ThirdPerson, useThirdPerson);
            SetActive(m_ThirdPersonCameraRig, useThirdPerson);
            SetActive(m_VehicleCameraRig, true);

            SetCameraEnabled(m_FirstPersonCamera, useFirstPerson);
            SetCameraEnabled(m_ThirdPersonCamera, useThirdPerson);
            SetCameraEnabled(m_VehicleCamera, false);
        }

        private static void SetCameraRigTarget(GameObject rig, Transform target)
        {
            AbstractTargetFollower follower = rig.GetComponentInChildren<AbstractTargetFollower>(true);
            if (follower != null)
            {
                follower.SetAutoTargetPlayer(false);
                follower.SetTarget(target);
            }
        }

        private static GameObject CreateFallbackCameraRig(string name, Transform target, Vector3 offset)
        {
            GameObject cameraObject = new GameObject(name);
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();

            LegacySimpleFollowCamera follow = cameraObject.AddComponent<LegacySimpleFollowCamera>();
            follow.Configure(target, offset);
            cameraObject.transform.position = target.TransformPoint(offset);
            cameraObject.transform.LookAt(target.position + Vector3.up);
            return cameraObject;
        }

        private static Transform CreateExitPoint(Transform car)
        {
            GameObject exitPoint = new GameObject("Exit Point");
            exitPoint.transform.SetParent(car);
            exitPoint.transform.localPosition = new Vector3(-2.25f, 0.2f, 0f);
            exitPoint.transform.localRotation = Quaternion.identity;
            return exitPoint.transform;
        }

        private static void AddFlashlight(Camera camera)
        {
            if (camera == null || camera.GetComponentInChildren<LegacyFlashlight>(true) != null)
            {
                return;
            }

            GameObject lightObject = new GameObject("Legacy Flashlight");
            lightObject.transform.SetParent(camera.transform);
            lightObject.transform.localPosition = Vector3.zero;
            lightObject.transform.localRotation = Quaternion.identity;

            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.range = 18f;
            light.spotAngle = 55f;
            light.intensity = 2.5f;
            lightObject.AddComponent<LegacyFlashlight>();
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static Camera FindCamera(GameObject root)
        {
            return root != null ? root.GetComponentInChildren<Camera>(true) : null;
        }

        private static void SetCameraEnabled(Camera camera, bool enabled)
        {
            if (camera == null)
            {
                return;
            }

            camera.enabled = enabled;
            AudioListener listener = camera.GetComponent<AudioListener>();
            if (listener != null)
            {
                listener.enabled = enabled;
            }
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
            {
                target.SetActive(active);
            }
        }

        private static void SetTag(GameObject target, string tag)
        {
            try
            {
                target.tag = tag;
            }
            catch (UnityException)
            {
                Debug.LogWarning("The Player tag is missing. Add it to Tags and Layers for camera auto-targeting.", target);
            }
        }

        private static void CreateSimpleEnvironment()
        {
            if (GameObject.Find("Legacy Demo Ground") != null)
            {
                return;
            }

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Legacy Demo Ground";
            ground.transform.localScale = new Vector3(5f, 1f, 5f);
            SetColor(ground, new Color(0.38f, 0.4f, 0.36f));

            CreateBlock("Demo Wall A", new Vector3(0f, 1.5f, 12f), new Vector3(22f, 3f, 0.5f));
            CreateBlock("Demo Wall B", new Vector3(-12f, 1.5f, 0f), new Vector3(0.5f, 3f, 22f));
            CreateBlock("Demo Ramp Marker", new Vector3(3f, 0.2f, 5f), new Vector3(4f, 0.4f, 4f));

            GameObject lightObject = new GameObject("Legacy Demo Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.8f;
            lightObject.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
        }

        private static void CreateBlock(string name, Vector3 position, Vector3 scale)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            SetColor(block, new Color(0.46f, 0.45f, 0.42f));
        }

        private static void SetColor(GameObject target, Color color)
        {
            Renderer renderer = target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
            }
        }
    }
}
