using UnityEngine;

/// <summary>Attach to a clue object with a Collider. Interaction advances the chapter objective.</summary>
public sealed class StoryClue : MonoBehaviour, IInteractable
{
    [SerializeField] private string prompt = "E - Kaydı incele";
    [SerializeField, TextArea(2, 6)] private string discoveryText =
        "Tahliye kayıtlarında aynı saat için iki farklı çıkış noktası yazıyor.";
    [SerializeField] private string nextObjective = "Jeneratör odasına git.";
    [SerializeField] private bool oneTime = true;

    private bool discovered;

    public string GetPrompt()
    {
        return discovered && oneTime ? string.Empty : prompt;
    }

    public void Interact()
    {
        if (discovered && oneTime)
            return;

        discovered = true;
        Debug.Log("[DEAD ZONE] " + discoveryText);

        if (ObjectiveManager.Instance != null && !string.IsNullOrWhiteSpace(nextObjective))
            ObjectiveManager.Instance.SetObjective(nextObjective);
    }
}
