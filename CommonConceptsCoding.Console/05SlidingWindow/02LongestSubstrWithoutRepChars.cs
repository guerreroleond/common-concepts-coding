namespace CommonConceptsCoding.Console;

/// <summary>
/// 05SlidingWindow-02LongestSubstringWithoutRepeatingCharacters [Medium]
/// Finds the longest substring without repeating characters.
/// </summary>
public class LongestSubstrWithoutRepChars
{
    /// <summary>
    /// Finds the length of the longest substring without repeating characters by tracking
    /// each character's last-seen index and adjusting the sliding window.
    /// </summary>
    /// <param name="s">The string to search.</param>
    /// <returns>The length of the longest substring without repeating characters.</returns>
    public static int LengthOfLongestSubstring(string s)
    {
        var lastSeen = new Dictionary<char, int>();
        var left = 0;
        var longest = 0;

        for (var right = 0; right < s.Length; right++)
        {
            if (lastSeen.TryGetValue(s[right], out var index) && index >= left)
                left = index + 1;

            lastSeen[s[right]] = right;
            longest = Math.Max(longest, right - left + 1);
        }

        return longest;
    }


    /// <summary>
    /// Demonstrates an incorrect sliding-window approach that can retain stale character
    /// positions and move the window's left boundary backward.
    /// </summary>
    /// <param name="s">The string to search.</param>
    /// <returns>The length of the longest substring without repeating characters.</returns>
    public static int LengthOfLongestSubstringWrong(string s)
    {
        if (s.Length <= 1) return s.Length;

        var left = 0;
        var charDict = new Dictionary<char, int>();
        var longest = 0;

        for (var right = 0; right < s.Length; right++)
        {
            if (charDict.TryAdd(s[right], right))
            {
                longest = (int)MathF.Max(longest, right - left + 1);
            }
            else
            {
                charDict.TryGetValue(s[right], out int duplicatePos);
                charDict.Remove(s[right]);
                charDict.Add(s[right], right);
                left = duplicatePos + 1;
            }
        }

        return longest;
    }
    
}
