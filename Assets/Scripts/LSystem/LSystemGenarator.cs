using System.Collections.Generic;
using System.Text;

public static class LSystemGenerator
{
    /// <summary>
    /// Generate the final string after running the L-system for a number of iterations.
    /// </summary>
    public static string Generate(string axiom, Dictionary<char, string> rules, int iterations)
    {
        if (iterations < 0) iterations = 0;

        string current = axiom ?? string.Empty;

        for (int i = 0; i < iterations; i++)
        {
            var sb = new StringBuilder(current.Length * 2); // rough guess

            foreach (char c in current)
            {
                if (rules != null && rules.TryGetValue(c, out string replacement))
                {
                    sb.Append(replacement);
                }
                else
                {
                    
                    sb.Append(c);
                }
            }

            current = sb.ToString();
        }

        return current;
    }
}
