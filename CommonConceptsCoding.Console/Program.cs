// See https://aka.ms/new-console-template for more information
using CommonConceptsCoding.Console;

Console.WriteLine("Common Concepts for Coding");

#region 01Arrays&Hashing-01ContainsDuplicate

//int[] numsWithDuplicate = [1, 2, 3, 1];
//int[] numsWithoutDuplicate = [1, 2, 3, 4];

//Console.WriteLine("Contains Duplicates?");
//Console.WriteLine($"[1,2,3,1] -> {ContainsDuplicate.Solve(numsWithDuplicate)}");
//Console.WriteLine($"[1,2,3,4] -> {ContainsDuplicate.Solve(numsWithoutDuplicate)}");

#endregion 01Arrays&Hashing-01ContainsDuplicate

#region 01Arrays&Hashing-02ValidAnagram

// Console.WriteLine("Valid Anagram?");
// Console.WriteLine($"anagram, nagaram -> {ValidAnagram.Solve("anagram", "nagaram")}");
// Console.WriteLine($"rat, car -> {ValidAnagram.ConstrainedSolve("rat", "car")}");

#endregion 01Arrays&Hashing-02ValidAnagram

#region 01Arrays&Hashing-03TwoSum

//Console.WriteLine("Two Sum?");
//Console.WriteLine($"[2,7,11,15], 9 -> [{string.Join(", ", TwoSum.Solve([2, 7, 11, 15], 9))}]");
//Console.WriteLine($"[3,2,4], 6 -> [{string.Join(", ", TwoSum.Solve([3, 2, 4], 6))}]");

#endregion 01Arrays&Hashing-03TwoSum

#region 01Arrays&Hashing-04GroupAnagrams

//Console.WriteLine("Group Anagrams?");
//var result1 = GroupAnagrams.ConstrainedSolve(["eat", "tea", "tan", "ate", "nat", "bat"]);
//Console.WriteLine($"[eat,tea,tan,ate,nat,bat] -> [{string.Join(", ", result1.Select(g => $"[{string.Join(",", g)}]"))}]");
//var result2 = GroupAnagrams.ConstrainedSolve(["a"]);
//Console.WriteLine($"[a] -> [{string.Join(", ", result2.Select(g => $"[{string.Join(",", g)}]"))}]");

#endregion 01Arrays&Hashing-04GroupAnagrams

#region 01Arrays&Hashing-05TopKFrequentElements

//Console.WriteLine("Top K Frequent Elements?");
//Console.WriteLine($"[1,1,1,2,2,2,3], k=2 -> [{string.Join(", ", TopKFrequentElements.Solve([1, 1, 1, 2, 2, 2, 3], 2))}]");
//Console.WriteLine($"[1], k=1 -> [{string.Join(", ", TopKFrequentElements.Solve([1], 1))}]");

#endregion 01Arrays&Hashing-05TopKFrequentElements

#region 01Arrays&Hashing-06EncodeAndDecodeStrings [Medium]

//List<string> input1 = ["Hello World!", "123#456", "", "a#b#c", "こんにちは" ];

//Console.WriteLine("Encode & Decode Strings?");

//var encoded1 = EncodeAndDecodeStrings.Encode(input1);
//var decoded1 = EncodeAndDecodeStrings.Decode(encoded1);
//var decoded1Display = string.Join(", ", decoded1);
//Console.WriteLine(
//    $"[Hello World!,123#456,,a#b#c,こんにちは]" +
//    $" -> \"{encoded1}\"" +
//    $" -> [{decoded1Display}]");

#endregion 01Arrays&Hashing-06EncodeAndDecodeStrings [Medium]

#region 01Arrays&Hashing-07ValidSudoku [Medium]

//char[][] validBoard =
//[
//    ['5','3','.','.','7','.','.','.','.'],
//    ['6','.','.','1','9','5','.','.','.'],
//    ['.','9','8','.','.','.','.','6','.'],
//    ['8','.','.','.','6','.','.','.','3'],
//    ['4','.','.','8','.','3','.','.','1'],
//    ['7','.','.','.','2','.','.','.','6'],
//    ['.','6','.','.','.','.','2','8','.'],
//    ['.','.','.','4','1','9','.','.','5'],
//    ['.','.','.','.','8','.','.','7','9'],
//];

