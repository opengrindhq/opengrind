class Solution {
    public int maxAncestorDiff(TreeNode root) {
        int best = 0;
        // Parallel stacks: a node, and the smallest and largest value on the path above it, counting the node itself.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<int[]> bounds = new ArrayDeque<>();
        nodes.push(root);
        bounds.push(new int[] {root.val, root.val});
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int[] b = bounds.pop();
            best = Math.max(best, Math.max(node.val - b[0], b[1] - node.val));
            int[] next = {Math.min(b[0], node.val), Math.max(b[1], node.val)};
            if (node.left != null) {
                nodes.push(node.left);
                bounds.push(next);
            }
            if (node.right != null) {
                nodes.push(node.right);
                bounds.push(next);
            }
        }
        return best;
    }
}
