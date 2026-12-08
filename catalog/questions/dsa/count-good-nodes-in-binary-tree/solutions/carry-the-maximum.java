class Solution {
    public int goodNodes(TreeNode root) {
        if (root == null) {
            return 0;
        }
        int count = 0;
        // Two parallel stacks: each node and the largest value on the path above it.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Integer> above = new ArrayDeque<>();
        nodes.push(root);
        above.push(Integer.MIN_VALUE);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int limit = above.pop();
            if (node.val >= limit) {
                count++;
            }
            int best = Math.max(limit, node.val);
            if (node.left != null) {
                nodes.push(node.left);
                above.push(best);
            }
            if (node.right != null) {
                nodes.push(node.right);
                above.push(best);
            }
        }
        return count;
    }
}
