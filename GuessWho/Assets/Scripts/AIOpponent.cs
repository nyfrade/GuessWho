using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum AIAction { Ask, Guess }

// The computer opponent. Plain C# class (not a MonoBehaviour), so later a human opponent
// can replace it. It keeps a list of "candidates" (characters that could still be YOUR
// secret) and asks the question that splits them closest to 50/50.
public class AIOpponent
{
    public CharacterData Secret { get; }

    private readonly List<CharacterData> allCharacters;
    private readonly List<CharacterData> candidates;
    private readonly HashSet<Trait> askedTraits = new HashSet<Trait>();

    public AIOpponent(IReadOnlyList<CharacterData> characters)
    {
        allCharacters = new List<CharacterData>(characters);
        candidates = new List<CharacterData>(characters);
        Secret = characters[Random.Range(0, characters.Count)];
    }

    // Decides what to do on its turn: ask a question or make a final guess
    public AIAction Decide(float riskyGuessChance, out Question question, out CharacterData guess)
    {
        question = null;
        guess = null;

        if (candidates.Count == 0) // should never happen, just a safety net
        {
            guess = allCharacters[Random.Range(0, allCharacters.Count)];
            return AIAction.Guess;
        }

        if (candidates.Count == 1)
        {
            guess = candidates[0];
            return AIAction.Guess;
        }

        // With two left it sometimes gambles instead of asking another question
        if (candidates.Count == 2 && Random.value < riskyGuessChance)
        {
            guess = candidates[Random.Range(0, 2)];
            return AIAction.Guess;
        }

        // Pick the question that splits the candidates most evenly
        var best = new List<Question>();
        int bestScore = int.MaxValue;

        foreach (Question q in QuestionBank.All)
        {
            if (askedTraits.Contains(q.trait)) continue;

            int yes = candidates.Count(c => c.HasTrait(q.trait));
            int no = candidates.Count - yes;
            if (yes == 0 || no == 0) continue; // tells us nothing

            int score = Mathf.Abs(yes - no);
            if (score < bestScore) { bestScore = score; best.Clear(); best.Add(q); }
            else if (score == bestScore) best.Add(q);
        }

        if (best.Count == 0) // no useful question left: guess
        {
            guess = candidates[Random.Range(0, candidates.Count)];
            return AIAction.Guess;
        }

        question = best[Random.Range(0, best.Count)];
        askedTraits.Add(question.trait);
        return AIAction.Ask;
    }

    // Called with the TRUE answer after the player replies
    public void ProcessAnswer(Trait trait, bool answer)
    {
        candidates.RemoveAll(c => c.HasTrait(trait) != answer);
    }
}