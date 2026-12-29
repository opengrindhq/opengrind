class Solution {
    public double maxAverage(TreeNode root) {
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        Map<TreeNode, long[]> info = new IdentityHashMap<>();
        double best = Double.NEGATIVE_INFINITY;
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            long total = node.val;
            long count = 1;
            if (node.left != null) {
                long[] child = info.get(node.left);
                total += child[0];
                count += child[1];
            }
            if (node.right != null) {
                long[] child = info.get(node.right);
                total += child[0];
                count += child[1];
            }
            info.put(node, new long[] {total, count});
            double average = (double) total / count;
            best = Math.max(best, average);
        }
        return best;
    }
}