//char[][] invalidBoard =
//[
//    ['8','3','.','.','7','.','.','.','.'],
//    ['6','.','.','1','9','5','.','.','.'],
//    ['.','9','8','.','.','.','.','6','.'],
//    ['8','.','.','.','6','.','.','.','3'],
//    ['4','.','.','8','.','3','.','.','1'],
//    ['7','.','.','.','2','.','.','.','6'],
//    ['.','6','.','.','.','.','2','8','.'],
//    ['.','.','.','4','1','9','.','.','5'],
//    ['.','.','.','.','8','.','.','7','9'],
//];

//Console.WriteLine("Valid Sudoku?");
//Console.WriteLine($"Valid board -> {ValidSudoku.IsValidOptimal(validBoard)}");
//Console.WriteLine($"Invalid board -> {ValidSudoku.IsValidOptimal(invalidBoard)}");

#endregion 01Arrays&Hashing-07ValidSudoku [Medium]

#region 02TwoPointers-01ValidPalindrome [Easy]

//Console.WriteLine("Valid Palindrome?");
//Console.WriteLine($"A man, a plan, a canal: Panama -> {ValidPalindrome.IsPalindrome("A man, a plan, a canal: Panama")}");
//Console.WriteLine($"race a car -> {ValidPalindrome.IsPalindrome("race a car")}");

#endregion 02TwoPointers-01ValidPalindrome [Easy]

#region 02TwoPointers-02TwoSumII [Medium]

//Console.WriteLine("Two Sum II?");
//var result1 = TwoSumII.Solve([2, 7, 11, 15], 18);
//Console.WriteLine($"[2,7,11,15], target=18 -> [{string.Join(", ", result1)}]");

//var result2 = TwoSumII.Solve([2, 3, 4], 6);
//Console.WriteLine($"[2,3,4], target=6 -> [{string.Join(", ", result2)}]");

#endregion 02TwoPointers-02TwoSumII [Medium]

#region 02TwoPointers-04ContainerWithMostWater [Medium]

//Console.WriteLine("Container With Most Water?");
//var waterHeights1 = new[] { 1,7,2,5,4,7,3,6 };
//var waterResult1 = ContainerWithMostWater.Solve(waterHeights1);
//Console.WriteLine($"[1,7,2,5,4,7,3,6] -> {waterResult1}");

//var waterHeights2 = new[] { 1, 1 };
//var waterResult2 = ContainerWithMostWater.Solve(waterHeights2);
//Console.WriteLine($"[1,1] -> {waterResult2}");

#endregion 02TwoPointers-04ContainerWithMostWater [Medium]

#region 02TwoPointers-05TrappingRainWater [Hard]

//Console.WriteLine("Trapping Rain Water?");
//var rainHeights1 = new[] { 0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1 };
//var rainWater1 = TrappingRainWater.Solve(rainHeights1);
//Console.WriteLine($"[0,1,0,2,1,0,1,3,2,1,2,1] -> {rainWater1}");

//var rainHeights2 = new[] { 4, 2, 0, 3, 2, 5 };
//var rainWater2 = TrappingRainWater.Solve(rainHeights2);
//Console.WriteLine($"[4,2,0,3,2,5] -> {rainWater2}");

#endregion 02TwoPointers-05TrappingRainWater [Hard]

#region 03Stack-01ValidParenthesis [Easy]

//Console.WriteLine("Valid Parentheses?");
// var validParentheses1 = "[]";
// var isValid1 = ValidParentheses.IsValid(validParentheses1);
// Console.WriteLine($"{validParentheses1} -> {isValid1}");

// var validParentheses2 = "([{}])";
// var isValid2 = ValidParentheses.IsValid(validParentheses2);
// Console.WriteLine($"{validParentheses2} -> {isValid2}");

