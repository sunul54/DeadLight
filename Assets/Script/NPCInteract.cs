using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    [TextArea]
    public string[] dialogueLines;

    private int currentLine = 0;
    private bool isTalking = false;

    public void Talk()
    {
        if (dialogueLines.Length == 0) return;

        if (!isTalking)
        {
            isTalking = true;
            currentLine = 0;
            Debug.Log(dialogueLines[currentLine]);
        }
        else
        {
            currentLine++;
            if (currentLine >= dialogueLines.Length)
            {
                Debug.Log("대화가 끝났습니다.");
                isTalking = false;
            }
            else
            {
                Debug.Log(dialogueLines[currentLine]);
            }
        }
    }
}
