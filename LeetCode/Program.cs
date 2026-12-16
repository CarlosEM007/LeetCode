using LeetCode.Easy;
using LeetCode.Medium;

namespace LeetCode
{
    public class LeetCode()
    {
        public static void Main(string[] args)
        {
            var p5 = new TreeNode(7);
            var p4 = new TreeNode(15);
            var p3 = new TreeNode(20, p4, p5);
            var p2 = new TreeNode(9);
            var p1 = new TreeNode(3, p2, p3);

            MaximumDepthOfBinaryTree.MaxDepth(p1);
        }
    }
}

    