//var invalidParentheses = "()[]{}";
//var isValid3 = ValidParentheses.IsValid(invalidParentheses);
//Console.WriteLine($"{invalidParentheses} -> {isValid3}");

#endregion 03Stack-01ValidParenthesis [Easy]

#region 03Stack-02MinStack [Medium]

//Console.WriteLine("Min Stack?");
//var minStack = new MinStack();
//minStack.Push(-2);
//minStack.Push(0);
//minStack.Push(-3);
//Console.WriteLine($"Minimum -> {minStack.GetMin()}");
//minStack.Pop();
//Console.WriteLine($"Top -> {minStack.Top()}");
//Console.WriteLine($"Minimum -> {minStack.GetMin()}");

#endregion 03Stack-02MinStack [Medium]

#region 03Stack-03ReversePolishNotation [Medium]

//Console.WriteLine("Reverse Polish Notation?");
//string[] rpnTokens1 = ["10","6","9","3","+","-11","*","/","*","17","+","5","+"];
//Console.WriteLine($"[{string.Join(",", rpnTokens1)}] -> {ReversePolishNotation.Evaluate(rpnTokens1)}");

//string[] rpnTokens2 = ["4","13","5","/","+"];
//Console.WriteLine($"[{string.Join(",", rpnTokens2)}] -> {ReversePolishNotation.Evaluate(rpnTokens2)}");

#endregion 03Stack-03ReversePolishNotation [Medium]

#region 03Stack-04DailyTemperatures [Medium]

//Console.WriteLine("Daily Temperatures?");
//int[] temperatures1 = [73, 74, 75, 71, 69, 72, 76, 73];
//var daysUntilWarmer1 = DailyTemperatures.GetDaysUntilWarmer(temperatures1);
//Console.WriteLine(
//    $"[{string.Join(",", temperatures1)}]" +
//    $" -> [{string.Join(",", daysUntilWarmer1)}]");

//int[] temperatures2 = [30, 40, 50, 60];
//var daysUntilWarmer2 = DailyTemperatures.GetDaysUntilWarmer(temperatures2);
//Console.WriteLine(
//    $"[{string.Join(",", temperatures2)}]" +
//    $" -> [{string.Join(",", daysUntilWarmer2)}]");

#endregion 03Stack-04DailyTemperatures [Medium]

#region 04BinarySearch-01BinarySearch [Easy]

//Console.WriteLine("Binary Search?");
//int[] binarySearchNums = [-1, 0, 2, 4, 6, 8];
//Console.WriteLine(
//    $"[{string.Join(",", binarySearchNums)}], target = 2" +
//    $" -> {BinarySearch.Search(binarySearchNums, 2)}");
//Console.WriteLine(
//    $"[{string.Join(",", binarySearchNums)}], target = 3" +
//    $" -> {BinarySearch.Search(binarySearchNums, 3)}");

#endregion 04BinarySearch-01BinarySearch [Easy]

#region 04BinarySearch-02Search2DMatrix [Medium]

//Console.WriteLine("Search a 2D Matrix?");
//int[][] searchMatrix =
//[
//    [1, 2, 4, 8],
//    [10, 11, 12, 13],
//    [14, 20, 30, 40]
//];
//var matrixDisplay = string.Join(",", searchMatrix.Select(row => $"[{string.Join(",", row)}]"));
//Console.WriteLine(
//    $"[{matrixDisplay}], target = 10" +
//    $" -> {Search2DMatrix.Search(searchMatrix, 10)}");
//Console.WriteLine(
//    $"[{matrixDisplay}], target = 15" +
//    $" -> {Search2DMatrix.Search(searchMatrix, 15)}");

#endregion 04BinarySearch-02Search2DMatrix [Medium]

#region 04BinarySearch-03KokoEatingBananas [Medium]

//Console.WriteLine("Koko Eating Bananas?");
//int[] bananaPiles1 = [30, 11, 23, 4, 20];
//Console.WriteLine(
//    $"[{string.Join(",", bananaPiles1)}], h = 5" +
//    $" -> {KokoEatingBananas.GetMinEatingSpeed(bananaPiles1, 5)}");

