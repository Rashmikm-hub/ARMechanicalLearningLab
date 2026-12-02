#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.IO;

public class CreateBrakingScene
{
    const string ModelPath = "Assets/BrakingSystemKit/Models/Breaking System/BrakingSystem_Segmented.fbx";
    const string ScenePath = "Assets/Scenes/BrakingScene.unity";

    [MenuItem("AR Mechanical Lab/Create Braking Scene")]
    public static void Create()
    {
        if(!File.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        GameObject modelPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if(!modelPrefab){EditorUtility.DisplayDialog("Braking Scene","Model not found. Make sure the kit was extracted into your project's Assets folder.", "OK");return;}
        if(File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Replace BrakingScene?","An existing BrakingScene will be replaced. Continue?", "Replace","Cancel"))return;

        Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        TryCopyARRig(scene);
        Camera cam=Object.FindObjectOfType<Camera>();
        if(!cam){
            GameObject cameraObject=new GameObject("Main Camera");
            cam=cameraObject.AddComponent<Camera>();cameraObject.tag="MainCamera";
            cameraObject.transform.position=new Vector3(0,0,-5);
            cameraObject.transform.rotation=Quaternion.identity;
            cam.clearFlags=CameraClearFlags.Skybox;
            cameraObject.AddComponent<AudioListener>();
        }
        GameObject light=new GameObject("Directional Light");var dl=light.AddComponent<Light>();dl.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(50,-30,0);

        GameObject model=(GameObject)PrefabUtility.InstantiatePrefab(modelPrefab);
        model.name="BrakingSystem";
        model.transform.position=cam.transform.position+cam.transform.forward*1.6f+cam.transform.up*.0f;
        model.transform.rotation=Quaternion.Euler(-90f,0f,0f);
        model.transform.localScale=Vector3.one;
        Bounds initialBounds=GetBounds(model);
        float largest=Mathf.Max(initialBounds.size.x,Mathf.Max(initialBounds.size.y,initialBounds.size.z));
        if(largest>0.001f) model.transform.localScale=Vector3.one*(1.15f/largest);

        GameObject points=new GameObject("BrakeFlowPoints");points.transform.SetParent(model.transform,false);
        string[] names={"MasterCylinder","BrakeLines","BrakeCaliper","BrakePads","BrakeRotor"};
        Transform[] route=new Transform[names.Length];
        for(int i=0;i<names.Length;i++){
            GameObject p=new GameObject("Point"+i+"_"+names[i]);p.transform.SetParent(points.transform,false);
            Transform part=FindDeep(model.transform,names[i]);
            if(part){
                Renderer r=part.GetComponentInChildren<Renderer>();
                p.transform.position=r?r.bounds.center:part.position;
            }else{
                Bounds b=GetBounds(model);
                p.transform.position=b.center+new Vector3(0,b.extents.y*(.6f-i*.3f),0);
                Debug.LogWarning("Could not find model part named "+names[i]+". Adjust "+p.name+" manually.");
            }
            route[i]=p.transform;
        }

        GameObject flow=new GameObject("BrakeFluidFlowManager");
        var animation=flow.AddComponent<BrakeFluidFlowAnimation>();animation.flowPoints=route;
        GameObject controller=new GameObject("BrakingSceneManager");
        var c=controller.AddComponent<BrakeLearningController>();c.brakingModel=model.transform;c.fluidAnimation=animation;

        if(!Object.FindObjectOfType<EventSystem>()){GameObject es=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));}
        EditorSceneManager.SaveScene(scene,ScenePath);
        AddSceneToBuildSettings(ScenePath);
        Selection.activeGameObject=model;
        EditorUtility.DisplayDialog("Braking Scene Created","BrakingScene was created with the model, learning panel, hydraulic flow demo, and 5-question quiz. Check the model scale/position in the Scene view. Add BrakingScene to your Build Profile if it is not listed there.", "OK");
    }
    static void TryCopyARRig(Scene target){
        string[] guids=AssetDatabase.FindAssets("EngineScene t:Scene");
        if(guids.Length==0)return;
        string path=AssetDatabase.GUIDToAssetPath(guids[0]);
        Scene source=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
        foreach(GameObject root in source.GetRootGameObjects()){
            if(root.name=="AR Session" || root.name=="XR Origin"){
                GameObject clone=Object.Instantiate(root);
                SceneManager.MoveGameObjectToScene(clone,target);
            }
        }
        EditorSceneManager.CloseScene(source,true);
    }
    static Transform FindDeep(Transform root,string n){
        if(root.name==n)return root;
        foreach(Transform child in root){var found=FindDeep(child,n);if(found)return found;}
        return null;
    }
    static Bounds GetBounds(GameObject root){
        Renderer[] rs=root.GetComponentsInChildren<Renderer>();if(rs.Length==0)return new Bounds(root.transform.position,Vector3.one);
        Bounds b=rs[0].bounds;foreach(Renderer r in rs)b.Encapsulate(r.bounds);return b;
    }
    static void AddSceneToBuildSettings(string path){
        var list=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach(var s in list)if(s.path==path)return;
        list.Add(new EditorBuildSettingsScene(path,true));EditorBuildSettings.scenes=list.ToArray();
    }
}
#endif
