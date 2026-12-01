using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Builds Unity materials for the exported POLYGON Sci-Fi Worlds meshes and assigns them.
// Run from the menu: Tools > Sci-Fi Worlds > Build Materials And Assign
public static class SciFiWorldsMaterialSetup
{
    const string UnrealPrefix = "/Game/PolygonSciFiWorlds";

    [MenuItem("Tools/Sci-Fi Worlds/Build Materials And Assign")]
    public static void Run()
    {
        string[] guids = AssetDatabase.FindAssets("_materials_map t:TextAsset");
        if (guids.Length == 0)
        {
            Debug.LogError("Sci-Fi Worlds: _materials_map.txt was not found in the project.");
            return;
        }

        string mapPath = AssetDatabase.GUIDToAssetPath(guids[0]);
        string root = Path.GetDirectoryName(mapPath).Replace("\\", "/");
        string matDir = root + "/UnityMaterials";
        if (!AssetDatabase.IsValidFolder(matDir))
        {
            AssetDatabase.CreateFolder(root, "UnityMaterials");
        }

        Shader shader = null;
        if (GraphicsSettings.currentRenderPipeline != null)
        {
            string pipelineName = GraphicsSettings.currentRenderPipeline.GetType().Name;
            if (pipelineName.Contains("HDRenderPipeline"))
            {
                shader = Shader.Find("HDRP/Lit");
            }
            else
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }
        }
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        int created = 0;
        int textured = 0;
        string[] lines = File.ReadAllLines(mapPath);
        foreach (string raw in lines)
        {
            string line = raw.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            string[] parts = line.Split('|');
            string matName = parts[0];
            string matPath = matDir + "/" + matName + ".mat";

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
                created++;
            }

            Texture2D tex = null;
            if (parts.Length > 1)
            {
                tex = PickTexture(root, parts[1]);
            }
            if (tex != null)
            {
                mat.mainTexture = tex;
                EditorUtility.SetDirty(mat);
                textured++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        string[] models = AssetDatabase.FindAssets("t:Model", new string[] { root });
        int remapped = 0;
        try
        {
            for (int i = 0; i < models.Length; i++)
            {
                string modelPath = AssetDatabase.GUIDToAssetPath(models[i]);
                EditorUtility.DisplayProgressBar("Sci-Fi Worlds", modelPath, (float)i / models.Length);

                ModelImporter importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
                if (importer == null)
                {
                    continue;
                }

                importer.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnMaterialName, ModelImporterMaterialSearch.Everywhere);
                importer.SaveAndReimport();
                remapped++;
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        Debug.Log("Sci-Fi Worlds: created " + created + " materials, textured " + textured + ", remapped " + remapped + " models.");
    }

    static Texture2D PickTexture(string root, string spec)
    {
        string best = null;
        string fallback = null;

        string[] pairs = spec.Split(';');
        foreach (string pair in pairs)
        {
            int eq = pair.IndexOf('=');
            if (eq < 0)
            {
                continue;
            }

            string key = pair.Substring(0, eq).ToLowerInvariant();
            string val = pair.Substring(eq + 1);
            string lowVal = val.ToLowerInvariant();

            if (key == "err")
            {
                continue;
            }

            bool skip = key.Contains("normal") || key.Contains("emis") || key.Contains("emmis")
                || key.Contains("mask") || key.Contains("glow") || key.Contains("holo")
                || lowVal.Contains("normal") || lowVal.Contains("emissive") || lowVal.Contains("/masks/");
            if (skip)
            {
                continue;
            }

            bool looksLikeBase = key.Contains("base") || key.Contains("main") || key.Contains("albedo")
                || key.Contains("diffuse") || key.Contains("color") || key.Contains("texture");
            if (best == null && looksLikeBase)
            {
                best = val;
            }
            if (fallback == null)
            {
                fallback = val;
            }
        }

        string pick = best != null ? best : fallback;
        if (pick == null || !pick.StartsWith(UnrealPrefix))
        {
            return null;
        }

        string rel = pick.Substring(UnrealPrefix.Length);
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(root + rel + ".png");
        if (tex == null)
        {
            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(root + rel + ".tga");
        }
        return tex;
    }
}
