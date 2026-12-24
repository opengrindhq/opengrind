class Solution {
    public int longestConsecutive(TreeNode root) {
        int best = 0;
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode start = stack.pop();
            int run = runFrom(start);
            best = Math.max(best, run);
            if (start.left != null) stack.push(start.left);
            if (start.right != null) stack.push(start.right);
        }
        return best;
    }

    // Length of the longest run that starts at node and goes down.
    private int runFrom(TreeNode node) {
        int longest = 1;
        int nextValue = node.val + 1;
        if (node.left != null && node.left.val == nextValue) longest = Math.max(longest, 1 + runFrom(node.left));
        if (node.right != null && node.right.val == nextValue) longest = Math.max(longest, 1 + runFrom(node.right));
        return longest;
    }
}
