#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Creates a simple greybox scene so the first prototype can be tested without hand-building every object.</summary>
public static class DeadZoneBlockoutBuilder
{
    [MenuItem("DEAD ZONE/Create Hospital Blockout")]
    public static void CreateHospitalBlockout()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        scene.name = "Hospital_Chapter01";

        CreateBlock("HospitalFloor", new Vector3(0f, -0.15f, 0f), new Vector3(8f, 0.3f, 24f));
        CreateBlock("LeftWall", new Vector3(-4f, 1.5f, 0f), new Vector3(0.3f, 3f, 24f));
        CreateBlock("RightWall", new Vector3(4f, 1.5f, 0f), new Vector3(0.3f, 3f, 24f));
        CreateBlock("EntranceWall", new Vector3(0f, 1.5f, -12f), new Vector3(8f, 3f, 0.3f));
        CreateBlock("WardWall_A", new Vector3(-1.8f, 1.5f, 3f), new Vector3(4.4f, 3f, 0.3f));
        CreateBlock("WardWall_B", new Vector3(1.8f, 1.5f, 7f), new Vector3(4.4f, 3f, 0.3f));

        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, -9f);
        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 1.8f;
        characterController.radius = 0.32f;
        characterController.center = new Vector3(0f, 0f, 0f);

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 0.62f, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.nearClipPlane = 0.05f;
        cameraObject.AddComponent<AudioListener>();

        MobileFPSController fps = player.AddComponent<MobileFPSController>();
        SetObjectReference(fps, "cameraPivot", cameraObject.transform);
        PlayerInteractor interactor = cameraObject.AddComponent<PlayerInteractor>();

        GameObject clue = CreateBlock("EvacuationRecord", new Vector3(1.2f, 1f, 2f), new Vector3(0.7f, 1f, 0.12f));
        clue.AddComponent<StoryClue>();

        GameObject infected = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        infected.name = "Infected_Test";
        infected.transform.position = new Vector3(0f, 1f, 8f);
        infected.AddComponent<InfectedPrototypeAI>();

        GameObject systems = new GameObject("NarrativeSystems");
        ObjectiveManager objectives = systems.AddComponent<ObjectiveManager>();

        Canvas canvas = CreateCanvas();
        Text objectiveText = CreateText(canvas.transform, "ObjectiveText", "GÖREV: Acil servise ulaş.", new Vector2(24f, -24f), new Vector2(520f, 70f), TextAnchor.UpperLeft, 22);
        Text promptText = CreateText(canvas.transform, "InteractionPrompt", "", new Vector2(0f, 110f), new Vector2(600f, 70f), TextAnchor.MiddleCenter, 24);
        SetObjectReference(objectives, "objectiveText", objectiveText);
        SetObjectReference(interactor, "promptText", promptText);

        RectTransform joystickRoot = CreateImage(canvas.transform, "Joystick", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(180f, 180f), new Vector2(120f, 120f), new Color(0.1f, 0.1f, 0.1f, 0.35f));
        RectTransform joystickHandle = CreateImage(joystickRoot, "Handle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(70f, 70f), Vector2.zero, new Color(0.8f, 0.8f, 0.8f, 0.65f));
        MobileJoystick joystick = joystickRoot.gameObject.AddComponent<MobileJoystick>();
        SetObjectReference(joystick, "handle", joystickHandle);
        SetObjectReference(joystick, "player", fps);

        RectTransform lookRoot = CreateImage(canvas.transform, "LookPad", new Vector2(0.5f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0.001f));
        lookRoot.offsetMin = new Vector2(0f, 0f);
        lookRoot.offsetMax = new Vector2(0f, 0f);
        MobileLookPad lookPad = lookRoot.gameObject.AddComponent<MobileLookPad>();
        SetObjectReference(lookPad, "player", fps);

        Button interactButton = CreateButton(canvas.transform, "InteractButton", "İNCELE", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(150f, 64f), new Vector2(-110f, 100f));
        UnityEventTools.AddPersistentListener(interactButton.onClick, interactor.TryInteract);

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        RenderSettings.ambientLight = new Color(0.22f, 0.24f, 0.27f);
        EditorSceneManager.MarkSceneDirty(scene);
        const string folder = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, folder + "/Hospital_Chapter01.unity");
        Selection.activeGameObject = player;
        Debug.Log("DEAD ZONE: Hospital blockout created. Open the scene and press Play to test in the Editor.");
    }

    private static GameObject CreateBlock(string name, Vector3 position, Vector3 scale)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.position = position;
        block.transform.localScale = scale;
        return block;
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        return canvas;
    }

    private static Text CreateText(Transform parent, string name, string value, Vector2 anchoredPosition,
        Vector2 size, TextAnchor alignment, int fontSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private static RectTransform CreateImage(Transform parent, string name, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 size, Vector2 anchoredPosition, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return rect;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 size, Vector2 anchoredPosition)
    {
        RectTransform rect = CreateImage(parent, name, anchorMin, anchorMax, size, anchoredPosition,
            new Color(0.12f, 0.16f, 0.19f, 0.85f));
        Button button = rect.gameObject.AddComponent<Button>();
        Text text = CreateText(rect, "Label", label, Vector2.zero, size, TextAnchor.MiddleCenter, 20);
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        return button;
    }

    private static void SetObjectReference(Object target, string propertyName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property != null)
        {
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
