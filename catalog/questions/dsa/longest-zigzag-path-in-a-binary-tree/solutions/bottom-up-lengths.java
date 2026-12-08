class Solution {
    public int longestZigZag(TreeNode root) {
        if (root == null) {
            return 0;
        }
        // Parents come before their children in this order, so reading it backwards visits children first.
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        // leftLen: the longest zigzag that starts at the node with a left step. rightLen is the mirror.
        Map<TreeNode, Integer> leftLen = new IdentityHashMap<>();
        Map<TreeNode, Integer> rightLen = new IdentityHashMap<>();
        int best = 0;
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            leftLen.put(node, node.left != null ? 1 + rightLen.get(node.left) : 0);
            rightLen.put(node, node.right != null ? 1 + leftLen.get(node.right) : 0);
            best = Math.max(best, Math.max(leftLen.get(node), rightLen.get(node)));
        }
        return best;
    }
}
