using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    public bool haveKey = false; // Tracks whether the player has the key
    public bool haveFinalKey = false;
    public Image key;
    public Image finalkey;
    public Text text;
    public Text finaltext;

    void Awake()
    {
        if (text != null)
        {
            text.gameObject.SetActive(false); // Ensure the text is hidden at the start
            SetTextAlpha(1f); // Reset the alpha in case it was modified elsewhere
        }

        if (finaltext != null)
        {
            finaltext.gameObject.SetActive(false); // Ensure the text is hidden at the start
            SetFinalTextAlpha(1f); // Reset the alpha in case it was modified elsewhere
        }
    }

    void Update()
    {
        if (haveKey)
        {
            SetTextAlpha(1f);
            key.gameObject.SetActive(true);
            text.gameObject.SetActive(true);
        }
        else
        {
            key.gameObject.SetActive(false);
            text.gameObject.SetActive(false);
        }


        if (haveFinalKey)
        {
            SetTextAlpha(1f);
            finalkey.gameObject.SetActive(true);
            finaltext.gameObject.SetActive(true);
        }
        else
        {
            finalkey.gameObject.SetActive(false);
            finaltext.gameObject.SetActive(false);
        }
    }

    private void SetTextAlpha(float alpha)
    {
        if (text != null)
        {
            Color color = text.color;
            color.a = alpha;
            text.color = color;
        }
    }

    private void SetFinalTextAlpha(float alpha)
    {
        if (text != null)
        {
            Color color = text.color;
            color.a = alpha;
            finaltext.color = color;
        }
    }
}
