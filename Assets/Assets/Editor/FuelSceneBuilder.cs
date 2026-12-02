
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class FuelSceneBuilder
{
    [MenuItem("Tools/Fuel System/Build Fuel Scene From Engine Scene")]
    public static void Build()
    {
        string[] sceneGuids = AssetDatabase.FindAssets("EngineScene t:Scene");
        if (sceneGuids.Length == 0) { EditorUtility.DisplayDialog("Fuel Builder", "Could not find EngineScene. Make sure Assets/Scenes/EngineScene.unity exists.", "OK"); return; }
        string enginePath = AssetDatabase.GUIDToAssetPath(sceneGuids[0]);
        string[] modelGuids = AssetDatabase.FindAssets("Fuel_System t:Model");
        if (modelGuids.Length == 0) { EditorUtility.DisplayDialog("Fuel Builder", "Fuel_System.fbx was not found. Import the supplied FBX into Assets/FuelSystem/Models first.", "OK"); return; }
        string modelPath = AssetDatabase.GUIDToAssetPath(modelGuids[0]);
        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (modelAsset == null) { EditorUtility.DisplayDialog("Fuel Builder", "Could not load Fuel_System.fbx.", "OK"); return; }

        EditorSceneManager.OpenScene(enginePath, OpenSceneMode.Single);
        string fuelScenePath = "Assets/Scenes/FuelScene.unity";
        if (File.Exists(fuelScenePath) && !EditorUtility.DisplayDialog("Replace FuelScene?", "FuelScene already exists. Replace it with a fresh copy of EngineScene?", "Replace", "Cancel")) return;
        Scene active = SceneManager.GetActiveScene();
        EditorSceneManager.SaveScene(active, fuelScenePath);

        // Remove Engine-specific content, retaining the working AR Session, XR Origin, light and EventSystem.
        string[] removeNames = { "EngineSystem", "EnginePlacementManager", "EnginePlane", "EngineCanvas", "HomeButtonManager", "SceneNavigationManager" };
        foreach (string n in removeNames)
        {
            GameObject found = GameObject.Find(n);
            if (found != null) Object.DestroyImmediate(found);
        }

        // Remove any pre-existing Fuel objects from a prior build.
        GameObject oldFuel = GameObject.Find("FuelSystem");
        if (oldFuel != null) Object.DestroyImmediate(oldFuel);

        Material fuelMaterial = CreateFuelMaterial();
        GameObject fuel = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
        fuel.name = "FuelSystem";
        if (fuelMaterial != null)
        {
            foreach (Renderer renderer in fuel.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = renderer.sharedMaterials;
                if (mats == null || mats.Length == 0) mats = new Material[1];
                for (int i = 0; i < mats.Length; i++) mats[i] = fuelMaterial;
                renderer.sharedMaterials = mats;
            }
        }
        fuel.transform.position = Vector3.zero;
        fuel.transform.rotation = Quaternion.identity;
        fuel.transform.localScale = Vector3.one;

        Camera cam = Camera.main;
        if (cam == null)
        {
            Transform t = FindDeepChild(GameObject.Find("XR Origin")?.transform, "Main Camera");
            if (t != null) cam = t.GetComponent<Camera>();
        }

        GameObject manager = new GameObject("FuelSceneManager");
        FuelSceneController controller = manager.AddComponent<FuelSceneController>();
        controller.fuelModel = fuel;
        controller.arCamera = cam;

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), fuelScenePath);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Fuel Builder", "FuelScene created from your working EngineScene setup. Open Assets/Scenes/FuelScene and press Play to test. Check model size/orientation if needed.", "OK");
    }


    static Material CreateFuelMaterial()
    {
        const string materialFolder = "Assets/FuelSystem/Materials";
        if (!AssetDatabase.IsValidFolder(materialFolder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/FuelSystem")) AssetDatabase.CreateFolder("Assets", "FuelSystem");
            AssetDatabase.CreateFolder("Assets/FuelSystem", "Materials");
        }

        string[] baseIds = AssetDatabase.FindAssets("Fuel_System_basecolor t:Texture");
        string[] metalIds = AssetDatabase.FindAssets("Fuel_System_metallic t:Texture");
        string[] normalIds = AssetDatabase.FindAssets("Fuel_System_normal t:Texture");

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;

        string matPath = materialFolder + "/M_FuelSystem.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        else mat.shader = shader;

        if (baseIds.Length > 0)
        {
            Texture tex = AssetDatabase.LoadAssetAtPath<Texture>(AssetDatabase.GUIDToAssetPath(baseIds[0]));
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        }
        if (metalIds.Length > 0)
        {
            Texture tex = AssetDatabase.LoadAssetAtPath<Texture>(AssetDatabase.GUIDToAssetPath(metalIds[0]));
            if (mat.HasProperty("_MetallicGlossMap")) mat.SetTexture("_MetallicGlossMap", tex);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.65f);
            mat.EnableKeyword("_METALLICGLOSSMAP");
        }
        if (normalIds.Length > 0)
        {
            string normalPath = AssetDatabase.GUIDToAssetPath(normalIds[0]);
            TextureImporter ti = AssetImporter.GetAtPath(normalPath) as TextureImporter;
            if (ti != null && ti.textureType != TextureImporterType.NormalMap)
            {
                ti.textureType = TextureImporterType.NormalMap;
                ti.SaveAndReimport();
            }
            Texture tex = AssetDatabase.LoadAssetAtPath<Texture>(normalPath);
            if (mat.HasProperty("_BumpMap")) mat.SetTexture("_BumpMap", tex);
            mat.EnableKeyword("_NORMALMAP");
        }
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.5f);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        return mat;
    }

    static Transform FindDeepChild(Transform parent, string name)
    {
        if (parent == null) return null;
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            Transform result = FindDeepChild(child, name);
            if (result != null) return result;
        }
        return null;
    }
}
#endif
