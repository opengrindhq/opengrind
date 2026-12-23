class Solution {
    public int largestBstSize(TreeNode root) {
        final int INF = 1000000000;
        // Preorder list: a parent always comes before its children.
        ArrayList<TreeNode> order = new ArrayList<>();
        ArrayDeque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        // Info per node: {is a search tree (1 or 0), size, smallest value, largest value}.
        int[] empty = {1, 0, INF, -INF};
        HashMap<TreeNode, int[]> info = new HashMap<>();
        int best = 0;
        for (int k = order.size() - 1; k >= 0; k--) {
            TreeNode node = order.get(k);
            int[] left = node.left != null ? info.get(node.left) : empty;
            int[] right = node.right != null ? info.get(node.right) : empty;
            boolean ok = left[0] == 1 && right[0] == 1 && left[3] < node.val && node.val < right[2];
            int size = 0, lo = 0, hi = 0;
            if (ok) {
                size = left[1] + right[1] + 1;
                lo = Math.min(left[2], node.val);
                hi = Math.max(right[3], node.val);
                best = Math.max(best, size);
            }
            info.put(node, new int[] {ok ? 1 : 0, size, lo, hi});
        }
        return best;
    }
}
