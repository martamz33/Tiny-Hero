using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Ink.Runtime;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;

    private Story currentStory;

    public bool dialogueIsPlaying{get; private set;}

    private static DialogueManager instance;
    private Coroutine displayLineCourotine;
    private bool isTyping;
    private bool continueNextLine;

    private void Awake()
    {
        if(instance !=null)
        {
            Debug.Log("Found more than one dialogue Manager");
        }

        instance = this;
    }

    public static DialogueManager GetInstance()
    {
        return instance;
    }

    private void Start()
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        isTyping = false;
        continueNextLine = false;
    }

    public void Update()
    {
        if(!dialogueIsPlaying)
        {
            return;
        }
        else
        {
            if(Input.GetKeyDown(KeyCode.Space))
            {
                if(isTyping)
                {
                    if(displayLineCourotine != null)
                    {
                        StopCoroutine(displayLineCourotine);
                    }
                    dialogueText.text = currentStory.currentText;
                    isTyping = false;
                    continueNextLine = true;
                }
                else
                {
                    continueStory();
                }
            }
        }
    }

    public void EnterDialogueMode(TextAsset inkJson)
    {
        currentStory = new Story(inkJson.text);
        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);

        continueStory();
    }

    public void ExitDialogueMode()
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = "";
    }

    public void continueStory()
    {
        if(continueNextLine)
        {
            continueNextLine = false;
            continueStory();
            return;
        }

        if(currentStory.canContinue)
        {
            string nextLine = currentStory.Continue();

            if(displayLineCourotine != null)
            {
                StopCoroutine(displayLineCourotine);
            }
            displayLineCourotine = StartCoroutine(displayLine(nextLine));
        }
        else
        {
            ExitDialogueMode();
        }
    }

    IEnumerator displayLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach(char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.02f);
        }

        isTyping = false;
        continueNextLine = true;
    }
}
