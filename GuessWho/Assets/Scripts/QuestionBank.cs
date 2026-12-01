using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class Question
{
    public Trait trait;
    public string playerText;  // example shown as a hint to the player
    public string aiText;      // what the AI says when IT asks you
    public string[] keywords;  // whole words that make the chat recognise this question
}

// All questions + the (simple) text understanding for the chat.
// To teach the AI new words (or another language) just add them to the keywords.
// Note: words that are character names (ghost, witch, zombie...) are left out of the keywords on
// purpose, because the chat treats them as a guess and tells the player to use "Make a guess".
public static class QuestionBank
{
    public static readonly List<Question> All = new List<Question>
    {
        new Question { trait = Trait.WearsHat, playerText = "Does it wear a hat or hood?", aiText = "Does your character wear a hat, hood or veil?",
            keywords = new[] { "hat", "hats", "cap", "headwear", "hood", "hooded", "veil" } },

        new Question { trait = Trait.Skeleton, playerText = "Is it a skeleton?", aiText = "Is your character a skeleton?",
            keywords = new[] { "skeleton", "skeletal", "bones", "bone", "bony", "skull" } },

        new Question { trait = Trait.Undead, playerText = "Is it undead?", aiText = "Is your character undead?",
            keywords = new[] { "undead", "dead" } },

        new Question { trait = Trait.HoldsWeapon, playerText = "Does it carry a weapon?", aiText = "Does your character carry a weapon?",
            keywords = new[] { "weapon", "weapons", "armed", "sword", "axe", "scythe", "rifle", "gun", "blade" } },

        new Question { trait = Trait.Female, playerText = "Is it a woman?", aiText = "Is your character a woman?",
            keywords = new[] { "woman", "female", "girl", "lady", "she", "her" } },

        new Question { trait = Trait.Male, playerText = "Is it a man?", aiText = "Is your character a man?",
            keywords = new[] { "man", "male", "boy", "guy", "gentleman" } },

        new Question { trait = Trait.HasFangs, playerText = "Does it have fangs?", aiText = "Does your character have fangs?",
            keywords = new[] { "fangs", "fang", "teeth", "tooth" } },

        new Question { trait = Trait.Spectral, playerText = "Is it a ghostly spirit?", aiText = "Is your character a ghostly, see-through spirit?",
            keywords = new[] { "spectral", "ghostly", "floating", "floats", "ethereal", "translucent" } },

        new Question { trait = Trait.Bandages, playerText = "Is it wrapped in bandages?", aiText = "Is your character wrapped in bandages?",
            keywords = new[] { "bandages", "bandage", "bandaged", "wrapped", "wraps" } },

        new Question { trait = Trait.GreenSkin, playerText = "Does it have green skin?", aiText = "Does your character have green skin?",
            keywords = new[] { "green", "greenish" } },

        new Question { trait = Trait.GlowingEyes, playerText = "Does it have glowing eyes?", aiText = "Does your character have glowing eyes?",
            keywords = new[] { "glowing", "glow", "glows", "shining" } },

        new Question { trait = Trait.Stitches, playerText = "Does it have stitches?", aiText = "Does your character have stitches or scars?",
            keywords = new[] { "stitches", "stitched", "stitch", "sewn", "scar", "scars", "scarred" } },

        new Question { trait = Trait.Blood, playerText = "Is there blood on it?", aiText = "Is there blood on your character?",
            keywords = new[] { "blood", "bloody", "bloodied", "bloodstained", "stains" } },

        new Question { trait = Trait.AnimalFeatures, playerText = "Does it have horns, fins or animal ears?", aiText = "Does your character have horns, fins or animal ears?",
            keywords = new[] { "horns", "horn", "horned", "fins", "fin", "ears", "animal" } },

        new Question { trait = Trait.FaceCovered, playerText = "Is its face covered or hidden?", aiText = "Is your character's face covered or hidden?",
            keywords = new[] { "mask", "masked", "faceless", "covered", "hidden", "hide", "hides", "hiding" } },

        new Question { trait = Trait.WearsRed, playerText = "Does it wear red?", aiText = "Does your character wear red?",
            keywords = new[] { "red", "crimson" } },

        new Question { trait = Trait.CurlyHair, playerText = "Does it have curly hair?", aiText = "Does your character have curly hair?",
            keywords = new[] { "curly", "curls", "curl" } },

        new Question { trait = Trait.LongHair, playerText = "Does it have long hair?", aiText = "Does your character have long hair?",
            keywords = new[] { "long", "longhair", "pigtails" } },
    };

    // Returns every question whose keywords appear (as whole words) in the text.
    public static List<Question> FindQuestions(string input)
    {
        var result = new List<Question>();
        if (string.IsNullOrWhiteSpace(input)) return result;

        HashSet<string> words = GetWords(input);
        foreach (Question q in All)
        {
            foreach (string keyword in q.keywords)
            {
                if (words.Contains(keyword)) { result.Add(q); break; }
            }
        }
        return result;
    }

    // True if the text contains a character's name (used to tell the player to use "Make a guess")
    public static bool MentionsCharacter(string input, IReadOnlyList<CharacterData> characters)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;

        string text = input.ToLowerInvariant();
        HashSet<string> words = GetWords(input);

        foreach (CharacterData c in characters)
        {
            string name = c.characterName.ToLowerInvariant();
            if (text.Contains(name)) return true;
            foreach (string part in name.Split(' '))
                if (part.Length >= 5 && words.Contains(part)) return true;
        }
        return false;
    }

    // A few random example questions, formatted for the chat
    public static string GetExamples(int count)
    {
        var pool = new List<Question>(All);
        var picks = new List<string>();
        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int index = Random.Range(0, pool.Count);
            picks.Add("\"" + pool[index].playerText + "\"");
            pool.RemoveAt(index);
        }
        return string.Join(", ", picks);
    }

    private static HashSet<string> GetWords(string input)
    {
        var words = new HashSet<string>();
        foreach (Match m in Regex.Matches(input.ToLowerInvariant(), @"\p{L}+"))
            words.Add(m.Value);
        return words;
    }
}