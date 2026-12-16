namespace LeetCode.Easy
{
    public static class SymmetricTree
    {
        // https://leetcode.com/problems/symmetric-tree/description/

        public static bool IsSymmetric(TreeNode root)
        {
            Stack<TreeNode> st1 = new Stack<TreeNode>();
            Stack<TreeNode> st2 = new Stack<TreeNode>();

            if(root != null)
            {
                st1.Push(root.left);
                st2.Push(root.right);

                while(st1.Count > 0 && st2.Count > 0)
                {
                    TreeNode t1 = st1.Peek();
                    TreeNode t2 = st2.Peek();

                    if (t1 == null && t2 == null) return true;

                    if ((t1 == null) != (t2 == null))
                    {
                        return false;
                    }

                    if (t1.val == t2.val)
                    {
                        if ((t1.left == null) != (t2.right == null) ||
                            (t1.right == null) != (t2.left == null))
                        {
                            return false;
                        }

                        if(t1.left != null && t2.right != null)
                        {
                            st1.Push(t1.left);
                            st2.Push(t2.right);

                            t1.left = null;
                            t2.right = null;
                        }
                        else if(t1.right != null && t2.left != null)
                        {
                            st1.Push(t1.right);
                            st2.Push(t2.left);

                            t1.right = null;
                            t2.left = null;
                        }
                        else
                        {
                            st1.Pop();
                            st2.Pop();
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
