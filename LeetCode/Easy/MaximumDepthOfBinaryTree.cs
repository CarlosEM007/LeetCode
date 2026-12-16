using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.Easy
{
    public static class MaximumDepthOfBinaryTree
    {
        //https://leetcode.com/problems/maximum-depth-of-binary-tree/description/

        public static int MaxDepth(TreeNode root)
        {
            if (root == null) return 0;

            int l = 1 + MaxDepth(root.left);
            int r = 1 + MaxDepth(root.right);

            return l >= r ? l : r;
        }
    }
}
