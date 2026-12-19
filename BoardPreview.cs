#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class BoardPreview
{
    private const string MenuPath = "VRDemo/Usar Vuforia en Play";
    private const string Preference = "VRDemo.PlayWithVuforia";

    [MenuItem(MenuPath)]
    private static void Toggle()
    {
        EditorPrefs.SetBool(Preference, !EditorPrefs.GetBool(Preference, true));
    }

    [MenuItem(MenuPath, true)]
    private static bool Validate()
    {
        Menu.SetChecked(MenuPath, EditorPrefs.GetBool(Preference, true));
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    // Only change the temporary play-mode scene, before Vuforia's Awake.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Prepare()
    {
        if (EditorPrefs.GetBool(Preference, true)) return;
        var scene = SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/SampleScene.unity") return;

        var roots = scene.GetRootGameObjects();
        var ar = System.Array.Find(roots, obj => obj.name == "ARCamera");
        var target = System.Array.Find(roots, obj => obj.name == "ImageTarget");
        var main = System.Array.Find(roots, obj => obj.name == "Main Camera");
        if (!ar || !target || !main || !main.TryGetComponent(out Camera cam)) return;

        ar.SetActive(false);
        target.SetActive(false);
        var board = new GameObject("Tablero de prueba").transform;
        for (int i = target.transform.childCount - 1; i >= 0; i--)
        {
            var child = target.transform.GetChild(i);
            if (child.GetComponent<Player>() || child.GetComponent<Cookie>() ||
                child.name == "Floor" || child.name.StartsWith("Cube"))
                child.SetParent(board, false);
        }

        cam.transform.position = new Vector3(0.48f, 1.32f, -1.28f);
        cam.transform.LookAt(new Vector3(0, 0, -0.08f));
        cam.nearClipPlane = 0.02f;
        cam.fieldOfView = 48f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.16f, 0.19f, 0.24f);
        cam.enabled = true;
        main.SetActive(true);
    }
}
#endif
