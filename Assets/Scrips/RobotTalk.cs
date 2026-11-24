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
        robotText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isTalking == false)
            return;

        if (Camera.main != null)
        {
            robotText.transform.rotation = Camera.main.transform.rotation;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            NextLine();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            LastLine();
        }
    }

    public void StartTalking()
    {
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
        if (currentLine == lines.Length - 1)
            return;

        currentLine = currentLine + 1;
        robotText.text = lines[currentLine];
    }

    private void LastLine()
    {
        if (currentLine == 0)
            return;

        currentLine = currentLine - 1;
        robotText.text = lines[currentLine];
    }
}