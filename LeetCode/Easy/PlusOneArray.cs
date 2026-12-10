namespace LeetCode.Easy
{
    public static class PlusOneArray
    {
        // https://leetcode.com/problems/plus-one/

        public static int[] PlusOne(int[] digits)
        {
            for(int i = digits.Length - 1; i >= 0; i--)
            {
                digits[i] += 1;

                if(digits[i] == 10)
                {
                    digits[i] = 0;

                    if (i == 0)
                    {
                        int[] result = new int[digits.Length + 1];

                        result[0] = 1;

                        return result;
                    }
                }
                else
                {
                    break;
                }
            }

            return digits;
        }
    }
}

