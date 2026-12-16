using LeetCode.Easy;
using LeetCode.Medium;

namespace LeetCode
{
    public class LeetCode()
    {
        public static void Main(string[] args)
        {
            var t3 = new TreeNode(3);
            var t2 = new TreeNode(2, t3);
            var t1 = new TreeNode(1, null, t2);

            BinaryTreeInorderTraversal.InorderTraversal(t1);
        }
    }
}

    
