using Dialogue.Runtime;
using UnityEngine;

namespace NPC
{
    public class NPC : MonoBehaviour, IInteractable
    {
        [SerializeField] private DialogueRunner _dialogueRunner;

        private void Awake()
        {
            _dialogueRunner = GetComponent<DialogueRunner>();
        }

        public void Interact()
        {
            _dialogueRunner.OpenDialogue();
        }
    }
}