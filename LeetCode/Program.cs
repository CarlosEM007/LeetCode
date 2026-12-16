using LeetCode.Easy;
using LeetCode.Medium;

namespace LeetCode
{
    public class LeetCode()
    {
        public static void Main(string[] args)
        {
            var p3 = new TreeNode(3);
            var p2 = new TreeNode(2);
            var p1 = new TreeNode(1, p2);

            var q3 = new TreeNode(2);
            var q2 = new TreeNode(2);
            var q1 = new TreeNode(1, null, q3);

            SameTree.IsSameTree(p1, q1);
        }
    }
}

    
