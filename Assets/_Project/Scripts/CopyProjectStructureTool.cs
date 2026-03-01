using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public class CopyProjectStructureTool
{
    // Adds it to the top toolbar AND the right-click menu in the Project window!
    [MenuItem("Assets/Copy Folder Structure to Clipboard", false, 20)]
    [MenuItem("Tools/Copy Folder Structure to Clipboard")]
    public static void CopyFolderStructure()
    {
        StringBuilder sb = new StringBuilder();
        
        // Default to the main Assets folder
        string targetDirectory = "Assets";
        
        // If the user has a specific folder selected in the Project window, use that instead
        if (Selection.assetGUIDs.Length > 0)
        {
            string selectedPath = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[0]);
            if (Directory.Exists(selectedPath)) // Ensure it's a folder, not a file
            {
                targetDirectory = selectedPath;
            }
        }

        sb.AppendLine($"--- Directory Structure: {targetDirectory} ---");
        BuildDirectoryString(targetDirectory, 0, sb);

        // Send to OS clipboard
        EditorGUIUtility.systemCopyBuffer = sb.ToString();
        Debug.Log($"Copied folder structure of '{targetDirectory}' to clipboard.");
    }

    private static void BuildDirectoryString(string dirPath, int indentLevel, StringBuilder sb)
    {
        string indent = new string(' ', indentLevel * 4);
        
        // 1. Process Directories first
        string[] directories = Directory.GetDirectories(dirPath);
        foreach (string dir in directories)
        {
            DirectoryInfo dirInfo = new DirectoryInfo(dir);
            sb.AppendLine($"{indent}📁 {dirInfo.Name}/");
            
            // Recursively dig into this folder
            BuildDirectoryString(dir, indentLevel + 1, sb);
        }

        // 2. Process Files second
        string[] files = Directory.GetFiles(dirPath);
        foreach (string file in files)
        {
            // Ignore Unity's hidden .meta files and system files like .DS_Store
            if (!file.EndsWith(".meta") && !file.EndsWith(".DS_Store"))
            {
                FileInfo fileInfo = new FileInfo(file);
                sb.AppendLine($"{indent}📄 {fileInfo.Name}");
            }
        }
    }
}