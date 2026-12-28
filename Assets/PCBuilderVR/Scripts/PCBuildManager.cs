using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PCBuildManager : MonoBehaviour
{
    public static PCBuildManager Instance { get; private set; }
    readonly HashSet<string> installed = new HashSet<string>();
    public int RequiredParts = 4;
    public string Status = "Pick up each component and place it in its matching socket.";
    public int InstalledCount => installed.Count;
    public bool IsComplete => installed.Count == RequiredParts;
    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }
    public void RegisterInstalled(PCPart part) {
        if (part == null || !installed.Add(part.partId)) return;
        Status = IsComplete ? "BUILD COMPLETE! Press Backspace to reset." : part.displayName + " installed. Remaining: " + (RequiredParts-installed.Count);
        Debug.Log("PC Builder: " + Status);
    }
    public void ResetBuild() {
        installed.Clear();
        foreach (var socket in FindObjectsByType<PCSocket>(FindObjectsSortMode.None)) socket.ResetSocket();
        foreach (var part in FindObjectsByType<PCPart>(FindObjectsSortMode.None)) part.ResetPart();
        Status = "Build reset. Install CPU, RAM, GPU and SSD.";
    }
    void Update() { if (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame) ResetBuild(); }
    void OnGUI() {
        GUI.Box(new Rect(18,18,330,170), "PC BUILDER VR");
        GUI.Label(new Rect(32,48,300,24), "Assembly progress: " + installed.Count + "/" + RequiredParts);
        string[] ids={"CPU","RAM","GPU","SSD"};
        for(int i=0;i<ids.Length;i++) GUI.Label(new Rect(32,76+i*20,280,20), (installed.Contains(ids[i])?"[✓] ":"[ ] ")+ids[i]);
        GUI.Label(new Rect(32,160,300,24), "Backspace: reset build");
        if(IsComplete) GUI.Box(new Rect(Screen.width/2-140,24,280,44), "ASSEMBLY COMPLETE!");
    }
}