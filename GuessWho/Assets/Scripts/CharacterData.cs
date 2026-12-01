using System.Collections.Generic;
using UnityEngine;

// One asset of this type = one character on the board.
[CreateAssetMenu(fileName = "NewCharacter", menuName = "SpookyGuessWho/Character")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public Sprite portrait;
    [TextArea] public string description;

    [Tooltip("Everything that is TRUE about this character")]
    public List<Trait> traits = new List<Trait>();

    public bool HasTrait(Trait trait) => traits.Contains(trait);
}