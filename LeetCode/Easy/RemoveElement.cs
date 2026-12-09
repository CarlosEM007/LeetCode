public static class Solution
{
    //https://leetcode.com/problems/remove-element/

    public static int RemoveElement(int[] nums, int val)
    {
        if (nums.Length == 0) return 0;

        int count = 0;

        for(int i = 0; i < nums.Length - 1 - count; i++)
        {
            int x = nums[i];

            if(x == val)
            {
                if (nums[nums.Length - 1 - count] == val)
                {
                    count += 1;
                    i -= 1;
                    continue;
                }

                int y = nums[nums.Length - 1 - count];

                nums[i] = y;
                nums[nums.Length - 1 - count] =  x;
            }
        }

        return nums.Count(x => x != val);
    }
}