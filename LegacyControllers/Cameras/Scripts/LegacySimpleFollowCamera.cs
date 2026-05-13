using UnityEngine;

namespace UnityStandardAssets.Legacy
{
    public class LegacySimpleFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform m_Target;
        [SerializeField] private Vector3 m_Offset = new Vector3(0f, 3f, -7f);
        [SerializeField] private float m_PositionSmoothing = 6f;
        [SerializeField] private float m_RotationSmoothing = 8f;

        public void Configure(Transform target, Vector3 offset)
        {
            m_Target = target;
            m_Offset = offset;
        }

        private void LateUpdate()
        {
            if (m_Target == null)
            {
                return;
            }

            Vector3 desiredPosition = m_Target.TransformPoint(m_Offset);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, m_PositionSmoothing * Time.deltaTime);

            Vector3 lookDirection = m_Target.position + Vector3.up - transform.position;
            if (lookDirection.sqrMagnitude > 0.001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, m_RotationSmoothing * Time.deltaTime);
            }
        }
    }
}
