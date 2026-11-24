using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class RobotTalk : MonoBehaviour
{
    public TMP_Text robotText;
    public string[] lines;

    private int currentLine = 0;
    private bool isTalking = false;

    private void Start()
    {
        // hide the text until the robot turns on
        robotText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isTalking == false)
            return;

        // make the text face the player
        if (Camera.main != null)
        {
            robotText.transform.rotation = Camera.main.transform.rotation;
        }

        // right click goes to the next line
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            NextLine();
        }

        // left click goes back a line
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            LastLine();
        }
    }

    public void StartTalking()
    {
        // nothing to say
        if (lines.Length == 0)
        {
            Debug.Log("RobotTalk has no lines");
            return;
        }

        currentLine = 0;
        isTalking = true;
        robotText.gameObject.SetActive(true);
        robotText.text = lines[currentLine];
    }

    public void StopTalking()
    {
        isTalking = false;
        robotText.gameObject.SetActive(false);
    }

    private void NextLine()
    {
        // already on the last line, stay there
        if (currentLine == lines.Length - 1)
            return;

        currentLine = currentLine + 1;
        robotText.text = lines[currentLine];
    }

    private void LastLine()
    {
        // already on the first line, stay there
        if (currentLine == 0)
            return;

        currentLine = currentLine - 1;
        robotText.text = lines[currentLine];
    }
}