using System.Collections.Generic;
using UnityEngine;

public class GameText
{
    public static Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>
    {
        ["Test1"] = new[] {"Howdy neighbor", "AHHHHHHH!"},
        ["Test2"] = new[] {"What's up bro", "You good?", ". . ."},
    };

    public static string[] Get(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogWarning("GameText.Get called with a null or empty id");
            return new[] { "" };
        }

        if (dictionary.TryGetValue(id, out string[] lines))
            return lines;

        Debug.LogWarning("Missing text id: " + id);
        return new[] { "" };
    }
}
