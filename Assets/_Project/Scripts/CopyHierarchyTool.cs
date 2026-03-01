using UnityEngine;
using UnityEditor;
using System.Text;
using UnityEngine.SceneManagement;

public class CopyHierarchyTool
{
    [MenuItem("Tools/Copy Hierarchy to Clipboard")]
    public static void CopyHierarchy()
    {
        StringBuilder sb = new StringBuilder();
        GameObject[] selectedObjects = Selection.gameObjects;

        // If specific objects are selected, only copy their hierarchies
        if (selectedObjects.Length > 0)
        {
            foreach (GameObject obj in selectedObjects)
            {
                BuildHierarchyString(obj.transform, 0, sb);
            }
            Debug.Log($"Copied hierarchy of {selectedObjects.Length} selected object(s) to clipboard.");
        }
        // If nothing is selected, copy the entire active scene
        else
        {
            Scene activeScene = SceneManager.GetActiveScene();
            sb.AppendLine($"--- Scene: {activeScene.name} ---");
            
            GameObject[] rootObjects = activeScene.GetRootGameObjects();
            foreach (GameObject obj in rootObjects)
            {
                BuildHierarchyString(obj.transform, 0, sb);
            }
            Debug.Log("No objects selected. Copied the entire scene hierarchy to clipboard.");
        }

        // Send the final text to the OS clipboard
        EditorGUIUtility.systemCopyBuffer = sb.ToString();
    }

    private static void BuildHierarchyString(Transform t, int indentLevel, StringBuilder sb)
    {
        // Add indentation (uses spaces and a dash for a clean tree look)
        string indent = new string(' ', indentLevel * 4);
        sb.AppendLine($"{indent}- {t.name}");

        // Recursively go through all children
        foreach (Transform child in t)
        {
            BuildHierarchyString(child, indentLevel + 1, sb);
        }
    }
}