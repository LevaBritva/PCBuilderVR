#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.IO;

[InitializeOnLoad]
public static class PCBuilderProjectSetup
{
 const string ScenePath="Assets/Scenes/PCBuilderVR.unity";
 const string DonePath="Assets/PCBuilderVR/scene.generated";
 static PCBuilderProjectSetup(){ EditorApplication.delayCall+=EnsureScene; }
 [MenuItem("PC Builder/Rebuild complete VR scene")]
 public static void Rebuild(){ BuildScene(); }
 static void EnsureScene(){ if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return; if(!File.Exists(DonePath)) BuildScene(); }
 static Material Mat(string name,Color c, float metallic=0f){var m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard"));m.name=name;m.color=c;m.SetFloat("_Metallic",metallic);return m;}
 static GameObject Cube(string name,Vector3 pos,Vector3 scale,Material mat,Transform parent=null){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent);g.transform.position=pos;g.transform.localScale=scale;if(mat)g.GetComponent<Renderer>().sharedMaterial=mat;return g;}
 static void BuildScene(){
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var root=new GameObject("PC BUILDER VR — WORKSHOP");
  var dark=Mat("Workbench | graphite",new Color(.12f,.15f,.19f)); var board=Mat("Motherboard | PCB",new Color(.035f,.22f,.17f)); var metal=Mat("Aluminium",new Color(.38f,.43f,.5f),.65f); var blue=Mat("CPU | cobalt",new Color(.08f,.28f,.85f),.25f); var green=Mat("RAM | emerald",new Color(.05f,.55f,.3f),.2f); var red=Mat("GPU | red",new Color(.65f,.12f,.08f),.25f); var silver=Mat("SSD | silver",new Color(.58f,.65f,.72f),.5f); var glow=Mat("Socket | amber",new Color(1f,.58f,.08f));
  Cube("Floor",new Vector3(0,-.08f,0),new Vector3(8,.15f,8),Mat("Floor",new Color(.08f,.1f,.13f)),root.transform);
  Cube("Workbench",new Vector3(0,.78f,.15f),new Vector3(2.4f,.14f,1.5f),dark,root.transform);
  Cube("Motherboard",new Vector3(0,.89f,.18f),new Vector3(1.48f,.055f,.98f),board,root.transform);
  // board traces / details
  for(int i=0;i<5;i++) Cube("PCB trace",new Vector3(-.55f+i*.22f,.922f,.18f),new Vector3(.012f,.008f,.72f),glow,root.transform);
  var mgr=new GameObject("PCBuildManager"); mgr.transform.SetParent(root.transform); mgr.AddComponent<PCBuildManager>();
  CreateSocket("CPU Socket","CPU",new Vector3(-.34f,.97f,.18f),new Vector3(.28f,.08f,.28f),glow,root.transform);
  CreateSocket("RAM Slot","RAM",new Vector3(.20f,.97f,.18f),new Vector3(.12f,.08f,.42f),glow,root.transform);
  CreateSocket("GPU Slot","GPU",new Vector3(.20f,.97f,.48f),new Vector3(.72f,.08f,.16f),glow,root.transform);
  CreateSocket("SSD Slot","SSD",new Vector3(-.50f,.97f,-.20f),new Vector3(.38f,.08f,.13f),glow,root.transform);
  // parts tray on right side of the table
  CreatePart("CPU","CPU","Processor",new Vector3(.85f,1.18f,.62f),new Vector3(.23f,.08f,.23f),blue,root.transform);
  CreatePart("RAM","RAM","Memory",new Vector3(.85f,1.18f,.30f),new Vector3(.10f,.06f,.38f),green,root.transform);
  CreatePart("GPU","GPU","Graphics card",new Vector3(.85f,1.18f,-.10f),new Vector3(.66f,.09f,.18f),red,root.transform);
  CreatePart("SSD","SSD","SSD drive",new Vector3(.85f,1.18f,-.48f),new Vector3(.34f,.055f,.14f),silver,root.transform);
  // lights and camera fallback (XR prefab supplies its own HMD camera)
  var light=new GameObject("Workshop lighting"); light.transform.SetParent(root.transform); light.transform.rotation=Quaternion.Euler(50,-30,0); var dl=light.AddComponent<Light>(); dl.type=LightType.Directional; dl.intensity=1.15f;
  // XR Origin + simulator official XRI sample prefabs
  var originPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Samples/XR Interaction Toolkit/3.6.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab");
  if(originPrefab!=null){var origin=(GameObject)PrefabUtility.InstantiatePrefab(originPrefab);origin.name="XR Origin (VR)";origin.transform.position=new Vector3(0,0,-1.85f);}
  else Debug.LogError("Official XR Origin sample prefab missing. Reimport XRI 3.6.1 Starter Assets.");
  var simPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Samples/XR Interaction Toolkit/3.6.1/XR Interaction Simulator/XR Interaction Simulator.prefab");
  if(simPrefab!=null){var sim=(GameObject)PrefabUtility.InstantiatePrefab(simPrefab);sim.name="XR Interaction Simulator";}
  else Debug.LogError("XR Interaction Simulator prefab missing. Reimport XRI 3.6.1 Simulator sample.");
  var imType=typeof(UnityEngine.XR.Interaction.Toolkit.XRInteractionManager); if(Object.FindFirstObjectByType(imType)==null)new GameObject("XR Interaction Manager").AddComponent(imType);
  // Set scene and build settings
  Directory.CreateDirectory("Assets/Scenes"); EditorSceneManager.SaveScene(scene,ScenePath);
  var list=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); list.RemoveAll(s=>s.path==ScenePath); list.Insert(0,new EditorBuildSettingsScene(ScenePath,true)); EditorBuildSettings.scenes=list.ToArray();
  File.WriteAllText(DonePath,"Generated with XRI 3.6.1 sample prefabs. Delete this file and use PC Builder > Rebuild complete VR scene to regenerate.\n");
  AssetDatabase.Refresh(); Debug.Log("PC Builder VR scene generated. Open Assets/Scenes/PCBuilderVR.unity.");
 }
 static void CreateSocket(string name,string id,Vector3 pos,Vector3 size,Material mat,Transform parent){
  var g=Cube(name,pos,size,mat,parent); var c=g.GetComponent<BoxCollider>(); c.isTrigger=true; var rb=g.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;var s=g.AddComponent<PCSocket>();s.requiredPartId=id;s.snapDistance=.32f;
 }
 static void CreatePart(string name,string id,string display,Vector3 pos,Vector3 size,Material mat,Transform parent){
  var g=Cube(name,pos,size,mat,parent); var rb=g.AddComponent<Rigidbody>();rb.mass=.15f;rb.useGravity=false;rb.isKinematic=false;rb.interpolation=RigidbodyInterpolation.Interpolate;rb.collisionDetectionMode=CollisionDetectionMode.Continuous;
  var grab=g.AddComponent<XRGrabInteractable>();grab.throwOnDetach=false;grab.movementType=XRGrabInteractable.MovementType.VelocityTracking;grab.colliders.Clear();grab.colliders.Add(g.GetComponent<Collider>());
  var p=g.AddComponent<PCPart>();p.partId=id;p.displayName=display;p.targetSocket=FindSocket(parent,id);
 }
 static Transform FindSocket(Transform root,string id){foreach(var s in root.GetComponentsInChildren<PCSocket>())if(s.requiredPartId==id)return s.transform;return null;}
}
#endif