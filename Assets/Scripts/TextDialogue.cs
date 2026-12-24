using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
public class ChapterDialogue : MonoBehaviour
{
    [System.Serializable]
    public class Dialogue
    {
        public string characterName;
        [TextArea(3, 6)]
        public string dialogueText;
        public float typingSpeed = 0.04f;
        public float waitAfterDialogue = 3f;
    }
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TMP_Text characterNameText;
    public TMP_Text dialogueText;
    public CanvasGroup dialogueCanvasGroup;
    public Image blackScreen;
    [Header("Dialogue Settings")]
    public bool startAutomatically = true;
    public bool useTypingEffect = true;
    public bool useFadeEffect = true;
    public float fadeSpeed = 2f;
    [Header("Scene Transition")]
    public string mainGameSceneName = "MainGame";
    public float delayBeforeLoading = 1f;
    private Dialogue[] dialogues;
    private void Awake()
    {
        LoadDialogues();
    }
    private void Start()
    {
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            Color color = blackScreen.color;
            color.a = 1f;
            blackScreen.color = color;
        }
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
        if (startAutomatically)
            StartCoroutine(PlayDialogues());
    }
    private void LoadDialogues()
    {
        dialogues = new Dialogue[]
        {
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "Well... here I am. Finally made it."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "A whole week away from home, looking after some rich guy's luxury property. Honestly, doesn't sound like the worst job in the world."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "The owner said he'd pay me a ridiculous amount just for keeping an eye on the place. I mean, who says no to money like that?"
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "I'm still in school, so getting paid this much for a week's work is kind of insane."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "And this place... wow. I knew it was supposed to be luxurious, but I wasn't expecting THIS."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "Look at the size of this house. The furniture, the garden, the huge windows... everything looks like it costs more than my entire life."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "Apparently, the owner won't be around for the entire week. So it's just me here."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "All I have to do is take care of the house, make sure everything stays clean, and follow the instructions he left."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "Seven days. Easy money. A massive house all to myself."
            },
            new Dialogue
            {
                characterName = "THE NARRATOR",
                dialogueText = "What could possibly go wrong?"
            }
        };
    }
    private IEnumerator PlayDialogues()
    {
        if (dialoguePanel == null ||
            characterNameText == null ||
            dialogueText == null)
        {
            Debug.LogError("ChapterDialogue: Missing UI references!");
            yield break;
        }
        dialoguePanel.SetActive(true);
        if (dialogueCanvasGroup != null)
            dialogueCanvasGroup.alpha = 0f;
        if (useFadeEffect && dialogueCanvasGroup != null)
            yield return StartCoroutine(FadePanel(1f));
        foreach (Dialogue dialogue in dialogues)
        {
            characterNameText.text = dialogue.characterName;
            if (useTypingEffect)
            {
                yield return StartCoroutine(TypeText(dialogue));
            }
            else
            {
                dialogueText.text = dialogue.dialogueText;
            }
            yield return new WaitForSeconds(dialogue.waitAfterDialogue);
        }
        if (useFadeEffect && dialogueCanvasGroup != null)
            yield return StartCoroutine(FadePanel(0f));
        dialoguePanel.SetActive(false);
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            Color color = blackScreen.color;
            color.a = 1f;
            blackScreen.color = color;
        }
        yield return new WaitForSeconds(delayBeforeLoading);
        if (!string.IsNullOrEmpty(mainGameSceneName))
        {
            SceneManager.LoadScene(mainGameSceneName);
        }
        else
        {
            Debug.LogError("Main game scene name is empty!");
        }
    }
    private IEnumerator TypeText(Dialogue dialogue)
    {
        dialogueText.text = "";
        foreach (char letter in dialogue.dialogueText)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(dialogue.typingSpeed);
        }
    }
    private IEnumerator FadePanel(float targetAlpha)
    {
        if (dialogueCanvasGroup == null)
            yield break;
        while (!Mathf.Approximately(
            dialogueCanvasGroup.alpha, targetAlpha))
        {
            dialogueCanvasGroup.alpha = Mathf.MoveTowards(
                dialogueCanvasGroup.alpha,
                targetAlpha,
                fadeSpeed * Time.deltaTime
            );
            yield return null;
        }
        dialogueCanvasGroup.alpha = targetAlpha;
    }
}