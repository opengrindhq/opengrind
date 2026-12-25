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
        for (long t : totals) {
            int bigger = 0, at_least = 0;
            for (long u : totals) {
                if (u > t) bigger++;
                if (u >= t) at_least++;
            }
            // The totals equal to t fill the places after bigger, up to at_least.
            if (bigger < k && k <= at_least) return t;
        }
        return -1;
    }
}
