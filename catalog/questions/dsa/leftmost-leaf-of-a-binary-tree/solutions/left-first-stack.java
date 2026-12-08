class Solution {
    public int leftmostLeaf(TreeNode root) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (true) {
            TreeNode node = stack.pop();
            if (node.left == null && node.right == null) return node.val;
            if (node.right != null) stack.push(node.right);
            if (node.left != null) stack.push(node.left);
        }
    }
}
