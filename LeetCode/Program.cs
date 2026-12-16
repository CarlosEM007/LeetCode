using LeetCode.Easy;
using LeetCode.Medium;

namespace LeetCode
{
    public class LeetCode()
    {
        public static void Main(string[] args)
        {
            var p7 = new TreeNode(4);
            var p6 = new TreeNode(4);

            var p5 = new TreeNode(3);
            var p4 = new TreeNode(3);
            var p3 = new TreeNode(2, null, p5);
            var p2 = new TreeNode(2, null, p4);
            var p1 = new TreeNode(1, p2, p3);

            var p0 = new TreeNode();

            SymmetricTree.IsSymmetric(p0);
        }
    }
}

    
