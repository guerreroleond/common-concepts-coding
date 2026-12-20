namespace CommonConceptsCoding.Console;

/// <summary>
/// 05SlidingWindow-04PermutationInString [Medium]
/// Checks whether a string contains a contiguous substring that is a permutation of another string.
/// </summary>
public class PermutationInString
{
    /// <summary>
    /// 05SlidingWindow-04PermutationInString [Medium]
    /// Checks whether <paramref name="s2"/> contains a permutation of <paramref name="s1"/>
    /// by comparing character frequencies in each fixed-size window.
    /// </summary>
    /// <param name="s1">The string whose permutation is being searched for.</param>
    /// <param name="s2">The string to search.</param>
    /// <returns><see langword="true"/> if a permutation is present; otherwise, <see langword="false"/>.</returns>
    public static bool CheckInclusion(string s1, string s2)
    {
        if (s1.Length > s2.Length) return false;

        var s1Count = new int[26];
        var windowCount = new int[26];

        for (var i = 0; i < s1.Length; i++)
        {
            s1Count[s1[i] - 'a']++;
            windowCount[s2[i] - 'a']++;
        }

        if (s1Count.SequenceEqual(windowCount)) return true;

        for (var right = s1.Length; right < s2.Length; right++)
        {
            var left = right - s1.Length;

            windowCount[s2[left] - 'a']--;
            windowCount[s2[right] - 'a']++;

            if (s1Count.SequenceEqual(windowCount))
                return true;
        }

        return false;
    }

    /// <summary>
    /// 05SlidingWindow-04PermutationInString [Medium]
    /// Determines whether <paramref name="s2"/> contains a permutation of <paramref name="s1"/>.
    /// </summary>
    /// <param name="s1">The string whose permutation is being searched for.</param>
    /// <param name="s2">The string to search.</param>
    /// <returns><see langword="true"/> if a permutation is present; otherwise, <see langword="false"/>.</returns>
    public static bool CheckInclusionAlt(string s1, string s2)
    {
        var left = 0;
        var right = left + s1.Length - 1;
        
        while (right < s2.Length)
        {
            var sub = s2.Substring(left, s1.Length);
            if(IsPermutation(s1, sub)) return true;
            else
            {
                left++;
                right = left + s1.Length - 1;
            }
        }
        
        return false;
    }

    private static bool IsPermutation(string s1, string s2)
    {
        var counts = new Dictionary<char, int>();
        
        if(s1.Length != s2.Length) return false;
        
        foreach (var s in s1)
        {
            counts[s] = counts.GetValueOrDefault(s) + 1; 
        }
        
        foreach (var s in s2)
        {
            counts[s] = counts.GetValueOrDefault(s) - 1;
            
            if(counts[s] <= 0) counts.Remove(s);
        }
        
        return counts.Count == 0;
    } 
}
