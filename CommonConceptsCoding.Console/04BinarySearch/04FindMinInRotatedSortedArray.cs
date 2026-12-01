namespace CommonConceptsCoding.Console;

/// <summary>
/// 04BinarySearch-04FindMinInRotatedSortedArray [Medium]
/// Finds the minimum element in a sorted array that has been rotated.
/// </summary>
public class FindMinInRotatedSortedArray
{
    /// <summary>
    /// 04BinarySearch-04FindMinInRotatedSortedArray [Medium]
    /// Finds the minimum value in a rotated sorted array of unique elements.
    /// </summary>
    /// <param name="nums">The rotated array that was originally sorted in ascending order.</param>
    /// <returns>The minimum value in the array.</returns>
    /// <exception cref="NotImplementedException">The operation has not been implemented.</exception>
    public static int FindMin(int[] nums)
    {
        int left = 0;
		int right = nums.Length - 1;
				
		while (left < right)
		{
            int mid = left + (right - left) / 2;
            // Comprare nums[mid] with nums[right].
            if (nums[mid] < nums[right])
            {// Min is at mid or to its left.
                    right = mid;
            }
            else
            {// Min is strictly to the right.
                    left = mid + 1;
            }
		}
		
		return nums[left];
    }
}
