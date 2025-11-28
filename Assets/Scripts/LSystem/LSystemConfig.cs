using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "LSystem/L-System Config")]
public class LSystemConfig : ScriptableObject
{
    [Header("Identification")]
    public string systemName = "Unnamed L-System";

    [Header("Grammar")]
    
    [TextArea]
    public string axiom = "F";

    [System.Serializable]
    public class Rule
    {
        
        public string symbol = "F";   

        
        [TextArea]
        public string replacement = "F";
    }

    
    public Rule[] rules;

    [Header("Drawing parameters")]
    
    public float angle = 25f;

    
    public float stepLength = 1f;

    
    public int defaultIterations = 4;

    /// <summary>
    /// Convert the serialized Rule array into a dictionary for fast lookup.
    /// </summary>
    public Dictionary<char, string> BuildRuleDictionary()
    {
        var dict = new Dictionary<char, string>();

        if (rules == null) return dict;

        foreach (var r in rules)
        {
            if (string.IsNullOrEmpty(r.symbol))
                continue;

            char key = r.symbol[0];   

            if (!dict.ContainsKey(key))
            {
                dict.Add(key, r.replacement);
            }
            else
            {
                Debug.LogWarning($"[LSystemConfig] Duplicate rule for symbol '{key}' in {name}");
            }
        }

        return dict;
    }
}
