using UnityEngine;
using UnityEngine.UI;

/// <summary>Small objective manager for the first playable chapter.</summary>
public sealed class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [SerializeField] private Text objectiveText;
    [SerializeField] private string initialObjective = "Acil servise ulaş.";

    public string CurrentObjective { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        SetObjective(initialObjective);
    }

    public void SetObjective(string objective)
    {
        CurrentObjective = objective;
        if (objectiveText != null)
            objectiveText.text = objective;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
