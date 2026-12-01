#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Put this file in Assets/Editor. It builds one CharacterData asset per portrait named The_<Name>.png
// in Assets/Art/Portraits, with the traits below already filled in.
public static class CharacterAssetGenerator
{
    private const string PortraitsFolder = "Assets/Art/Portraits";
    private const string CharactersFolder = "Assets/Characters";

    private class Info
    {
        public string description;
        public Trait[] traits;
    }

    private static Info I(string description, params Trait[] traits) =>
        new Info { description = description, traits = traits };

    // Key = character name (file The_Mad_Doctor.png -> "Mad Doctor")
    private static Dictionary<string, Info> BuildData() => new Dictionary<string, Info>(System.StringComparer.OrdinalIgnoreCase)
    {
        { "Beast",        I("A chained, horned beast with dark fur.", Trait.AnimalFeatures) },
        { "Bride",        I("A stitched, undead bride with a white flower in her hair.", Trait.Female, Trait.Undead, Trait.Stitches, Trait.CurlyHair) },
        { "Clown",        I("A grinning clown in a red striped costume.", Trait.WearsRed, Trait.CurlyHair) },
        { "Cultist",      I("A hooded cultist marked with a glowing eye.", Trait.WearsHat, Trait.FaceCovered, Trait.WearsRed) },
        { "Doll",         I("A button-eyed doll with red bows and stitches.", Trait.Female, Trait.Stitches, Trait.WearsRed, Trait.LongHair) },
        { "Experiment",   I("A stitched-together experiment in bloodied overalls.", Trait.Male, Trait.Undead, Trait.Stitches, Trait.Blood, Trait.CurlyHair) },
        { "Ghost",        I("A sheet-draped ghost with empty black eyes.", Trait.Undead, Trait.Spectral, Trait.FaceCovered) },
        { "Hunter",       I("A hat-wearing hunter with a rifle.", Trait.Male, Trait.WearsHat, Trait.HoldsWeapon) },
        { "Mad Doctor",   I("A smiling doctor in a bloodstained coat and goggles.", Trait.Male, Trait.Blood, Trait.CurlyHair) },
        { "Mummy",        I("A bandaged mummy with glowing eyes.", Trait.Undead, Trait.Bandages, Trait.GlowingEyes, Trait.FaceCovered) },
        { "Nun",          I("A nun in a habit with a cross necklace.", Trait.Female, Trait.WearsHat) },
        { "Phantom",      I("A caped man hiding behind half a white mask.", Trait.Male, Trait.FaceCovered) },
        { "Possessed",    I("A woman with white eyes and a bloodied dress.", Trait.Female, Trait.LongHair, Trait.GlowingEyes, Trait.Blood) },
        { "Reaper",       I("A hooded skeleton carrying a scythe.", Trait.Undead, Trait.Skeleton, Trait.WearsHat, Trait.HoldsWeapon) },
        { "Scarecrow",    I("A straw-hatted scarecrow with a stitched smile.", Trait.WearsHat, Trait.Stitches) },
        { "Shapeshifter", I("A calm young man with wavy blond hair.", Trait.Male) },
        { "Siren",        I("A green-skinned siren with a fin ear and pearls.", Trait.Female, Trait.GreenSkin, Trait.AnimalFeatures) },
        { "Spirit",       I("A pale spirit with long white hair and glowing eyes.", Trait.Female, Trait.Undead, Trait.Spectral, Trait.GlowingEyes, Trait.LongHair) },
        { "Twin",         I("Two girls with matching hair bows.", Trait.Female, Trait.LongHair) },
        { "Vampire",      I("A fanged vampire in a red-collared cape.", Trait.Male, Trait.Undead, Trait.HasFangs, Trait.WearsRed) },
        { "Werewolf",     I("A fanged werewolf in a red plaid shirt.", Trait.Male, Trait.HasFangs, Trait.AnimalFeatures, Trait.WearsRed) },
        { "Witch",        I("A witch in a pointed hat with long auburn hair.", Trait.Female, Trait.WearsHat, Trait.LongHair) },
        { "Wraith",       I("A shadowy hooded wraith with glowing eyes.", Trait.Undead, Trait.Spectral, Trait.WearsHat, Trait.GlowingEyes, Trait.FaceCovered) },
        { "Zombie",       I("A grey-green zombie in a torn vest and tie.", Trait.Male, Trait.Undead, Trait.GreenSkin, Trait.Blood) },
    };

    [MenuItem("SpookyGuessWho/Generate Characters From Portraits")]
    public static void Generate()
    {
        if (!AssetDatabase.IsValidFolder(PortraitsFolder))
        {
            EditorUtility.DisplayDialog("Spooky Guess Who", "Folder not found: " + PortraitsFolder, "OK");
            return;
        }
        if (!AssetDatabase.IsValidFolder(CharactersFolder))
            AssetDatabase.CreateFolder("Assets", "Characters");

        string[] oldGuids = AssetDatabase.FindAssets("t:CharacterData", new[] { CharactersFolder });
        if (oldGuids.Length > 0)
        {
            bool ok = EditorUtility.DisplayDialog("Spooky Guess Who",
                "This deletes the " + oldGuids.Length + " existing character assets in " + CharactersFolder +
                " and creates them again. Continue?", "Continue", "Cancel");
            if (!ok) return;
            foreach (string guid in oldGuids)
                AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(guid));
        }

        Dictionary<string, Info> data = BuildData();
        var found = new SortedDictionary<string, Sprite>();

        foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { PortraitsFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string file = Path.GetFileNameWithoutExtension(path);
            if (!file.StartsWith("The_")) continue; // ignores the old portraits

            string display = file.Substring(4).Replace('_', ' ');
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) found[display] = sprite;
        }

        int created = 0;
        foreach (var pair in found)
        {
            if (!data.TryGetValue(pair.Key, out Info info))
            {
                Debug.LogWarning("[Generator] No trait data for '" + pair.Key + "', skipped.");
                continue;
            }

            CharacterData asset = ScriptableObject.CreateInstance<CharacterData>();
            asset.characterName = pair.Key;
            asset.portrait = pair.Value;
            asset.description = info.description;
            asset.traits = new List<Trait>(info.traits);

            AssetDatabase.CreateAsset(asset, CharactersFolder + "/" + pair.Key + ".asset");
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Generator] Created " + created + " character assets (expected 24).");
    }
}
#endif