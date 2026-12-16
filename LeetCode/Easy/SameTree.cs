namespace LeetCode.Easy
{
    public static class SameTree
    {
        //https://leetcode.com/problems/same-tree/description/

        public static bool IsSameTree(TreeNode p, TreeNode q)
        {
            if (p == null && q == null) return true;
            else if (p == null || q == null) return false;
             
            if (p.val != q.val) return false;

            if (
                (p.left == null) != (q.left == null) ||
                (p.right == null) != (q.right == null)
            )
            {
                return false;
            }

            if(p.left != null && q.left != null)
            {
                if (!IsSameTree(p.left, q.left)) return false;
            }

            if(p.right != null && q.right != null)
            {
                if (!IsSameTree(p.right, q.right)) return false;
            }

            return true;
        }
    }
}
