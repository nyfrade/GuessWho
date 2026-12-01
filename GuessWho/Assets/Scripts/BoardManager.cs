using System;
using System.Collections.Generic;
using UnityEngine;

// Creates the grid of cards. It knows NOTHING about game rules, only about the board.
public class BoardManager : MonoBehaviour
{
    [SerializeField] private CharacterCard cardPrefab;
    [SerializeField] private Transform cardContainer; // object with a GridLayoutGroup
    [SerializeField] private List<CharacterData> characters = new List<CharacterData>();

    private readonly List<CharacterCard> cards = new List<CharacterCard>();

    public IReadOnlyList<CharacterData> Characters => characters;
    public event Action<CharacterCard> OnCardClicked;

    public void BuildBoard()
    {
        ClearBoard();
        foreach (var data in characters)
        {
            CharacterCard card = Instantiate(cardPrefab, cardContainer);
            card.Setup(data);
            card.OnClicked += HandleCardClicked;
            cards.Add(card);
        }
    }

    public void ResetBoard()
    {
        foreach (var card in cards) card.SetEliminated(false);
    }

    private void ClearBoard()
    {
        foreach (var card in cards)
            if (card != null) Destroy(card.gameObject);
        cards.Clear();
    }

    private void HandleCardClicked(CharacterCard card) => OnCardClicked?.Invoke(card);

#if UNITY_EDITOR
    // Click the three dots (⋮) in this component's header to run this.
    [ContextMenu("Load All Characters From Assets/Characters")]
    private void LoadCharactersFromFolder()
    {
        characters.Clear();
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:CharacterData", new[] { "Assets/Characters" }))
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            characters.Add(UnityEditor.AssetDatabase.LoadAssetAtPath<CharacterData>(path));
        }
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}