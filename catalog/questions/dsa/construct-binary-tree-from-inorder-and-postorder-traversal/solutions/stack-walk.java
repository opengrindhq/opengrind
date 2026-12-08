class Solution {
    public TreeNode buildTree(int[] inorder, int[] postorder) {
        int n = postorder.length;
        if (n == 0) return null;
        TreeNode root = new TreeNode(postorder[n - 1]);
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        int i = n - 1;
        for (int k = n - 2; k >= 0; k--) {
            TreeNode node = new TreeNode(postorder[k]);
            TreeNode parent = null;
            while (!stack.isEmpty() && stack.peek().val == inorder[i]) {
                parent = stack.pop();
                i--;
            }
            if (parent != null) {
                parent.left = node;
            } else {
                stack.peek().right = node;
            }
            stack.push(node);
        }
        return root;
    }
}
