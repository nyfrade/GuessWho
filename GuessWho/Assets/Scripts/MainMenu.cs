using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Switches between the menu screen and the game screen inside ONE scene.
// Keep this object at the root of the Hierarchy (not inside either screen).
public class MainMenu : MonoBehaviour
{
    [Header("Screens")]
    [SerializeField] private GameObject menuScreen;
    [SerializeField] private GameObject gameScreen;
    [SerializeField] private GameManager gameManager;

    [Header("Locked until multiplayer exists")]
    [SerializeField] private Button createRoomButton;
    [SerializeField] private Button joinRoomButton;

    private void Start()
    {
        LockButton(createRoomButton);
        LockButton(joinRoomButton);
        ShowMenu();
    }

    public void ShowMenu()
    {
        if (gameManager != null) gameManager.StopGame(); // stops the AI if a round was running
        gameScreen.SetActive(false);
        menuScreen.SetActive(true);
    }

    public void PlayVsAI()
    {
        menuScreen.SetActive(false);
        gameScreen.SetActive(true);   // activate FIRST so the cards can be created properly
        gameManager.StartNewGame();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Application.Quit does nothing in the editor
#else
        Application.Quit();
#endif
    }

    // Greys the button out so it's clear it isn't available yet
    private void LockButton(Button button)
    {
        if (button == null) return;
        button.interactable = false;

        if (button.targetGraphic != null)
            button.targetGraphic.color = new Color(1f, 1f, 1f, 0.45f);

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        if (label != null) label.alpha = 0.5f;
    }
}