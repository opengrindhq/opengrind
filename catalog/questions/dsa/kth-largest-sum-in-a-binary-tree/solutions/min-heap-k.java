class Solution {
    public long kthLargestLevelSum(TreeNode root, int k) {
        List<Long> totals = new ArrayList<>();
        List<TreeNode> level = new ArrayList<>();
        level.add(root);
        while (!level.isEmpty()) {
            long total = 0;
            List<TreeNode> next = new ArrayList<>();
            for (TreeNode node : level) {
                total += node.val;
                if (node.left != null) next.add(node.left);
                if (node.right != null) next.add(node.right);
            }
            totals.add(total);
            level = next;
        }
        if (totals.size() < k) return -1;
        // A min-heap: its top is the smallest of the k largest totals seen so far.
        PriorityQueue<Long> top = new PriorityQueue<>();
        for (long total : totals) {
            if (top.size() < k) {
                top.add(total);
            } else if (total > top.peek()) {
                top.poll();
                top.add(total);
            }
        }
        return top.peek();
    }
}
