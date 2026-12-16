namespace LeetCode.Easy
{
    public static class BinaryTreeInorderTraversal
    {
        // https://leetcode.com/problems/binary-tree-inorder-traversal/description/

        public static IList<int> InorderTraversal(TreeNode root)
        {
            IList<int> order = new List<int>();

            Stack<TreeNode> stack = new Stack<TreeNode>();

            stack.Push(root);

            while(stack.Count > 0)
            {
                TreeNode atual = stack.Peek();

                if(atual.left != null)
                {
                    stack.Push(atual.left);

                    atual.left = null;

                    continue;
                }
                else
                {
                    order.Add(atual.val);

                    if(atual.right != null)
                    {
                        TreeNode x = stack.Pop();
                        stack.Push(x.right);
                    }
                    else
                    {
                        stack.Pop();
                    }
                }
            }

            return order;
        }
    }
}
