#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TJNK.Farwander.Editor
{
    public static class SetupMenu
    {
        [MenuItem("TJNK/Setup/Bootstrap Scene")]
        public static void Bootstrap()
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.isDirty && scene.name == "Untitled") { }
            else
            {
                if (!EditorUtility.DisplayDialog("Bootstrap Scene",
                    "This will clear the current scene and create the Farwander test scene.", "Proceed", "Cancel"))
                    return;
            }

            // New scene
            var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Add Bootstrapper
            new GameObject("GameBootstrap", typeof(TJNK.Farwander.GameBootstrap));

            // Set camera background to black (unseen fog)
            Camera.main?.backgroundColor.Equals(Color.black);

            Debug.Log("Farwander bootstrap created. Press Play.");
        }
    }
}
#endif
