using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// One card on the board. Face-up = portrait + name. Eliminated = flips to the skull back.
public class CharacterCard : MonoBehaviour
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private GameObject backFace;   // card_back.png (skull), inactive by default
    [SerializeField] private GameObject wrongMark;  // eliminated_overlay.png (red X), inactive by default
    [SerializeField] private Button button;
    [SerializeField] private float flipDuration = 0.25f;

    public CharacterData Data { get; private set; }
    public bool IsEliminated { get; private set; }

    public event Action<CharacterCard> OnClicked;

    private Coroutine flipRoutine;

    private void Awake()
    {
        button.onClick.AddListener(() => OnClicked?.Invoke(this));
    }

    public void Setup(CharacterData data)
    {
        Data = data;
        portraitImage.sprite = data.portrait;
        nameText.text = data.characterName;
        wrongMark.SetActive(false);
        SetEliminated(false, animate: false);
    }

    public void SetEliminated(bool value, bool animate = true)
    {
        IsEliminated = value;

        if (flipRoutine != null) StopCoroutine(flipRoutine);

        if (animate && gameObject.activeInHierarchy)
        {
            flipRoutine = StartCoroutine(FlipRoutine(value));
        }
        else
        {
            ApplyFace(value);
            transform.localScale = Vector3.one;
        }
    }

    public void ToggleEliminated() => SetEliminated(!IsEliminated);

    public void ShowWrongMark() => wrongMark.SetActive(true);

    private void ApplyFace(bool eliminated)
    {
        backFace.SetActive(eliminated);
        portraitImage.gameObject.SetActive(!eliminated);
        nameText.gameObject.SetActive(!eliminated);
    }

    // Squash the card horizontally, swap the face, expand again = fake 3D flip
    private IEnumerator FlipRoutine(bool eliminated)
    {
        float half = flipDuration * 0.5f;
        Vector3 scale = Vector3.one;

        for (float t = 0; t < half; t += Time.unscaledDeltaTime)
        {
            scale.x = 1f - t / half;
            transform.localScale = scale;
            yield return null;
        }

        ApplyFace(eliminated);

        for (float t = 0; t < half; t += Time.unscaledDeltaTime)
        {
            scale.x = t / half;
            transform.localScale = scale;
            yield return null;
        }

        transform.localScale = Vector3.one;
        flipRoutine = null;
    }
}