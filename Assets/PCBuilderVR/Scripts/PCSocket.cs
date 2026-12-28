using UnityEngine;
[RequireComponent(typeof(BoxCollider))]
public class PCSocket : MonoBehaviour
{
    public string requiredPartId;
    public float snapDistance=0.28f;
    bool filled;
    void Awake(){GetComponent<Collider>().isTrigger=true;}
    void OnTriggerStay(Collider other){
        if(filled)return; var part=other.GetComponentInParent<PCPart>();
        if(part==null||part.installed||part.partId!=requiredPartId||part.targetSocket!=transform)return;
        var grab=part.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if(grab!=null&&grab.isSelected)return;
        if(Vector3.Distance(part.transform.position,transform.position)<=snapDistance){part.SnapIntoSocket();filled=true;}
    }
    public void ResetSocket(){filled=false;}
}