//int[] bananaPiles2 = [2, 10];
//Console.WriteLine(
//    $"[{string.Join(",", bananaPiles2)}], h = 3" +
//    $" -> {KokoEatingBananas.GetMinEatingSpeed(bananaPiles2, 3)}");

#endregion 04BinarySearch-03KokoEatingBananas [Medium]

#region 04BinarySearch-04FindMinInRotatedSortedArray [Medium]

//Console.WriteLine("Find Minimum in Rotated Sorted Array?");
//int[] rotatedNums1 = [4, 5, 6, 0, 1, 2, 3];
//Console.WriteLine(
//    $"[{string.Join(",", rotatedNums1)}]" +
//    $" -> {FindMinInRotatedSortedArray.FindMin(rotatedNums1)}");

//int[] rotatedNums2 = [4, 5, 0, 1, 2, 3];
//Console.WriteLine(
//    $"[{string.Join(",", rotatedNums2)}]" +
//    $" -> {FindMinInRotatedSortedArray.FindMin(rotatedNums2)}");

#endregion 04BinarySearch-04FindMinInRotatedSortedArray [Medium]

#region 05SlidingWindow-01BestTimeToBuyAndSellStock [Easy]

//Console.WriteLine("Best Time to Buy and Sell Stock?");
//int[] stockPrices1 = [10, 1, 5, 6, 7, 1];
//Console.WriteLine(
//    $"[{string.Join(",", stockPrices1)}]" +
//    $" -> {BestTimeToBuyAndSellStock.MaxProfit(stockPrices1)}");
//
//int[] stockPrices2 = [10, 8, 7, 5, 2];
//Console.WriteLine(
//    $"[{string.Join(",", stockPrices2)}]" +
//    $" -> {BestTimeToBuyAndSellStock.MaxProfit(stockPrices2)}");

#endregion 05SlidingWindow-01BestTimeToBuyAndSellStock [Easy]

#region 05SlidingWindow-02LongestSubstringWithoutRepeatingCharacters [Medium]

//Console.WriteLine("Longest Substring Without Repeating Characters?");
//string substring1 = "abcabcbk";
//Console.WriteLine(
//    $"{substring1} -> {LongestSubstrWithoutRepChars.LengthOfLongestSubstring(substring1)}");
//
//string substring2 = "bbbbb";
//Console.WriteLine(
//    $"{substring2} -> {LongestSubstrWithoutRepChars.LengthOfLongestSubstring(substring2)}");

#endregion 05SlidingWindow-02LongestSubstringWithoutRepeatingCharacters [Medium]

#region 05SlidingWindow-03LongestRepeatingCharacterReplacement [Medium]

//Console.WriteLine("Longest Repeating Character Replacement?");
//string replacementInput1 = "ABAB";
//Console.WriteLine(
//    $"{replacementInput1}, k = 2 -> {LongestRepeatingCharacterReplacement.CharacterReplacement(replacementInput1, 2)}");
//
//string replacementInput2 = "AABABBA";
//Console.WriteLine(
//    $"{replacementInput2}, k = 1 -> {LongestRepeatingCharacterReplacement.CharacterReplacement(replacementInput2, 1)}");

#endregion 05SlidingWindow-03LongestRepeatingCharacterReplacement [Medium]

#region 05SlidingWindow-04PermutationInString [Medium]

Console.WriteLine("Permutation in String?");
string permutationS1 = "ab";
string permutationS2 = "eidbaooo";
Console.WriteLine(
    $"{permutationS1} in {permutationS2} -> {PermutationInString.CheckInclusion(permutationS1, permutationS2)}");

string permutationS3 = "ab";
string permutationS4 = "eidboaoo";
Console.WriteLine(
    $"{permutationS3} in {permutationS4} -> {PermutationInString.CheckInclusion(permutationS3, permutationS4)}");

#endregion 05SlidingWindow-04PermutationInString [Medium]

Console.ReadLine();
