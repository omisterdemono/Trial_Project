using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dialogue.Runtime
{
    public class DialogueRunner : MonoBehaviour
    {
        [Header("Dialogue UI References")]
        [SerializeField] private TMP_Text _dialogueText;
        [SerializeField] private Transform _choiceContainer;
        [SerializeField] private Button _choiceButtonPrefab;
        [SerializeField] private Button _skipButton;
        [SerializeField] private GameObject _dialogueWindow;

        [Header("Dialogue Data")]
        [SerializeField] private DialogueContainer _dialogueContainer;

        [Header("Typing Effect Settings")]
        [SerializeField] private float _typeSpeed = 0.02f;

        private Dictionary<string, DialogueNodeData> _nodeDataDict;
        private List<NodeLinkData> _nodeLinks;
        private DialogueNodeData _currentNode;

        private Coroutine _typingCoroutine;

        public void OpenDialogue()
        {
            _dialogueWindow.SetActive(true);
            InitializeDialogue();
            _skipButton.gameObject.SetActive(false);
            StartDialogue();
        }

        private void CloseDialogue()
        {
            ClearUI();
            _dialogueWindow.SetActive(false);
        }

        private void InitializeDialogue()
        {
            _nodeDataDict = _dialogueContainer.DialogueNodeData
                .ToDictionary(node => node.Guid, node => node);

            _nodeLinks = _dialogueContainer.NodeLinks;
        }

        private void StartDialogue()
        {
            var entryNodeGuid = _nodeLinks
                .First(link => _nodeLinks.All(x => x.TargetNodeGuid != link.BaseNodeGuid))
                .BaseNodeGuid;

            var firstLink = _nodeLinks.First(link => link.BaseNodeGuid == entryNodeGuid);
            var firstNodeGuid = firstLink.TargetNodeGuid;

            _currentNode = _nodeDataDict[firstNodeGuid];
            DisplayCurrentNode();
        }

        private void DisplayCurrentNode()
        {
            ClearUI();

            if (_typingCoroutine != null)
                StopCoroutine(_typingCoroutine);

            _typingCoroutine = StartCoroutine(TypeText(_currentNode.DialogueText));
        }

        private IEnumerator TypeText(string text)
        {
            _dialogueText.text = "";
            _skipButton.gameObject.SetActive(true);
            _skipButton.onClick.RemoveAllListeners();
            _skipButton.onClick.AddListener(SkipTyping);

            foreach (char c in text)
            {
                _dialogueText.text += c;
                yield return new WaitForSeconds(_typeSpeed);
            }

            FinishTyping();
        }

        private void SkipTyping()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _dialogueText.text = _currentNode.DialogueText;
                FinishTyping();
            }
        }

        private void FinishTyping()
        {
            _typingCoroutine = null;
            _skipButton.gameObject.SetActive(false);
            DisplayChoices();
        }

        private void DisplayChoices()
        {
            var choices = _nodeLinks
                .Where(link => link.BaseNodeGuid == _currentNode.Guid)
                .ToList();

            foreach (var choice in choices)
            {
                var choiceButton = Instantiate(_choiceButtonPrefab, _choiceContainer);
                choiceButton.GetComponentInChildren<TMP_Text>().text = choice.PortName;

                string targetNodeGuid = choice.TargetNodeGuid;
                choiceButton.onClick.AddListener(() => OnChoiceSelected(targetNodeGuid));
            }

            if (!choices.Any())
            {
                var endButton = Instantiate(_choiceButtonPrefab, _choiceContainer);
                endButton.GetComponentInChildren<TMP_Text>().text = "End";
                endButton.onClick.AddListener(EndDialogue);
            }
        }

        private void OnChoiceSelected(string targetNodeGuid)
        {
            _currentNode = _nodeDataDict[targetNodeGuid];
            DisplayCurrentNode();
        }

        private void EndDialogue()
        {
            CloseDialogue();
        }

        private void ClearUI()
        {
            foreach (Transform child in _choiceContainer)
            {
                Destroy(child.gameObject);
            }
        }
    }
}