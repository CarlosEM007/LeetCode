namespace LeetCode.Easy
{
    public static class RangeLastWord
    {
        public static int LengthOfLastWord(string s)
        {
            string[] a = s.Trim().Split(' ');
            string b = a[a.Length - 1];
            int c = b.Length;

            return c;
        }
    }
}
