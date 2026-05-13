using UnityEngine;

namespace UnityStandardAssets.Legacy
{
    public abstract class LegacyInteractable : MonoBehaviour
    {
        [SerializeField] private string m_InteractionLabel = "Interact";

        public string InteractionLabel
        {
            get { return m_InteractionLabel; }
        }

        public abstract void Interact(GameObject interactor);
    }
}
