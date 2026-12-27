
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    public string npcName = "Townsperson";

    [TextArea(3, 6)]
    public string[] dialogueLines;

    private int currentLine = 0;

    public void Talk()
    {
        if (dialogueLines == null || dialogueLines.Length == 0)
            return;

        Debug.Log(npcName + ": " + dialogueLines[currentLine]);

        currentLine++;

        if (currentLine >= dialogueLines.Length)
            currentLine = 0;
    }
}
