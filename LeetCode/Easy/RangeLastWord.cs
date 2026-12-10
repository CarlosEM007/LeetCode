namespace LeetCode.Easy
{
    public static class RangeLastWord
    {
        //https://leetcode.com/problems/length-of-last-word/

        public static int LengthOfLastWord(string s)
        {
            string[] a = s.Trim().Split(' ');
            string b = a[a.Length - 1];
            int c = b.Length;

            return c;
        }
    }
}
