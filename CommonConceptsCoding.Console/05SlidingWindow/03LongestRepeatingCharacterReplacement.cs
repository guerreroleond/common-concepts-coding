namespace CommonConceptsCoding.Console;

/// <summary>
/// 05SlidingWindow-03LongestRepeatingCharacterReplacement [Medium]
/// Finds the longest substring that can be made of one repeating character using at most k replacements.
/// </summary>
public class LongestRepeatingCharacterReplacement
{
    /// <summary>
    /// 05SlidingWindow-03LongestRepeatingCharacterReplacement [Medium]
    /// Finds the length of the longest substring that can be made of one repeating character
    /// using at most k replacements.
    /// </summary>
    /// <param name="s">The string to search.</param>
    /// <param name="k">The maximum number of character replacements.</param>
    /// <returns>The length of the longest valid substring.</returns>
    public static int CharacterReplacement(string s, int k)
    {
        var left = 0;
        var freq = new Dictionary<char, int>();
        var maxFreq = 0;
        var longest = 0;
        
        for (var right = 0; right < s.Length; right++)
        {
            freq[s[right]] = freq.GetValueOrDefault(s[right]) + 1;
            maxFreq = Math.Max(maxFreq, freq[s[right]]);
            var windowLength = right - left + 1;
            var replacementNeeded = windowLength - maxFreq;
            
            if (replacementNeeded <= k)
            {
                longest = windowLength;
            }
            
            while (windowLength - maxFreq > k)
            {
                freq[s[left]]--;
                left++;
                windowLength = right - left + 1;
            }
        }
        
        return longest;
    }
}
