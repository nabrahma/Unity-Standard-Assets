using UnityEngine;
using UnityStandardAssets.Vehicles.Car;

namespace UnityStandardAssets.Legacy
{
    public class LegacyVehicleEnterExit : LegacyInteractable
    {
        [SerializeField] private KeyCode m_ExitKey = KeyCode.E;
        [SerializeField] private Transform m_DriverSeat;
        [SerializeField] private Transform m_ExitPoint;
        [SerializeField] private Camera m_VehicleCamera;
        [SerializeField] private bool m_DisablePlayerObject = true;
        [SerializeField] private MonoBehaviour[] m_EnableOnlyWhileDriving;
        [SerializeField] private MonoBehaviour[] m_DisableWhileDriving;
        [SerializeField] private GameObject[] m_EnableObjectsWhileDriving;
        [SerializeField] private GameObject[] m_DisableObjectsWhileDriving;

        private GameObject m_Driver;
        private Camera m_PlayerCamera;
        private bool m_IsOccupied;

        public bool IsOccupied
        {
            get { return m_IsOccupied; }
        }

        public void Configure(Camera vehicleCamera, Transform exitPoint, MonoBehaviour[] enableOnlyWhileDriving)
        {
            m_VehicleCamera = vehicleCamera;
            m_ExitPoint = exitPoint;
            m_EnableOnlyWhileDriving = enableOnlyWhileDriving;
            SetVehicleState(false);
        }

        private void Awake()
        {
            if (m_EnableOnlyWhileDriving == null || m_EnableOnlyWhileDriving.Length == 0)
            {
                CarUserControl carInput = GetComponent<CarUserControl>();
                if (carInput != null)
                {
                    m_EnableOnlyWhileDriving = new MonoBehaviour[] { carInput };
                }
            }

            SetVehicleState(false);
        }

        private void Update()
        {
            if (m_IsOccupied && Input.GetKeyDown(m_ExitKey))
            {
                Exit();
            }
        }

        public override void Interact(GameObject interactor)
        {
            if (m_IsOccupied || interactor == null)
            {
                return;
            }

            Enter(interactor);
        }

        public void Enter(GameObject driver)
        {
            m_Driver = driver;
            m_PlayerCamera = m_Driver.GetComponentInChildren<Camera>(true);

            if (m_DriverSeat != null)
            {
                m_Driver.transform.position = m_DriverSeat.position;
                m_Driver.transform.rotation = m_DriverSeat.rotation;
            }

            if (m_PlayerCamera != null)
            {
                m_PlayerCamera.enabled = false;
            }

            if (m_DisablePlayerObject)
            {
                m_Driver.SetActive(false);
            }

            m_IsOccupied = true;
            SetVehicleState(true);
        }

        public void Exit()
        {
            if (m_Driver == null)
            {
                SetVehicleState(false);
                m_IsOccupied = false;
                return;
            }

            Transform exit = m_ExitPoint != null ? m_ExitPoint : transform;
            Vector3 fallbackOffset = m_ExitPoint != null ? Vector3.zero : transform.right * 2f;

            m_Driver.transform.position = exit.position + fallbackOffset;
            m_Driver.transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

            if (m_DisablePlayerObject)
            {
                m_Driver.SetActive(true);
            }

            if (m_PlayerCamera != null)
            {
                m_PlayerCamera.enabled = true;
            }

            SetVehicleState(false);
            m_Driver = null;
            m_PlayerCamera = null;
            m_IsOccupied = false;
        }

        private void OnDisable()
        {
            if (m_IsOccupied)
            {
                Exit();
            }
        }

        private void SetVehicleState(bool driving)
        {
            SetBehaviours(m_EnableOnlyWhileDriving, driving);
            SetBehaviours(m_DisableWhileDriving, !driving);
            SetGameObjects(m_EnableObjectsWhileDriving, driving);
            SetGameObjects(m_DisableObjectsWhileDriving, !driving);

            if (m_VehicleCamera != null)
            {
                m_VehicleCamera.enabled = driving;
                AudioListener listener = m_VehicleCamera.GetComponent<AudioListener>();
                if (listener != null)
                {
                    listener.enabled = driving;
                }
            }
        }

        private static void SetBehaviours(MonoBehaviour[] behaviours, bool enabled)
        {
            if (behaviours == null)
            {
                return;
            }

            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] != null)
                {
                    behaviours[i].enabled = enabled;
                }
            }
        }

        private static void SetGameObjects(GameObject[] objects, bool active)
        {
            if (objects == null)
            {
                return;
            }

            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i] != null)
                {
                    objects[i].SetActive(active);
                }
            }
        }
    }
}
