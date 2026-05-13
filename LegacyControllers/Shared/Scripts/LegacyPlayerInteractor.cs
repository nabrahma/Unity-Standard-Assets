using UnityEngine;
using UnityEngine.UI;

namespace UnityStandardAssets.Legacy
{
    public class LegacyPlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera m_InteractCamera;
        [SerializeField] private GameObject m_PlayerRoot;
        [SerializeField] private float m_MaxDistance = 3f;
        [SerializeField] private KeyCode m_InteractKey = KeyCode.E;
        [SerializeField] private LayerMask m_Layers = Physics.DefaultRaycastLayers;
        [SerializeField] private Text m_PromptText;

        private LegacyInteractable m_CurrentTarget;

        public void Configure(Camera interactCamera, GameObject playerRoot, Text promptText = null)
        {
            m_InteractCamera = interactCamera;
            m_PlayerRoot = playerRoot != null ? playerRoot : gameObject;
            if (promptText != null)
            {
                m_PromptText = promptText;
            }

            SetPrompt(null);
        }

        private void Awake()
        {
            if (m_InteractCamera == null)
            {
                m_InteractCamera = GetComponentInChildren<Camera>();
            }

            if (m_InteractCamera == null)
            {
                m_InteractCamera = Camera.main;
            }

            if (m_PlayerRoot == null)
            {
                m_PlayerRoot = gameObject;
            }

            SetPrompt(null);
        }

        private void Update()
        {
            m_CurrentTarget = FindTarget();
            SetPrompt(m_CurrentTarget);

            if (m_CurrentTarget != null && Input.GetKeyDown(m_InteractKey))
            {
                m_CurrentTarget.Interact(m_PlayerRoot);
            }
        }

        private LegacyInteractable FindTarget()
        {
            if (m_InteractCamera == null)
            {
                return null;
            }

            Ray ray = new Ray(m_InteractCamera.transform.position, m_InteractCamera.transform.forward);
            RaycastHit hit;
            if (!Physics.Raycast(ray, out hit, m_MaxDistance, m_Layers, QueryTriggerInteraction.Ignore))
            {
                return null;
            }

            return hit.collider.GetComponentInParent<LegacyInteractable>();
        }

        private void SetPrompt(LegacyInteractable target)
        {
            if (m_PromptText == null)
            {
                return;
            }

            m_PromptText.enabled = target != null;
            if (target != null)
            {
                m_PromptText.text = string.Format("{0} [{1}]", target.InteractionLabel, m_InteractKey);
            }
        }
    }
}
