using UnityEngine;
using UnityEngine.UI;

/// <summary>Attach to the player camera. A mobile UI button can call TryInteract().</summary>
public sealed class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactDistance = 2.4f;
    [SerializeField] private Text promptText;
    [SerializeField] private LayerMask interactMask = ~0;

    private IInteractable currentTarget;

    private void Update()
    {
        currentTarget = null;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
                interactDistance, interactMask, QueryTriggerInteraction.Ignore))
        {
            currentTarget = hit.collider.GetComponentInParent<IInteractable>();
        }

        if (promptText != null)
            promptText.text = currentTarget != null ? currentTarget.GetPrompt() : string.Empty;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetKeyDown(KeyCode.E))
            TryInteract();
#endif
    }

    /// <summary>Wire this method to the on-screen Interact button.</summary>
    public void TryInteract()
    {
        currentTarget?.Interact();
    }
}
