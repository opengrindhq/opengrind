class Solution {
    public int longestZigZag(TreeNode root) {
        if (root == null) return 0;
        int best = 0;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode start = stack.pop();
            int goLeft = walk(start, true);
            int goRight = walk(start, false);
            best = Math.max(best, Math.max(goLeft, goRight));
            if (start.left != null) stack.push(start.left);
            if (start.right != null) stack.push(start.right);
        }
        return best;
    }

    // Counts the steps of the zigzag that leaves node towards one side, until the next side has no child.
    private int walk(TreeNode node, boolean toLeft) {
        int steps = 0;
        while (true) {
            TreeNode child = toLeft ? node.left : node.right;
            if (child == null) return steps;
            node = child;
            steps++;
            toLeft = !toLeft;
        }
    }
}
