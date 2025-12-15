using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCControler : MonoBehaviour, interactable 
{

    [SerializeField] Dialogue dialogue;
   public void Interact()
    {
       DialogueManager.instance.showDialogue(dialogue);
    }
}
