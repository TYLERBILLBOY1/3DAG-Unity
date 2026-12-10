using UnityEngine;
using UnityEngine.UI;

public class TextHints : MonoBehaviour
{
    public static string message;
    public static bool textOn = false;
    private Text textHint;
    private float timer;
    [SerializeField] private float textOnTime = 5f;

    private void Start()
    {
        textHint = GetComponent<Text>();
        textHint.text = "";
        textHint.enabled = false;
        textHint.color = Color.white;
        textHint.fontSize = 32;
        textHint.alignment = TextAnchor.MiddleCenter;
        textHint.verticalOverflow = VerticalWrapMode.Overflow;
        textHint.raycastTarget = false;
        textHint.rectTransform.sizeDelta = new Vector2(900f, 120f);
        textOn = false;
        timer = 0f;
    }

    private void Update()
    {
        if (textOn)
        {
            textHint.enabled = true;
            textHint.text = message;
            timer += Time.deltaTime;
        }

        if (timer >= textOnTime)
        {
            textOn = false;
            textHint.enabled = false;
            timer = 0f;
        }
    }
}
