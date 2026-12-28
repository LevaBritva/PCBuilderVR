using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody), typeof(XRGrabInteractable))]
public class PCPart : MonoBehaviour
{
    public string partId;
    public string displayName;
    public Transform targetSocket;
    [HideInInspector] public bool installed;
    Vector3 startPosition; Quaternion startRotation; Transform startParent;
    Rigidbody body; XRGrabInteractable grab; Collider[] ownColliders;
    void Awake() {
        startPosition=transform.position; startRotation=transform.rotation; startParent=transform.parent;
        body=GetComponent<Rigidbody>(); grab=GetComponent<XRGrabInteractable>(); ownColliders=GetComponents<Collider>();
        body.useGravity=false; body.isKinematic=false; body.interpolation=RigidbodyInterpolation.Interpolate; body.collisionDetectionMode=CollisionDetectionMode.Continuous;
        grab.throwOnDetach=false; grab.movementType=XRGrabInteractable.MovementType.VelocityTracking;
        grab.colliders.Clear(); foreach(var c in ownColliders) if(c!=null && !c.isTrigger) grab.colliders.Add(c);
    }
    public void SnapIntoSocket() {
        if(installed || targetSocket==null) return;
        installed=true; transform.SetParent(targetSocket,false); transform.localPosition=Vector3.zero; transform.localRotation=Quaternion.identity;
        body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; body.isKinematic=true; body.useGravity=false;
        grab.enabled=false; foreach(var c in ownColliders) if(c!=null)c.enabled=false;
        if(PCBuildManager.Instance!=null) PCBuildManager.Instance.RegisterInstalled(this);
    }
    public void ReturnToTray() { if(installed)return; body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; transform.SetParent(startParent,true); transform.SetPositionAndRotation(startPosition,startRotation); }
    public void ResetPart() {
        installed=false; transform.SetParent(startParent,true); transform.SetPositionAndRotation(startPosition,startRotation);
        body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; body.isKinematic=false; body.useGravity=false;
        foreach(var c in ownColliders) if(c!=null)c.enabled=true;
        grab.enabled=true; grab.colliders.Clear(); foreach(var c in ownColliders) if(c!=null&&!c.isTrigger)grab.colliders.Add(c);
    }
}