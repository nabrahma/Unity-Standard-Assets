using UnityEngine;

namespace UnityStandardAssets.Legacy
{
    [RequireComponent(typeof(Light))]
    public class LegacyFlashlight : MonoBehaviour
    {
        [SerializeField] private KeyCode m_ToggleKey = KeyCode.F;
        [SerializeField] private bool m_StartEnabled = true;
        [SerializeField] private AudioSource m_ToggleAudio;

        private Light m_Light;

        private void Awake()
        {
            m_Light = GetComponent<Light>();
            m_Light.enabled = m_StartEnabled;
        }

        private void Update()
        {
            if (!Input.GetKeyDown(m_ToggleKey))
            {
                return;
            }

            m_Light.enabled = !m_Light.enabled;
            if (m_ToggleAudio != null)
            {
                m_ToggleAudio.Play();
            }
        }
    }
}
