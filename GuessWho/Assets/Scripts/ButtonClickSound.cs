using UnityEngine;
using UnityEngine.UI;

// Add to a UI Button to make it play the click sound.
// Even if it ends up on a child (like the button's text), it finds the Button above it
// and never creates a second Button by itself.
public class ButtonClickSound : MonoBehaviour
{
    private void Awake()
    {
        Button button = GetComponentInParent<Button>();
        if (button == null)
        {
            Debug.LogWarning($"ButtonClickSound on '{name}' needs a Button on this object or a parent.");
            return;
        }
        button.onClick.AddListener(() => AudioManager.Play(Sfx.Click));
    }
}