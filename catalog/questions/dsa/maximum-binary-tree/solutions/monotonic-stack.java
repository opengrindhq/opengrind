class Solution {
    public TreeNode constructMaximumBinaryTree(int[] nums) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        for (int v : nums) {
            TreeNode node = new TreeNode(v, null, null);
            TreeNode last = null;
            while (!stack.isEmpty() && stack.peek().val < v) {
                last = stack.pop();
            }
            node.left = last;
            if (!stack.isEmpty()) stack.peek().right = node;
            stack.push(node);
        }
        return stack.peekLast();
    }
}
