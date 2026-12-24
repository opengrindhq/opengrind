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
            int goLeft = 0, goRight = 0;
            if (node.left != null) {
                int afterLeft = rightLen.get(node.left);
                goLeft = 1 + afterLeft;
            }
            if (node.right != null) {
                int afterRight = leftLen.get(node.right);
                goRight = 1 + afterRight;
            }
            leftLen.put(node, goLeft);
            rightLen.put(node, goRight);
            best = Math.max(best, Math.max(goLeft, goRight));
        }
        return best;
    }
}
