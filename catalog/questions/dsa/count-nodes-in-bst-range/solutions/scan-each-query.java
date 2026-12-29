class Solution {
    public int[] countInRange(TreeNode root, int[] lows, int[] highs) {
        int[] out = new int[lows.length];
        for (int i = 0; i < lows.length; i++) {
            int low = lows[i], high = highs[i];
            int count = 0;
            // Look at every node, in any order.
            Deque<TreeNode> stack = new ArrayDeque<>();
            stack.push(root);
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                if (low <= node.val && node.val <= high) count++;
                // An ArrayDeque can't hold null, so check before adding.
                if (node.left != null) stack.push(node.left);
                if (node.right != null) stack.push(node.right);
            }
            out[i] = count;
        }
        return out;
    }
}
