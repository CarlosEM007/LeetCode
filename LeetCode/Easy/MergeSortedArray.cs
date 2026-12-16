namespace LeetCode.Easy
{
    public static class MergeSortedArray
    {
        //https://leetcode.com/problems/merge-sorted-array/description/

        public static void Merge(int[] nums1, int m, int[] nums2, int n)
        {
            for(int i = 0; i < n; i++)
            {
                nums1[m + i] = nums2[i];
            }

            Array.Sort(nums1);
        }
    }
}
