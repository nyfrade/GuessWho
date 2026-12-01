using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The chat window: shows messages and lets the player type.
// It knows nothing about the game rules: it only raises OnPlayerMessage.
// (When multiplayer exists, messages from the other player will use the same AddMessage calls.)
public class ChatManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Transform messageContainer; // the Scroll View's "Content"
    [SerializeField] private TMP_Text messagePrefab;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button sendButton;

    [Header("Look")]
    [SerializeField] private string playerName = "You";
    [SerializeField] private Color playerColor = new Color(0.78f, 0.65f, 1f);
    [SerializeField] private Color aiColor = new Color(0.55f, 0.9f, 0.85f);
    [SerializeField] private Color systemColor = new Color(0.7f, 0.7f, 0.7f);

    public event Action<string> OnPlayerMessage;

    private bool inputEnabled;

    private void Awake()
    {
        sendButton.onClick.AddListener(Send);
        inputField.onSubmit.AddListener(_ => Send()); // Enter key
    }

    public void AddPlayer(string text) => AddLine(playerName, text, playerColor, false);

    public void AddAI(string speaker, string text)
    {
        AddLine(speaker, text, aiColor, false);
        AudioManager.Play(Sfx.Message);
    }

    public void AddSystem(string text)
    {
        TMP_Text line = Instantiate(messagePrefab, messageContainer);
        string hex = ColorUtility.ToHtmlStringRGB(systemColor);
        line.text = $"<i><color=#{hex}>{text}</color></i>";
        StartCoroutine(ScrollToBottom());
    }

    public void Clear()
    {
        foreach (Transform child in messageContainer)
            Destroy(child.gameObject);
    }

    public void SetInputEnabled(bool enabled, string placeholderText = null)
    {
        inputEnabled = enabled;
        inputField.interactable = enabled;
        sendButton.interactable = enabled;

        if (placeholderText != null && inputField.placeholder is TMP_Text placeholder)
            placeholder.text = placeholderText;

        if (enabled) inputField.ActivateInputField();
    }

    private void Send()
    {
        if (!inputEnabled) return;

        string text = inputField.text.Trim();
        if (string.IsNullOrEmpty(text)) return;

        inputField.text = "";
        AddPlayer(text);
        OnPlayerMessage?.Invoke(text);

        if (inputEnabled) inputField.ActivateInputField(); // keep typing without clicking again
    }

    private void AddLine(string speaker, string text, Color color, bool unused)
    {
        TMP_Text line = Instantiate(messagePrefab, messageContainer);
        string hex = ColorUtility.ToHtmlStringRGB(color);
        string safe = text.Replace("<", "\u2039"); // stops players typing rich-text tags
        line.text = $"<b><color=#{hex}>{speaker}:</color></b> {safe}";
        StartCoroutine(ScrollToBottom());
    }

    private IEnumerator ScrollToBottom()
    {
        yield return null; // wait one frame so the layout can resize
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)messageContainer);
        scrollRect.verticalNormalizedPosition = 0f;
    }
}